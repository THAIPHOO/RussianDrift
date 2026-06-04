
using UnityEngine;
using TMPro;

// Машина-призрак движется по оптимальной траектории (v=0, центр трассы).
// Не использует Rigidbody — только Transform: чистая кинематическая навигация.
public class PaceCar : MonoBehaviour
{
    [Header("Параметры")]
    public KleinBottleTrack track;
    public float speed       = 0.04f;  // скорость в u-единицах/с
    public float startOffset = 1.0f;   // начальный сдвиг от u=0 (рад)

    [Header("UI")]
    public TMP_Text gapText;           // "+1.2с" над машиной

    private float _u;
    private CarOnSurface _player;

    void Start()
    {
        _u      = startOffset;
        _player = FindAnyObjectByType<CarOnSurface>();
    }

    // NPC навигация: движение по центральной линии через Transform
    void FixedUpdate()
    {
        _u = (_u + speed * Time.fixedDeltaTime) % (Mathf.PI * 2f);

        Vector3 pos    = track.KleinPoint(_u, 0f);
        Vector3 normal = track.SurfaceNormal(_u, 0f);
        Vector3 fwd    = track.Tangent(_u);

        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd, normal));
    }

    void Update()
    {
        if (gapText && _player != null)
        {
            float gap = GetGapToPlayer(_player);
            gapText.text = gap > 0 ? $"+{gap:F1}s" : $"{gap:F1}s";
        }
    }

    // Дистанция (в радианах u) от NPC до игрока
    public float GetGapToPlayer(CarOnSurface player)
    {
        float delta = _u - player.U;
        if (delta < 0) delta += Mathf.PI * 2f;
        // Конвертировать в секунды (приближённо)
        return delta / speed;
    }
}