using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    [Header("Тексты")]
    public TMP_Text titleText;
    public TMP_Text scoreText;
    public TMP_Text driftText;
    public TMP_Text speedText;
    public TMP_Text lapText;

    [Header("Кнопки")]
    public Button restartBtn;
    public Button menuBtn;

    void Start()
    {
        // Показать результаты из GameData
        scoreText.text = $"СЧЁТ: {GameData.FinalScore:F0}";
        driftText.text = $"Дрифт: {GameData.DriftScore:F0}";
        speedText.text = $"Макс. скорость: {GameData.MaxSpeedReached:F0} км/ч";
        lapText.text   = $"Кругов: {GameData.LapsCompleted}";

        restartBtn.onClick.AddListener(() => SceneManager.LoadScene("1_CarSelect"));
        menuBtn   .onClick.AddListener(() => SceneManager.LoadScene("0_MainMenu"));

        // Сохранить рекорд
        float prev = PlayerPrefs.GetFloat("BestScore", 0f);
        if (GameData.FinalScore > prev)
        {
            PlayerPrefs.SetFloat("BestScore", GameData.FinalScore);
            titleText.text = "НОВЫЙ РЕКОРД! 🔥";
        }
        else
        {
            titleText.text = "РЕЗУЛЬТАТЫ";
        }
    }
}