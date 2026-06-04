
using UnityEngine;

// Считает очки по 4 критериям в реальном времени
public class DriftScorer : MonoBehaviour
{
    [Header("Пороги")]
    public float minAngle = 10f;   // меньше — не дрифт
    public float maxAngle = 70f;   // больше — занос без очков
    public float minSpeed = 15f;   // мин. скорость для дрифта

    private CarOnSurface    _car;
    private KleinBottleTrack _track;

    // ─── Публичные результаты ─────────────────────────
    public float TotalScore        { get; private set; }
    public float CurrentDriftAngle { get; private set; } // 😐 угол дрифта
    public float DriftScore        { get; private set; } // 👁 очки скольжения
    public float SpeedBonus        { get; private set; } // 😎 макс. скорость
    public float TrajectoryScore   { get; private set; } // 😭 траектория
    public float MaxSpeedReached   { get; private set; }

    // Внутреннее состояние
    private bool  _isDrifting;
    private float _driftChain;     // таймер непрерывного дрифта (мультипликатор)
    private float _trajectoryAcc;  // накопленное отклонение от центра

    void Awake()
    {
        _car   = GetComponent<CarOnSurface>();
        _track = FindAnyObjectByType<KleinBottleTrack>();
    }

    void Update()
    {
        ComputeDriftAngle();
        UpdateDriftScore();
        UpdateSpeedBonus();
        UpdateTrajectoryScore();

        TotalScore = DriftScore + SpeedBonus + TrajectoryScore;
    }

    // 😐 Угол дрифта в касательной плоскости поверхности
    // (проецируем вектор скорости на плоскость, перпендикулярную нормали)
    void ComputeDriftAngle()
    {
        if (_track == null) return;

        float   u      = _car.U;
        float   v      = _car.V;
        Vector3 normal = _track.SurfaceNormal(u, v);
        Vector3 fwd    = _track.Tangent(u, v);
        Vector3 right  = Vector3.Cross(normal, fwd).normalized;

        // Приближённый вектор скорости из параметров
        Vector3 velocity = fwd * _car.SpeedKph + right * (_car.V * 5f);

        // Убираем нормальную составляющую (проекция на касательную плоскость)
        Vector3 velSurf = velocity - Vector3.Dot(velocity, normal) * normal;
        Vector3 fwdSurf = fwd     - Vector3.Dot(fwd,     normal) * normal;

        CurrentDriftAngle = velSurf.magnitude > 0.01f
            ? Vector3.Angle(fwdSurf.normalized, velSurf.normalized)
            : 0f;
    }

    // 👁 Очки скольжения: угол × скорость × мультипликатор цепочки
    void UpdateDriftScore()
    {
        bool valid = CurrentDriftAngle > minAngle
                  && CurrentDriftAngle < maxAngle
                  && _car.SpeedKph     > minSpeed;

        if (valid)
        {
            _isDrifting = true;
            _driftChain += Time.deltaTime;

            float multiplier = 1f + Mathf.Floor(_driftChain / 3f); // x2 каждые 3с
            float t          = Mathf.InverseLerp(minAngle, maxAngle, CurrentDriftAngle);
            DriftScore      += t * (_car.SpeedKph / 100f) * multiplier * 10f * Time.deltaTime;
        }
        else
        {
            if (_isDrifting) _driftChain = 0f;
            _isDrifting = false;
        }
    }

    // 😎 Бонус за максимальную скорость
    void UpdateSpeedBonus()
    {
        MaxSpeedReached = Mathf.Max(MaxSpeedReached, _car.SpeedKph);
        SpeedBonus      = Mathf.InverseLerp(0f, _car.CarData.maxSpeed, MaxSpeedReached) * 500f;
    }

    // 😭 Соответствие оптимальной траектории: минимальное V-отклонение
    void UpdateTrajectoryScore()
    {
        _trajectoryAcc += Mathf.Abs(_car.V) * Time.deltaTime;
        float norm      = Mathf.InverseLerp(0f, 60f, _trajectoryAcc);
        TrajectoryScore = (1f - norm) * 300f;
    }

    // ☠️ Бонус за оставшееся время (вызывает TimerManager)
    public float GetTimeBonus(float remainingTime) =>
        Mathf.Max(0f, remainingTime * 5f);

    public float GetFinalScore(float remainingTime)
    {
        float final = DriftScore + SpeedBonus + TrajectoryScore + GetTimeBonus(remainingTime);
        // Сохранить в GameData для экрана результатов
        GameData.FinalScore      = final;
        GameData.DriftScore      = DriftScore;
        GameData.SpeedBonus      = SpeedBonus;
        GameData.TrajectoryScore = TrajectoryScore;
        GameData.TimeBonus       = GetTimeBonus(remainingTime);
        GameData.MaxSpeedReached = MaxSpeedReached;
        GameData.LapsCompleted   = _car.LapCount;
        return final;
    }
}