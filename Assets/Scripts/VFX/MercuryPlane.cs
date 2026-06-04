using UnityEngine;

public class MercuryPlane : MonoBehaviour
{
    [Header("Волны")]
    public float waveHeight = 0.08f;
    public float waveSpeed  = 1.2f;
    public float waveFreq   = 0.8f;

    private Mesh      _mesh;
    private Vector3[] _baseVerts;
    private MeshFilter _mf;

    void Awake()
    {
        _mf        = GetComponent<MeshFilter>();
        _mesh      = GenerateGrid(40, 20f);
        _mf.mesh   = _mesh;
        _baseVerts = _mesh.vertices.Clone() as Vector3[];
    }

    void Update()
    {
        var verts = new Vector3[_baseVerts.Length];
        for (int i = 0; i < _baseVerts.Length; i++)
        {
            var v = _baseVerts[i];
            float wave = Mathf.Sin(v.x * waveFreq + Time.time * waveSpeed)
                       * Mathf.Cos(v.z * waveFreq + Time.time * waveSpeed * 0.7f);
            v.y += wave * waveHeight;
            verts[i] = v;
        }
        _mesh.vertices = verts;
        _mesh.RecalculateNormals();
    }

    Mesh GenerateGrid(int n, float size)
    {
        var mesh  = new Mesh();
        var verts = new Vector3[(n+1)*(n+1)];
        var uvs   = new Vector2[(n+1)*(n+1)];
        var tris  = new System.Collections.Generic.List<int>();

        for (int z = 0; z <= n; z++)
        for (int x = 0; x <= n; x++)
        {
            int idx    = z*(n+1)+x;
            verts[idx] = new Vector3(x/(float)n*size - size/2, 0,
                                     z/(float)n*size - size/2);
            uvs[idx]   = new Vector2(x/(float)n, z/(float)n);
        }

        for (int z = 0; z < n; z++)
        for (int x = 0; x < n; x++)
        {
            int a = z*(n+1)+x, b = a+1, c = (z+1)*(n+1)+x, d = c+1;
            tris.AddRange(new[]{a,c,b,b,c,d});
        }

        mesh.vertices  = verts;
        mesh.uv        = uvs;
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        return mesh;
    }
}