
using UnityEngine;

// Машина движется строго по поверхности бутылки Клейна
// Позиция и ориентация вычисляются из параметров (u, v) каждый FixedUpdate
[RequireComponent(typeof(Rigidbody))]
public class CarOnSurface : MonoBehaviour
{
    // ─── Ссылки ───────────────────────────────────────
    [Header("Данные")]
    public KleinBottleTrack track;
    public CarData          data;

    // ─── Переменные персонажа ─────────────────────────
    // u — прогресс вдоль трассы [0, 2π]
    // v — поперечная позиция (дрифт смещает это значение)
    [HideInInspector] public float U;
    [HideInInspector] public float V;

    private float _speed;        // продольная скорость (условн. ед.)
    private float _lateralSpeed; // боковая скорость (дрифт)
    private bool  _handbrake;

    private Rigidbody _rb;

    // ─── Публичные свойства (для DriftScorer, HUD, сети) ───
    public float   SpeedKph    => _speed * 10f;
    public int     LapCount    { get; private set; }
    public float   LastLapTime { get; private set; }
    public CarData CarData     => data;

    private float _lapTimer;
    private float _prevU;
    private Quaternion _smoothRotation;
  private Vector3 _lastNormal = Vector3.up; 
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.useGravity  = false;
        _rb.constraints = RigidbodyConstraints.FreezeRotation;
        if (GameData.SelectedCar != null)
            data = GameData.SelectedCar;
        U = 0f;
        V = 0f;

        // Инициализировать поворот из реальной поверхности, не из identity
        if (track != null)
        {
            Vector3 normal = track.SurfaceNormal(U, V);
            Vector3 fwd    = track.Tangent(U, V);
            _smoothRotation = Quaternion.LookRotation(fwd, normal);
         _lastNormal     = normal;}
        else
        {
            _smoothRotation = Quaternion.identity;
        }
    // Заменить визуальный меш на выбранный префаб
if (GameData.SelectedCar?.prefab != null)
{
    // Удалить всех детей безопасно
var children = new System.Collections.Generic.List<GameObject>();
foreach (Transform child in transform)
    children.Add(child.gameObject);
foreach (var child in children)
    Destroy(child);

    // Создать новый
    var newMesh = Instantiate(GameData.SelectedCar.prefab,
                              transform.position,
                              transform.rotation);
    newMesh.transform.SetParent(transform);
    newMesh.transform.localPosition = Vector3.zero;
    newMesh.transform.localRotation = Quaternion.identity;
newMesh.transform.localScale = data.modelScale;
  //  var colorizer = newMesh.AddComponent<CarColorizer>();
 // colorizer.Init(data);
    foreach (var col in newMesh.GetComponentsInChildren<Collider>())
        Destroy(col);
    foreach (var rb in newMesh.GetComponentsInChildren<Rigidbody>())
        Destroy(rb);
}}
    // Ввод — в Update (плавнее отклик)
    
void Update()
{
    _handbrake = Input.GetKey(KeyCode.Space);
    _lapTimer += Time.deltaTime;
}
    // Физика — в FixedUpdate (синхронизация с физическим движком)
    void FixedUpdate()
    {
        ProcessInput();
        MoveAlongSurface();
        AlignToSurface();
        CheckLap();
    }

    void ProcessInput()
{
    float throttle = Input.GetAxis("Vertical");
    float steer    = Input.GetAxis("Horizontal");
    bool  brake    = Input.GetKey(KeyCode.Space);

    if (throttle > 0.05f)
    {
        _speed += throttle * data.acceleration * Time.fixedDeltaTime;
    }
    else if (throttle < -0.05f)
    {
        if (_speed > 0.01f)
            _speed -= data.acceleration * 2f * Time.fixedDeltaTime;
        else
            _speed += throttle * data.acceleration * 0.5f * Time.fixedDeltaTime;
    }
    else
    {
        // Нет ввода — резкое торможение в обе стороны
    if (_speed > 0f)
        _speed = Mathf.Max(0f, _speed - data.acceleration * Time.fixedDeltaTime);
    else if (_speed < 0f)
        _speed = Mathf.Min(0f, _speed + data.acceleration * Time.fixedDeltaTime);
    }

    float maxF =  data.maxSpeed / 10f;
    float maxB = -data.maxSpeed / 25f;
    _speed = Mathf.Clamp(_speed, maxB, maxF);

    float lateralStrength = brake ? data.driftForce * 3f : data.driftForce * 0.6f;
    float friction        = brake ? data.driftFriction   : data.gripFriction;
    _lateralSpeed = Mathf.Lerp(_lateralSpeed,
                               steer * _speed * lateralStrength, friction);
}
void MoveAlongSurface()
{
    if (!track) return;

    float deltaU = _speed * Time.fixedDeltaTime
                 / (track.TotalULength / (Mathf.PI * 2f));
    U = (U + deltaU + Mathf.PI * 2f) % (Mathf.PI * 2f); // +2π чтобы не было отрицательного

    V += _lateralSpeed * Time.fixedDeltaTime;

    if (GameData.SelectedTrack?.shape == KleinShape.Torus)
        V = ((V % (Mathf.PI * 2f)) + Mathf.PI * 2f) % (Mathf.PI * 2f);
    else
        V = Mathf.Clamp(V, -track.data.roadWidth, track.data.roadWidth);
}

    // Вычислить позицию/ориентацию из (u,v) и переместить Rigidbody
    void AlignToSurface()
    {
       if (!track) return;

    Vector3 pos    = track.KleinPoint(U, V);
    Vector3 normal = track.SurfaceNormal(U, V);
    Vector3 fwd    = track.Tangent(U, V);

    // Сравниваем новую нормаль с предыдущей.
    // Если они почти противоположны (dot < 0) — это флип бутылки Клейна.
    // В этом случае инвертируем нормаль чтобы машина не переворачивалась.
    if (Vector3.Dot(normal, _lastNormal) < 0f)
        normal = -normal;

    _lastNormal = normal;

    pos += normal * 0.3f;

    Quaternion targetRot = Quaternion.LookRotation(fwd, normal);
    _smoothRotation = Quaternion.Slerp(
        _smoothRotation, targetRot, 8f * Time.fixedDeltaTime);

    _rb.MovePosition(pos);
    _rb.MoveRotation(_smoothRotation);
    }

    void CheckLap()
{
    if (_prevU > Mathf.PI * 1.85f && U < Mathf.PI * 0.15f)
    {
        LapCount++;
        LastLapTime = _lapTimer;
        _lapTimer   = 0f;
        Debug.Log($"[Car] Круг {LapCount}");

        // Убери или увеличь это условие:
        // если хочешь чтобы игра заканчивалась только по таймеру — закомментируй блок ниже
        if (LapCount >= (GameData.SelectedTrack?.totalLaps ?? 2))
            FindAnyObjectByType<TimerManager>()?.Stop();
    }
    _prevU = U;
}
}