
using UnityEngine;

public enum GameState { MainMenu, CarSelect, Racing, Paused, Results }

// Единственный экземпляр на всё время жизни игры (Singleton pattern)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }

    // Событие смены состояния (Observer pattern — подписчики в HUD, таймере и т.д.)
    public event System.Action<GameState> OnStateChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject); // переживает смену сцены
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState) return;
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        Debug.Log($"[GameManager] → {newState}");
    }

    public void StartRace()  { SetState(GameState.Racing);  Time.timeScale = 1f; }
    public void PauseRace()  { SetState(GameState.Paused);  Time.timeScale = 0f; }
    public void ResumeRace() { SetState(GameState.Racing);  Time.timeScale = 1f; }
    public void EndRace()    { SetState(GameState.Results); }
}