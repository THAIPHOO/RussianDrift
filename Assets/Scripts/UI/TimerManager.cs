using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    [Header("Время по умолчанию (сек)")]
    public float timeLimit = 30f;   // ← поставь 30 для отладки

    public float RemainingTime       { get; private set; }
    public float RemainingNormalized => RemainingTime / _total;

    private float _total;
    private bool  _running;

    void Start()
    {
        // Берём из GameData если есть, иначе из Inspector
        _total        = (GameData.SelectedTrack != null && GameData.SelectedTrack.timeLimit > 0)
                      ? GameData.SelectedTrack.timeLimit
                      : timeLimit;
        RemainingTime = _total;
        _running      = true;
        Debug.Log($"[Timer] Старт. Время: {_total}с");
    }

    void Update()
    {
        if (!_running) return;

        RemainingTime -= Time.deltaTime;

        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            _running      = false;
            Finish();
        }
    }

    public void Stop()
    {
        _running = false;
        Finish();
    }

    void Finish()
{
    var scorer = FindAnyObjectByType<DriftScorer>();
    if (scorer != null)
    {
        GameData.FinalScore      = scorer.TotalScore;
        GameData.DriftScore      = scorer.DriftScore;
        GameData.MaxSpeedReached = scorer.MaxSpeedReached;
        GameData.LapsCompleted   = FindAnyObjectByType<CarOnSurface>()?.LapCount ?? 0;
    }

    // Не переходим в другую сцену — показываем результаты прямо здесь
    var results = FindAnyObjectByType<InGameResults>();
    if (results != null)
        results.Show();
    else
        SceneManager.LoadScene("3_Results"); // fallback
}
}