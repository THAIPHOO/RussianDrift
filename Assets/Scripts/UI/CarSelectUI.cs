using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CarSelectUI : MonoBehaviour
{
    [Header("Данные машин")]
    public CarData[] cars;           // перетащи 3 CarData ассета

    [Header("Превью")]
    public Transform previewPoint;   // пустой объект в центре сцены

    [Header("UI")]
    public TMP_Text  nameText;
    public TMP_Text  speedText;
    public TMP_Text  accelText;
    public Button    prevBtn;
    public Button    nextBtn;
    public Button    selectBtn;
[Header("Выбор трассы")]
public TrackData[] tracks;
public TMP_Text    trackNameText;
public Button      prevTrackBtn;
public Button      nextTrackBtn;

private int _trackIdx;

    private int        _idx;
    private GameObject _preview;

    void Start()
    {
        prevBtn  .onClick.AddListener(() => Show(_idx - 1));
        nextBtn  .onClick.AddListener(() => Show(_idx + 1));
        selectBtn.onClick.AddListener(Select);

        GameData.SelectedTrack = Resources.Load<TrackData>("KleinTrack");
        Show(0);
        prevTrackBtn.onClick.AddListener(() => ShowTrack(_trackIdx - 1));
    nextTrackBtn.onClick.AddListener(() => ShowTrack(_trackIdx + 1));
    ShowTrack(0);
    }

void ShowTrack(int i)
{
    _trackIdx = (i + tracks.Length) % tracks.Length;
    trackNameText.text = tracks[_trackIdx].trackName;
    GameData.SelectedTrack = tracks[_trackIdx];
}
    void Show(int i)
    {
        _idx = (i + cars.Length) % cars.Length;
        var car = cars[_idx];

        nameText .text = car.carName;
        speedText.text = $"Скорость:  {car.maxSpeed} км/ч";
        accelText.text = $"Разгон:    {car.acceleration} м/с²";

        if (_preview) Destroy(_preview);
        if (car.prefab && previewPoint)
        {
            _preview = Instantiate(car.prefab,
                       previewPoint.position,
                       Quaternion.Euler(0, 30, 0));
            // Медленное вращение для красоты
            _preview.AddComponent<RotatePreview>();
        }
    }
void Select()
{
    GameData.SelectedCar   = cars[_idx];
    GameData.SelectedTrack = tracks[_trackIdx]; // ← и это
    SceneManager.LoadScene("2_KleinBottle");
}
    
}