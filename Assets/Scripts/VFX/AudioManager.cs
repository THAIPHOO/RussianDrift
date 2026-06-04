using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Аудио-миксер")]
    public AudioMixer masterMixer;            // создать в Audio → AudioMixer

    [Header("Фонк-треки 🧼")]
    public AudioClip[] phonkTracks;
    public AudioSource musicSource;

    [Header("SFX")]
    public AudioSource engineSource;
    public AudioSource driftSource;
    public AudioSource sfxSource;            // разовые звуки

    [Header("Клипы")]
    public AudioClip engineLoop;
    public AudioClip driftLoop;
    public AudioClip buttonClick;
    public AudioClip lapComplete;

    private int _trackIdx;
    private CarOnSurface _car;
    private DriftScorer  _scorer;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
    // Остальная инициализация — сразу
    PlayNextTrack();
    engineSource.clip = engineLoop;
    engineSource.loop = true;
    engineSource.Play();
    driftSource.clip = driftLoop;
    driftSource.loop = true;
    _car    = FindAnyObjectByType<CarOnSurface>();
    _scorer = FindAnyObjectByType<DriftScorer>();

    // Громкость — через кадр (macOS AudioMixer quirk)
    Invoke(nameof(ApplySavedVolumes), 0.1f);
    }

    void ApplySavedVolumes()
    {
    SetMusicVolume(PlayerPrefs.GetFloat("MusicVol", 0.7f));
    SetSFXVolume  (PlayerPrefs.GetFloat("SFXVol",   0.8f));
    }

    void Update()
    {
        UpdateEngine();
        UpdateDrift();

        // Следующий трек по окончании
        if (!musicSource.isPlaying) PlayNextTrack();
    }

    void UpdateEngine()
    {
        if (_car == null) return;
        float t = _car.CarData.NormalizedSpeed(_car.SpeedKph);
        engineSource.pitch  = Mathf.Lerp(0.5f, 2.0f, t);
        engineSource.volume = Mathf.Lerp(0.2f, 0.9f, t);
    }

    void UpdateDrift()
    {
        if (_scorer == null) return;
        bool drifting = _scorer.CurrentDriftAngle > 10f;

        if (drifting && !driftSource.isPlaying) driftSource.Play();
        else if (!drifting && driftSource.isPlaying) driftSource.Stop();

        if (drifting)
            driftSource.pitch = Mathf.Lerp(0.7f, 1.4f,
                _scorer.CurrentDriftAngle / 60f);
    }

    public void PlayNextTrack()
    {
        if (phonkTracks.Length == 0) return;
        musicSource.clip = phonkTracks[_trackIdx % phonkTracks.Length];
        musicSource.Play();
        _trackIdx++;
    }

    public void PlayLapComplete() => sfxSource.PlayOneShot(lapComplete);
    public void PlayClick()       => sfxSource.PlayOneShot(buttonClick);

    // dB формула для AudioMixer (логарифмическая шкала)
    public void SetMusicVolume(float v) =>
        masterMixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f);
    public void SetSFXVolume(float v) =>
        masterMixer.SetFloat("SFXVol",   Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f);
}
