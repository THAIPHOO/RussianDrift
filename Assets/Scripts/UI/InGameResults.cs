using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class InGameResults : MonoBehaviour
{
    [Header("Панель результатов")]
    public GameObject resultsPanel;   // Canvas с результатами
    public TMP_Text   scoreText;
    public TMP_Text   driftText;
    public TMP_Text   speedText;
    public TMP_Text   lapText;
    public TMP_Text   titleText;
    public Button     restartBtn;
    public Button     menuBtn;

    [Header("Камера")]
    public CameraRig  cameraRig;
    public float      zoomOutDistance = 25f;  // дистанция финального ракурса
    public float      zoomOutHeight   = 15f;
    public float      transitionTime  = 3f;   // секунды анимации камеры

    void Start()
    {
        if (resultsPanel) resultsPanel.SetActive(false);

        restartBtn.onClick.AddListener(() => SceneManager.LoadScene("1_CarSelect"));
        menuBtn   .onClick.AddListener(() => SceneManager.LoadScene("0_MainMenu"));
    }

    public void Show()
    {
        StartCoroutine(ShowSequence());
    var uploader = FindAnyObjectByType<ResultsUploader>();
uploader?.UploadResult();}

    IEnumerator ShowSequence()
    {
        // 1. Анимируем камеру — отъезжаем к виду всей бутылки
        if (cameraRig != null)
        {
            cameraRig.distance = zoomOutDistance;
            cameraRig.height   = zoomOutHeight;
            cameraRig.smoothTime = 0.5f;
        }

        // 2. Ждём пока камера отъедет
        yield return new WaitForSeconds(transitionTime);

        // 3. Показываем панель результатов
        if (resultsPanel) resultsPanel.SetActive(true);

        float prev = PlayerPrefs.GetFloat("BestScore", 0f);
        if (GameData.FinalScore > prev)
        {
            PlayerPrefs.SetFloat("BestScore", GameData.FinalScore);
            titleText.text = "🔥 НОВЫЙ РЕКОРД!";
        }
        else
        {
            titleText.text = "РЕЗУЛЬТАТЫ";
        }

        scoreText.text = $"СЧЁТ: {GameData.FinalScore:F0}";
        driftText.text = $"Дрифт: {GameData.DriftScore:F0}";
        speedText.text = $"Макс. скорость: {GameData.MaxSpeedReached:F0} км/ч";
        lapText  .text = $"Кругов: {GameData.LapsCompleted}";
    }
}
