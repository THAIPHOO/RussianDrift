
using UnityEngine;

// Создать ассет: ПКМ по папке → Create → RussianDrift → Car Data
[CreateAssetMenu(menuName = "RussianDrift/Car Data", fileName = "NewCar")]
public class CarData : ScriptableObject
{
    [Header("Информация")]
    public string   carName = "ВАЗ-2107";
    public Sprite   preview;
    public GameObject prefab;
public Vector3 modelScale = Vector3.one; // X Y Z — по умолчанию 1 1 1
    [Header("Характеристики")]
    [Range(20f,  200f)] public float maxSpeed      = 80f;   // км/ч
    [Range(1f,   20f)]  public float acceleration  = 8f;    // м/с²
    [Range(10f,  60f)]  public float maxSteerAngle = 30f;   // градусы

    [Header("Физика дрифта")]
    [Range(0.01f, 0.5f)] public float driftFriction = 0.05f; // скольжение при ручнике
    [Range(0.5f,  1.0f)] public float gripFriction  = 0.85f; // нормальное сцепление
    [Range(1f,    5f)]   public float driftForce    = 2f;    // боковое усилие

[Header("Цвет и свечение")]
public bool  overrideColor  = false;        // включи только для серых
public Color carColor       = Color.white;  // новый цвет кузова
public Color glowColor      = Color.cyan;   // цвет свечения
public float glowIntensity  = 1f;           // яркость (0 = нет свечения)
public float glowPulseSpeed = 2f;           // скорость пульсации
    // Геттер — нормализованная скорость для UI (инкапсуляция логики)
    public float NormalizedSpeed(float currentKph) =>
        Mathf.Clamp01(currentKph / maxSpeed);
}