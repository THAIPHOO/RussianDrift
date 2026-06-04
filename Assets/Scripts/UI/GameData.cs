// Статический класс — существует пока работает приложение.
// Заменяет PlayerPrefs для передачи данных между сценами.
public static class GameData
{
    // Выборы игрока
    public static CarData   SelectedCar   { get; set; }
    public static TrackData SelectedTrack { get; set; }

    // Результаты заезда
    public static float FinalScore      { get; set; }
    public static float DriftScore      { get; set; }
    public static float SpeedBonus      { get; set; }
    public static float TrajectoryScore { get; set; }
    public static float TimeBonus       { get; set; }
    public static float BestLapTime     { get; set; }
    public static float MaxSpeedReached { get; set; }
    public static int   LapsCompleted   { get; set; }

    public static void ResetRaceData()
    {
        FinalScore = DriftScore = SpeedBonus =
        TrajectoryScore = TimeBonus =
        BestLapTime = MaxSpeedReached = 0f;
        LapsCompleted = 0;
    }
}