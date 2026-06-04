using System.Collections.Generic;
using UnityEngine;

// Прикрепить к пустому GameObject в сцене 0_MainMenu
// Добавить компонент LineRenderer на тот же объект
[RequireComponent(typeof(LineRenderer))]
public class LorenzAttractor : MonoBehaviour
{
    [Header("Параметры аттрактора Лоренца")]
    public float sigma = 10f;    // число Прандтля
    public float rho   = 28f;    // число Рэлея
    public float beta  = 2.667f; // геометрический параметр

    [Header("Симуляция")]
    public float dt          = 0.005f;  // шаг интегрирования
    public int   maxPoints   = 2000;    // длина траектории
    public float drawSpeed   = 10;      // точек добавляется в кадр
    public float scale       = 0.15f;   // масштаб в Unity-единицах

    [Header("Визуал")]
    public Gradient colorGradient;      // назначить в Inspector
    public float    lineWidth = 0.04f;
    public bool     rotate    = true;
    public float    rotateSpeed = 8f;

    [Header("Начальная точка")]
    public Vector3 startPoint = new Vector3(0.1f, 0f, 0f);

    private LineRenderer        _lr;
    private LinkedList<Vector3> _points = new();
    private Vector3             _current;

    void Awake()
{
    _lr = GetComponent<LineRenderer>();
    _lr.useWorldSpace     = false;
    _lr.numCapVertices    = 2;
    _lr.numCornerVertices = 2;
    _lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    _lr.widthMultiplier   = lineWidth;

    // Используем Particles/Standard Unlit — он поддерживает vertex colors
    var mat = new Material(Shader.Find("Particles/Standard Unlit"));
    if (mat.shader.name == "Hidden/InternalErrorShader")
    {
        // Fallback для URP
        mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
    }
    mat.renderQueue = 3000;
    _lr.material = mat;

    _current = startPoint;
}

    void Update()
    {
        // Интегрируем несколько шагов за кадр
        for (int i = 0; i < drawSpeed; i++)
            Step();

        UpdateRenderer();

        // Медленное вращение всего аттрактора
        if (rotate)
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    // Метод Рунге-Кутта 4-го порядка для точности
    void Step()
    {
        Vector3 k1 = Lorenz(_current);
        Vector3 k2 = Lorenz(_current + k1 * (dt / 2f));
        Vector3 k3 = Lorenz(_current + k2 * (dt / 2f));
        Vector3 k4 = Lorenz(_current + k3 * dt);

        _current += (k1 + 2f * k2 + 2f * k3 + k4) * (dt / 6f);

        _points.AddLast(_current * scale);

        if (_points.Count > maxPoints)
            _points.RemoveFirst();
    }

    // Система уравнений Лоренца:
    // dx/dt = σ(y - x)
    // dy/dt = x(ρ - z) - y
    // dz/dt = xy - βz
    Vector3 Lorenz(Vector3 p)
    {
        float dx = sigma * (p.y - p.x);
        float dy = p.x * (rho - p.z) - p.y;
        float dz = p.x * p.y - beta * p.z;
        return new Vector3(dx, dy, dz);
    }

    void UpdateRenderer()
{
    int count = _points.Count;
    if (count < 2) return;

    _lr.positionCount = count;

    var positions = new Vector3[count];
    int i = 0;
    foreach (var p in _points)
        positions[i++] = p;
    _lr.SetPositions(positions);

    // Задаём градиент напрямую — теперь он работает
    if (colorGradient != null && colorGradient.colorKeys.Length > 0)
        _lr.colorGradient = colorGradient;

    _lr.widthCurve = new AnimationCurve(
        new Keyframe(0f, 0.3f),
        new Keyframe(1f, 1.0f));
}
}
