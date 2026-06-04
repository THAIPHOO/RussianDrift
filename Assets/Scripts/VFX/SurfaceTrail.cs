using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SurfaceTrail : MonoBehaviour
{
    [Header("Ссылки")]
    public KleinBottleTrack track;
    public CarOnSurface     car;

    [Header("Настройки следа")]
    public float trailDuration  = 3f;    // след живёт N секунд — везде одинаково
    public float minDistance    = 0.05f;
    public float surfaceOffset  = 0.08f;

    [Header("Цвет")]
    public Color hotColor  = new Color(1f, 0.3f, 0f, 1f);
    public Color coldColor = new Color(0.5f, 0f, 1f, 0f);

    [Header("Ширина")]
    public float widthStart = 0.25f;
    public float widthEnd   = 0.02f;

    private LineRenderer _lr;

    private struct TrailPoint
    {
        public Vector3 position;
        public float   birthTime;
    }
    private readonly LinkedList<TrailPoint> _points = new();
    private Vector3 _lastPos;

    void Awake()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.useWorldSpace     = true;
        _lr.numCapVertices    = 4;
        _lr.numCornerVertices = 4;
        _lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _lr.receiveShadows    = false;

        if (_lr.material == null || _lr.material.name == "Default-Line")
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend",   0f);
            mat.renderQueue = 3000;
            _lr.material = mat;
        }

        _lastPos = transform.position;
    }

    void Update()
    {
        if (track == null || car == null) return;
        AddPointIfMoved();
        RemoveExpiredPoints();   // удаляем по времени, не по количеству
        UpdateLineRenderer();
    }

    void AddPointIfMoved()
    {
        float   u      = car.U;
        float   v      = car.V;
        Vector3 normal = track.SurfaceNormal(u, v);
        Vector3 pos    = track.KleinPoint(u, v) + normal * surfaceOffset;

        float dist = Vector3.Distance(pos, _lastPos);

        if (dist > 3f)
        {
            _points.Clear();
            _lastPos = pos;
            return;
        }

        if (dist < minDistance) return;

        _points.AddFirst(new TrailPoint { position = pos, birthTime = Time.time });
        _lastPos = pos;
    }

    void RemoveExpiredPoints()
    {
        // Удаляем точки старше trailDuration секунд
        while (_points.Count > 0 &&
               Time.time - _points.Last.Value.birthTime > trailDuration)
            _points.RemoveLast();
    }

    void UpdateLineRenderer()
    {
        int count = _points.Count;
        if (count < 2) { _lr.positionCount = 0; return; }

        _lr.positionCount = count;

        var positions = new Vector3[count];
        int i = 0;
        foreach (var pt in _points)
            positions[i++] = pt.position;
        _lr.SetPositions(positions);

        var gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(hotColor,  0f),
                new GradientColorKey(coldColor, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(hotColor.a,  0f),
                new GradientAlphaKey(coldColor.a, 1f)
            }
        );
        _lr.colorGradient = gradient;

        _lr.widthCurve = new AnimationCurve(
            new Keyframe(0f, widthStart),
            new Keyframe(1f, widthEnd));
    }
}