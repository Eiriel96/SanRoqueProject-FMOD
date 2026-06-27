using UnityEngine;
using UnityEngine.SceneManagement;

public class SanRoqueFmodMenuAudio : MonoBehaviour
{
    private enum MenuAudioLayer
    {
        Main,
        Options,
        Exit
    }

    [SerializeField] private float mainLayerInterval = 7f;
    [SerializeField] private float optionsLayerInterval = 5f;
    [SerializeField] private float exitLayerInterval = 3f;

    private static SanRoqueFmodMenuAudio instance;

    private MenuAudioLayer currentLayer = MenuAudioLayer.Main;
    private bool playedIntro;
    private float nextPulseTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        EnsureForScene(SceneManager.GetActiveScene());
    }

    public static void ShowMainLayer()
    {
        EnsureForScene(SceneManager.GetActiveScene());
        instance?.SetLayer(MenuAudioLayer.Main);
    }

    public static void ShowOptionsLayer()
    {
        EnsureForScene(SceneManager.GetActiveScene());
        instance?.SetLayer(MenuAudioLayer.Options);
    }

    public static void ShowExitLayer()
    {
        EnsureForScene(SceneManager.GetActiveScene());
        instance?.SetLayer(MenuAudioLayer.Exit);
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureForScene(scene);
    }

    private static void EnsureForScene(Scene scene)
    {
        if (scene.name != "Menu_Scene") return;
        if (instance != null) return;

        GameObject audioObject = new GameObject("SanRoqueFmodMenuAudio");
        instance = audioObject.AddComponent<SanRoqueFmodMenuAudio>();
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
        if (!playedIntro)
        {
            playedIntro = true;
            SanRoqueFmodAudio.PlayOneShot(SanRoqueFmodEvent.MenuIntro);
        }

        nextPulseTime = Time.unscaledTime + 1.6f;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextPulseTime) return;

        PlayCurrentLayer();
        nextPulseTime = Time.unscaledTime + GetCurrentInterval();
    }

    private void SetLayer(MenuAudioLayer nextLayer)
    {
        if (currentLayer == nextLayer) return;

        currentLayer = nextLayer;
        PlayCurrentLayer();
        nextPulseTime = Time.unscaledTime + GetCurrentInterval();
    }

    private void PlayCurrentLayer()
    {
        switch (currentLayer)
        {
            case MenuAudioLayer.Options:
                SanRoqueFmodAudio.PlayOneShot(SanRoqueFmodEvent.MenuOptions);
                break;
            case MenuAudioLayer.Exit:
                SanRoqueFmodAudio.PlayOneShot(SanRoqueFmodEvent.MenuExitHover);
                break;
            default:
                SanRoqueFmodAudio.PlayOneShot(SanRoqueFmodEvent.MenuMain);
                break;
        }
    }

    private float GetCurrentInterval()
    {
        switch (currentLayer)
        {
            case MenuAudioLayer.Options:
                return optionsLayerInterval;
            case MenuAudioLayer.Exit:
                return exitLayerInterval;
            default:
                return mainLayerInterval;
        }
    }
}
