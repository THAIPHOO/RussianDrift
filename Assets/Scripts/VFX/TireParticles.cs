using UnityEngine;

// Прикрепить к машине. Назначить ParticleSystem на каждое колесо.
public class TireParticles : MonoBehaviour
{
    [Header("Частицы")]
    public ParticleSystem[] tireSmoke;     // дым (по 1 на колесо, итого 4)
    public ParticleSystem[] impactSparks;  // искры при столкновении

    [Header("Настройки")]
    public float minDriftAngle = 10f;
    public float heavyDrift    = 45f;      // угол "тяжёлого" дыма

    private CarOnSurface _car;
    private DriftScorer  _scorer;

    void Awake()
    {
        _car    = GetComponent<CarOnSurface>();
        _scorer = GetComponent<DriftScorer>();
    }

    void Update()
    {
        float angle = _scorer?.CurrentDriftAngle ?? 0f;
        float t     = Mathf.InverseLerp(minDriftAngle, heavyDrift, angle);
        bool  drift = angle > minDriftAngle;

        foreach (var ps in tireSmoke)
        {
            // Интенсивность выброса зависит от угла дрифта
            var em = ps.emission;
            em.rateOverTime = drift ? Mathf.Lerp(5f, 80f, t) : 0f;

            // Цвет дыма: белый → серый при усилении дрифта
            var col = ps.colorOverLifetime;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.Lerp(Color.white, Color.gray, t), 0f),
                        new GradientColorKey(Color.clear, 1f) },
                new[] { new GradientAlphaKey(0.6f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
        }
    }

    // Вызывается при столкновении (OnCollisionEnter на машине)
    public void EmitImpactSparks(Vector3 hitPoint)
    {
        foreach (var ps in impactSparks)
        {
            ps.transform.position = hitPoint;
            ps.Emit(30);
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.relativeVelocity.magnitude > 2f)
            EmitImpactSparks(col.contacts[0].point);
    }
}