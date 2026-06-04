using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Треки")]
    public AudioClip[] tracks;

    private AudioSource _source;
    private int         _lastIdx = -1;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _source = GetComponent<AudioSource>();
        _source.loop = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Музыка только на сцене гонки
        if (scene.name == "2_KleinBottle")
            PlayRandom();
        else
            _source.Stop();
    }

    void Update()
    {
        // Если трек закончился — следующий рандомный
        if (_source.isPlaying == false && 
            SceneManager.GetActiveScene().name == "2_KleinBottle")
            PlayRandom();
    }

    void PlayRandom()
    {
        if (tracks.Length == 0) return;

        // Не повторять предыдущий трек
        int idx;
        do { idx = Random.Range(0, tracks.Length); }
        while (tracks.Length > 1 && idx == _lastIdx);

        _lastIdx       = idx;
        _source.clip   = tracks[idx];
        _source.Play();
    }
}
