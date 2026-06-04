using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ResultsUploader : MonoBehaviour
{
    [Header("Сервер")]
    public string serverUrl = "http://localhost:5000";

    // Вызывается из InGameResults или TimerManager после финиша
    public void UploadResult()
    {
        StartCoroutine(SendResult());
    }

    IEnumerator SendResult()
    {
        // Формируем JSON с результатами из GameData
        string json = JsonUtility.ToJson(new ResultData
        {
            playerName = "Player",
            carName    = GameData.SelectedCar?.carName    ?? "Unknown",
            trackName  = GameData.SelectedTrack?.trackName ?? "Klein",
            finalScore = GameData.FinalScore,
            driftScore = GameData.DriftScore,
            maxSpeed   = GameData.MaxSpeedReached,
            laps       = GameData.LapsCompleted
        });

        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        using var req = new UnityWebRequest(serverUrl + "/results", "POST");
        req.uploadHandler   = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
            Debug.Log("[DB] Результат сохранён!");
        else
            Debug.LogWarning($"[DB] Ошибка: {req.error}");
    }

    // Загрузить таблицу лидеров
    public void LoadLeaderboard()
    {
        StartCoroutine(GetLeaderboard());
    }

    IEnumerator GetLeaderboard()
    {
        using var req = UnityWebRequest.Get(serverUrl + "/leaderboard");
        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            Debug.Log($"[DB] Лидеры:\n{req.downloadHandler.text}");
            // Здесь можно распарсить и показать в UI
        }
    }

    [System.Serializable]
    class ResultData
    {
        public string playerName;
        public string carName;
        public string trackName;
        public float  finalScore;
        public float  driftScore;
        public float  maxSpeed;
        public int    laps;
    }
}