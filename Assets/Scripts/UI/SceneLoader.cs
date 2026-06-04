using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Header("UI загрузки")]
    public GameObject loadingScreen;
    public Slider     progressBar;
    public TMP_Text   progressText;
    public TMP_Text   tipText;          // подсказка во время загрузки

    private static readonly string[] Tips =
    {
        "Один круг по бутылке Клейна — и ты уже вверх тормашками!",
        "Оптимальная траектория: держись центра трассы",
        "Дрифт начинается при угле > 10° между скоростью и корпусом"
    };

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName) =>
        StartCoroutine(LoadAsync(sceneName));

    IEnumerator LoadAsync(string sceneName)
    {
        loadingScreen.SetActive(true);
        if (tipText) tipText.text = Tips[Random.Range(0, Tips.Length)];

        var op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            float progress  = Mathf.Clamp01(op.progress / 0.9f);
            progressBar.value  = progress;
            progressText.text  = $"{Mathf.RoundToInt(progress * 100)}%";

            if (op.progress >= 0.9f) op.allowSceneActivation = true;
            yield return null;
        }

        loadingScreen.SetActive(false);
    }
}