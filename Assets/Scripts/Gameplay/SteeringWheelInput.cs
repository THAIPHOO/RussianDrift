using UnityEngine;

public class SteeringWheelInput : MonoBehaviour
{
    [Header("Режим управления")]
    public bool useMouse = true;

    [Header("Чувствительность мыши")]
    public float mouseSteerSensitivity  = 0.8f;
    public float mouseScrollSensitivity = 15f;

    [Header("Руль (когда подключён)")]
    public float deadzone = 0.05f;

    private bool   _wheelDetected;
    private float  _steerAccum; // накопленный поворот руля от мыши

    void Start()
    {
        foreach (var j in Input.GetJoystickNames())
            if (!string.IsNullOrEmpty(j)) { _wheelDetected = true; break; }

        Debug.Log(_wheelDetected ? "[Wheel] Руль найден" : "[Wheel] Руль не найден");
    }

    void Update()
    {
        if (useMouse)
        {
             float keyboard = Input.GetAxis("Vertical");
        float keySteer = Input.GetAxis("Horizontal");
        
        Debug.Log($"keyboard={keyboard:F2} steer={keySteer:F2}"); // добавь эту строку
      // Мышь X накапливается и медленно возвращается к центру
            _steerAccum += Input.GetAxis("Mouse X") * mouseSteerSensitivity;
            _steerAccum  = Mathf.Clamp(_steerAccum, -1f, 1f);
            _steerAccum  = Mathf.MoveTowards(_steerAccum, 0f, Time.deltaTime * 1.5f);

            // Газ — скролл мыши ИЛИ клавиши W/S
            float scroll   = Input.GetAxis("Mouse ScrollWheel") * mouseScrollSensitivity;
            //  float keyboard = Input.GetAxis("Vertical"); // W/S работают параллельно
            float throttle = Mathf.Clamp(scroll + keyboard, -1f, 1f);

            // Руль — мышь ИЛИ A/D клавиши
            //  float keySteer = Input.GetAxis("Horizontal");
            float steer    = Mathf.Clamp(_steerAccum + keySteer, -1f, 1f);

            InputOverride.Set("Horizontal", steer);
            InputOverride.Set("Vertical",   throttle);
            return;
        }

        // Режим реального руля
        if (!_wheelDetected) return;
        float ws = Input.GetAxis("Horizontal") * 1f;
        float wt = Input.GetAxis("Vertical")   * 1f;
        if (Mathf.Abs(ws) < deadzone) ws = 0f;
        if (Mathf.Abs(wt) < deadzone) wt = 0f;
        InputOverride.Set("Horizontal", ws);
        InputOverride.Set("Vertical",   wt);
        if (Input.GetKey(KeyCode.JoystickButton0))
            InputOverride.SetHandbrake(true);
    }
}