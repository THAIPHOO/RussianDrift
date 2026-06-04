using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Тексты")]
    public TMP_Text speedText;
    public TMP_Text timerText;
    public TMP_Text driftScoreText;

    [Header("Панель паузы")]
    public GameObject pausePanel;

    private CarOnSurface _car;
    private DriftScorer  _scorer;
    private TimerManager _timer;

    void Start()
    {
        _car    = FindAnyObjectByType<CarOnSurface>();
        _scorer = FindAnyObjectByType<DriftScorer>();
        _timer  = FindAnyObjectByType<TimerManager>();

        if (pausePanel) pausePanel.SetActive(false);
    }

    void Update()
    {
        // Скорость
        if (_car && speedText)
            speedText.text = $"{Mathf.RoundToInt(_car.SpeedKph)} км/ч";

        // Таймер
        if (_timer && timerText)
        {
            float rem = _timer.RemainingTime;
            timerText.text = $"{Mathf.FloorToInt(rem/60):00}:{Mathf.FloorToInt(rem%60):00}";
        }

        // Очки дрифта
        if (_scorer && driftScoreText)
            driftScoreText.text = $"Дрифт: {_scorer.DriftScore:F0}";

        // Пауза
        if (Input.GetKeyDown(KeyCode.Escape) && pausePanel)
            pausePanel.SetActive(!pausePanel.activeSelf);
    }
}