
using UnityEngine;
  public enum KleinShape { Bourke, Figure8, Mobius, Torus }

[CreateAssetMenu(menuName = "RussianDrift/Track Data", fileName = "KleinTrack")]
public class TrackData : ScriptableObject
{
    [Header("Трасса")]
    public string trackName = "Бутылка Клейна";
    public Sprite preview;
    public string sceneName = "2_KleinBottle";

    [Header("Форма")]
    public KleinShape shape = KleinShape.Bourke;  // ← добавь эту строку

    [Header("Параметры заезда")]
    public float timeLimit      = 120f;
    public int   totalLaps      = 2;
    public float optimalLapTime = 45f;

    [Header("Геометрия")]
    public float trackScale = 16f;
    public float tubeRadius = 4f;
    public float roadWidth  = 1.0f;
    public int   uSegments  = 200;
    public int   vSegments  = 48;
}