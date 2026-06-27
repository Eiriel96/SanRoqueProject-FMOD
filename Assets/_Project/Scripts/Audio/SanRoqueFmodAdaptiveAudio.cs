using UnityEngine;
using UnityEngine.SceneManagement;

public class SanRoqueFmodAdaptiveAudio : MonoBehaviour
{
    [Header("Ambiente")]
    [SerializeField] private float ambienceInterval = 10f;
    [SerializeField] private float ambienceChangeInterval = 28f;

    [Header("Musica")]
    [SerializeField] private float musicInterval = 18f;

    private static SanRoqueFmodAdaptiveAudio instance;

    private bool highAmbienceLayer;
    private float nextAmbienceTime;
    private float nextAmbienceChangeTime;
    private float nextMusicTime;
    private SanRoqueFmodEvent currentMusicEvent = SanRoqueFmodEvent.MusicExplore;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        EnsureForScene(SceneManager.GetActiveScene());
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureForScene(scene);
    }

    private static void EnsureForScene(Scene scene)
    {
        if (scene.name != "Main_Scene") return;
        if (instance != null) return;

        GameObject audioObject = new GameObject("SanRoqueFmodAdaptiveAudio");
        instance = audioObject.AddComponent<SanRoqueFmodAdaptiveAudio>();
    }

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void OnEnable()
    {
        nextAmbienceTime = 0f;
        nextMusicTime = 0f;
        nextAmbienceChangeTime = Time.unscaledTime + ambienceChangeInterval;
    }

    private void Update()
    {
        UpdateMusicState();
        UpdateAmbienceLayer();
        PulseAmbience();
        PulseMusic();
    }

    private void UpdateMusicState()
    {
        SanRoqueFmodEvent nextMusicEvent;

        if (GameManager.CurrentState == GameState.GameOver)
            nextMusicEvent = SanRoqueFmodEvent.MusicTension;
        else if (GameManager.CurrentState == GameState.InMenu || Mathf.Approximately(Time.timeScale, 0f))
            nextMusicEvent = SanRoqueFmodEvent.MusicPause;
        else
            nextMusicEvent = SanRoqueFmodEvent.MusicExplore;

        if (currentMusicEvent == nextMusicEvent) return;

        currentMusicEvent = nextMusicEvent;
        SanRoqueFmodAudio.PlayOneShot(currentMusicEvent);
        nextMusicTime = Time.unscaledTime + musicInterval;
    }

    private void UpdateAmbienceLayer()
    {
        if (Time.unscaledTime < nextAmbienceChangeTime) return;

        highAmbienceLayer = !highAmbienceLayer;
        SanRoqueFmodAudio.PlayOneShot(GetCurrentAmbienceEvent());
        nextAmbienceTime = Time.unscaledTime + ambienceInterval;
        nextAmbienceChangeTime = Time.unscaledTime + ambienceChangeInterval;
    }

    private void PulseAmbience()
    {
        if (Time.unscaledTime < nextAmbienceTime) return;

        SanRoqueFmodAudio.PlayOneShot(GetCurrentAmbienceEvent());
        nextAmbienceTime = Time.unscaledTime + ambienceInterval;
    }

    private void PulseMusic()
    {
        if (Time.unscaledTime < nextMusicTime) return;

        SanRoqueFmodAudio.PlayOneShot(currentMusicEvent);
        nextMusicTime = Time.unscaledTime + musicInterval;
    }

    private SanRoqueFmodEvent GetCurrentAmbienceEvent()
    {
        return highAmbienceLayer
            ? SanRoqueFmodEvent.AmbienceShelterHigh
            : SanRoqueFmodEvent.AmbienceShelterLow;
    }
}
