using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class KleinBottleTrack : MonoBehaviour
{
    public TrackData data;
    public float TotalULength { get; private set; }

    void Awake() => GenerateMesh();

    // ─────────────────────────────────────────────────────────────────────
    // Параметризация Пола Бурка — классическая бутылка Клейна
    //
    //  u ∈ [0, 2π] — вдоль трассы (полный оборот)
    //  v ∈ [-roadWidth, +roadWidth] — поперёк (ширина дороги в радианах)
    //
    //  Ключевое:
    //    - y = 16·sin(u) даёт высоту: бутылка вытянута по вертикали
    //    - При u < π — трубка нормальная
    //    - При u ≥ π — трубка проходит «сквозь себя» (знак x меняется)
    //    - После одного полного круга нормаль инвертируется
    // ─────────────────────────────────────────────────────────────────────
    public Vector3 KleinPoint(float u, float v)
{
    return data.shape switch
    {
        KleinShape.Mobius  => MobiusPoint(u, v),
        KleinShape.Torus   => TorusPoint(u, v),
        _                  => BourkePoint(u, v)  // по умолчанию — твоя бутылка
    };
}

// Твой существующий код — просто переименован в BourkePoint:
Vector3 BourkePoint(float u, float v)
{
    float scale = data.trackScale / 16f;
    float cosu = Mathf.Cos(u), sinu = Mathf.Sin(u);
    float cosv = Mathf.Cos(v), sinv = Mathf.Sin(v);
    float tubeR = data.tubeRadius * (1f - cosu * 0.5f);
    float x, y, z;
    if (u < Mathf.PI)
        x = 6f * cosu * (1f + sinu) + tubeR * cosv;
    else
        x = 6f * cosu * (1f + sinu) - tubeR * cosv;
    y = 16f * sinu;
    z = tubeR * sinv;
    return new Vector3(x, y, z) * scale;
}

Vector3 MobiusPoint(float u, float v)
{
    float R = data.trackScale;
    float x = (R + v * Mathf.Cos(u / 2f)) * Mathf.Cos(u);
    float y =  v * Mathf.Sin(u / 2f);
    float z = (R + v * Mathf.Cos(u / 2f)) * Mathf.Sin(u);
    return new Vector3(x, y, z);
}

Vector3 TorusPoint(float u, float v)
{
    float R = data.trackScale;
    float r = data.tubeRadius;

    // u — вдоль трубы (вперёд/назад)
    // v — вокруг большого круга (влево/вправо)
    float x = (R + r * Mathf.Cos(u)) * Mathf.Cos(v);
    float y =  r * Mathf.Sin(u);
    float z = (R + r * Mathf.Cos(u)) * Mathf.Sin(v);

    return new Vector3(x, y, z);
}

    // Нормаль через численный градиент
    public Vector3 SurfaceNormal(float u, float v)
    {
        const float eps = 0.001f;
        Vector3 du = KleinPoint(u + eps, v) - KleinPoint(u - eps, v);
        Vector3 dv = KleinPoint(u, v + eps) - KleinPoint(u, v - eps);
        Vector3 n  = Vector3.Cross(du, dv).normalized;
        return n.magnitude < 0.001f ? Vector3.up : n;
    }

    // Касательный вектор (направление движения)
    public Vector3 Tangent(float u, float v = 0f)
    {
        const float eps = 0.002f;
        return (KleinPoint(u + eps, v) - KleinPoint(u - eps, v)).normalized;
    }

    void GenerateMesh()
    {
        int   uSeg  = data.uSegments;   // рекомендую 200
        int   vSeg  = data.vSegments;   // рекомендую 48
        float halfW = data.roadWidth;   // рекомендую 1.2 (радианы)

        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var uvs   = new List<Vector2>();
        var tris  = new List<int>();

        for (int i = 0; i <= uSeg; i++)
        {
            float u = i / (float)uSeg * Mathf.PI * 2f;
            for (int j = 0; j <= vSeg; j++)
            {
                float v = data.shape == KleinShape.Torus
                ? j / (float)vSeg * Mathf.PI * 2f
                : Mathf.Lerp(-data.roadWidth, data.roadWidth, j / (float)vSeg);

                verts.Add(KleinPoint(u, v));
                norms.Add(SurfaceNormal(u, v));
                uvs  .Add(new Vector2(i / (float)uSeg,
                                      j / (float)vSeg));
            }
        }

        int cols = vSeg + 1;
        for (int i = 0; i < uSeg; i++)
        {
            // Замыкаем шов: последний сегмент соединяется с первым
            int nextI = (i + 1) % uSeg;

            for (int j = 0; j < vSeg; j++)
            {
                int a = i     * cols + j;
                int b = a + 1;
                int c = nextI * cols + j;
                int d = c + 1;
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        }

        var mesh = new Mesh { name = "KleinBottle" };
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>  ().mesh       = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;

        var col = GetComponent<MeshCollider>();
        col.convex     = false;
        col.sharedMesh = mesh;
        
        TotalULength = EstimateLength();
        Debug.Log($"[Klein] Бутылка сгенерирована. Длина ≈ {TotalULength:F1}");
    }
void Start()
{
    if (GameData.SelectedTrack != null)
        data = GameData.SelectedTrack;
    GenerateMesh();
}
    float EstimateLength()
    {
        float   len  = 0f;
        Vector3 prev = KleinPoint(0, 0);
        for (int i = 1; i <= 1000; i++)
        {
            Vector3 curr = KleinPoint(i / 1000f * Mathf.PI * 2f, 0);
            len += Vector3.Distance(prev, curr);
            prev = curr;
        }
        return len;
    }
}

