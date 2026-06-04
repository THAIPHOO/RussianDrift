using UnityEngine;

// Вращает меши колёс, поворачивает передние синхронно с управлением.
// Дополни анимациями Animator Controller для кузовного крена.
public class WheelAnimator : MonoBehaviour
{
    [System.Serializable]
    public class Wheel
    {
        public Transform mesh;     // меш колеса (без коллайдера)
        public bool isFront;
    }

    [Header("Колёса")]
    public Wheel[] wheels;
    public float   wheelRadius     = 0.35f; // радиус (м) для расчёта оборотов
    public float   maxSteerVisual  = 25f;   // макс. поворот передних колёс

    [Header("Крен кузова")]
    public Transform body;                  // объект кузова
    public float     bodyRollAmount = 3f;   // макс. крен (градусы)
    public float     bodyRollSmooth = 5f;

    [Header("Animator (ключевая анимация)")]
    public Animator carAnimator;            // опционально

    private CarOnSurface _car;

    void Awake() => _car = GetComponentInParent<CarOnSurface>();

    void Update()
    {
        if (_car == null) return;

        float steer    = InputOverride.Get("Horizontal");
        float spinDeg  = (_car.SpeedKph / 3.6f) / wheelRadius * Mathf.Rad2Deg;

        foreach (var w in wheels)
        {
            // Вращение от скорости
            w.mesh.Rotate(spinDeg * Time.deltaTime, 0, 0, Space.Self);

            // Поворот передних колёс
            if (w.isFront)
            {
                var e = w.mesh.localEulerAngles;
                e.y = steer * maxSteerVisual;
                w.mesh.localEulerAngles = e;
            }
        }

        // Процедурный крен кузова при повороте
        if (body)
        {
            float targetRoll = -steer * bodyRollAmount;
            var   euler      = body.localEulerAngles;
            float current    = euler.z > 180f ? euler.z - 360f : euler.z;
            euler.z          = Mathf.LerpAngle(current, targetRoll,
                                                bodyRollSmooth * Time.deltaTime);
            body.localEulerAngles = euler;
        }

        // Ключевая анимация через Animator
        if (carAnimator)
        {
            carAnimator.SetFloat("Speed",  _car.SpeedKph / _car.CarData.maxSpeed);
            carAnimator.SetFloat("Steer",  steer);
            carAnimator.SetBool ("Drift",  (_car.GetComponent<DriftScorer>()?.CurrentDriftAngle ?? 0f) > 10f);
        }
    }
}