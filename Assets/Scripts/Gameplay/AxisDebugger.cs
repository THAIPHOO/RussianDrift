// AxisDebugger.cs — временный, удали после настройки
using UnityEngine;

public class AxisDebugger : MonoBehaviour
{
    void Update()
    {
        // Показывает все оси в консоль
        for (int i = 1; i <= 10; i++)
        {
            float val = Input.GetAxis("Joy Axis " + i);
            if (Mathf.Abs(val) > 0.1f)
                Debug.Log($"Ось {i}: {val:F3}");
        }
        // Кнопки
        for (int i = 0; i < 10; i++)
        {
            if (Input.GetKeyDown((KeyCode)(350 + i)))
                Debug.Log($"Кнопка JoystickButton{i} нажата");
        }
    }
}