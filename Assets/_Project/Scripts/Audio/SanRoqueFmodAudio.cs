using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class SanRoqueFmodAudio : MonoBehaviour
{
    [Serializable]
    private struct EventPathBinding
    {
        public SanRoqueFmodEvent eventId;
        public string eventPath;
    }

    private static readonly Dictionary<SanRoqueFmodEvent, string> DefaultEventPaths =
        new Dictionary<SanRoqueFmodEvent, string>
        {
            { SanRoqueFmodEvent.MenuMain, "event:/Menu/Main" },
            { SanRoqueFmodEvent.MenuOptions, "event:/Menu/Options" },
            { SanRoqueFmodEvent.MenuExitHover, "event:/Menu/ExitHover" },
            { SanRoqueFmodEvent.AmbienceShelterLow, "event:/Ambience/ShelterLow" },
            { SanRoqueFmodEvent.AmbienceShelterHigh, "event:/Ambience/ShelterHigh" },
            { SanRoqueFmodEvent.MusicExplore, "event:/Music/Explore" },
            { SanRoqueFmodEvent.MusicPause, "event:/Music/Pause" },
            { SanRoqueFmodEvent.MusicTension, "event:/Music/Tension" },
            { SanRoqueFmodEvent.MenuIntro, "event:/Menu/Intro" },
            { SanRoqueFmodEvent.UIStartOfDay, "event:/UI/StartOfDayStinger" },
            { SanRoqueFmodEvent.UIPurchase, "event:/UI/PurchaseSuccess" },
            { SanRoqueFmodEvent.UICannotAfford, "event:/UI/PurchaseDenied" },
            { SanRoqueFmodEvent.UIEndOfDay, "event:/UI/EndOfDayStinger" },
            { SanRoqueFmodEvent.UIGameOver, "event:/UI/GameOverStinger" },
            { SanRoqueFmodEvent.ShelterUnlock, "event:/Shelter/UnlockPenStinger" },
            { SanRoqueFmodEvent.AnimalBark, "event:/Animals/BarkAction" },
            { SanRoqueFmodEvent.AnimalHappy, "event:/Animals/HappyAction" },
            { SanRoqueFmodEvent.AnimalSad, "event:/Animals/SadAction" },
            { SanRoqueFmodEvent.AnimalAngry, "event:/Animals/AngryAction" },
            { SanRoqueFmodEvent.AnimalEat, "event:/Animals/EatAction" },
            { SanRoqueFmodEvent.AnimalDrink, "event:/Animals/DrinkAction" },
            { SanRoqueFmodEvent.AnimalPetting, "event:/Animals/PettingAction" },
            { SanRoqueFmodEvent.AnimalMedicine, "event:/Animals/MedicineAction" }
        };

    [Header("FMOD Banks")]
    [SerializeField] private string[] banksToLoad = { "Master", "Master.strings", "SFX", "UI", "Ambience", "Music" };

    [Header("FMOD Events")]
    [SerializeField] private EventPathBinding[] eventPathBindings;

    private readonly Dictionary<SanRoqueFmodEvent, string> eventPaths =
        new Dictionary<SanRoqueFmodEvent, string>();

    private static SanRoqueFmodAudio instance;
    private static Type runtimeManagerType;
    private static bool triedFindingRuntimeManager;
    private static bool warnedMissingFmod;

    private bool banksLoaded;

    public static void PlayOneShot(SanRoqueFmodEvent eventId)
    {
        EnsureInstance().PlayOneShotInternal(eventId, null);
    }

    public static void PlayOneShot(SanRoqueFmodEvent eventId, Vector3 position)
    {
        EnsureInstance().PlayOneShotInternal(eventId, position);
    }

    private static SanRoqueFmodAudio EnsureInstance()
    {
        if (instance != null) return instance;

        SanRoqueFmodAudio existing = FindAnyObjectByType<SanRoqueFmodAudio>();
        if (existing != null)
        {
            instance = existing;
            return instance;
        }

        GameObject audioObject = new GameObject("SanRoqueFmodAudio");
        instance = audioObject.AddComponent<SanRoqueFmodAudio>();
        DontDestroyOnLoad(audioObject);
        return instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        BuildEventPathLookup();
        TryLoadBanks();
    }

    private void BuildEventPathLookup()
    {
        eventPaths.Clear();

        foreach (KeyValuePair<SanRoqueFmodEvent, string> defaultPath in DefaultEventPaths)
            eventPaths[defaultPath.Key] = defaultPath.Value;

        if (eventPathBindings == null) return;

        for (int i = 0; i < eventPathBindings.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(eventPathBindings[i].eventPath))
                eventPaths[eventPathBindings[i].eventId] = eventPathBindings[i].eventPath;
        }
    }

    private void TryLoadBanks()
    {
        if (banksLoaded) return;

        Type runtimeType = GetRuntimeManagerType();
        if (runtimeType == null) return;

        if (banksToLoad == null)
        {
            banksLoaded = true;
            return;
        }

        for (int i = 0; i < banksToLoad.Length; i++)
        {
            string bankName = banksToLoad[i];
            if (string.IsNullOrWhiteSpace(bankName)) continue;

            InvokeLoadBank(runtimeType, bankName);
        }

        banksLoaded = true;
    }

    private void PlayOneShotInternal(SanRoqueFmodEvent eventId, Vector3? position)
    {
        BuildEventPathLookup();
        TryLoadBanks();

        Type runtimeType = GetRuntimeManagerType();
        if (runtimeType == null) return;

        if (!eventPaths.TryGetValue(eventId, out string eventPath) || string.IsNullOrWhiteSpace(eventPath))
            return;

        InvokePlayOneShot(runtimeType, eventPath, position);
    }

    private static Type GetRuntimeManagerType()
    {
        if (triedFindingRuntimeManager) return runtimeManagerType;

        triedFindingRuntimeManager = true;

        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            runtimeManagerType = assemblies[i].GetType("FMODUnity.RuntimeManager");
            if (runtimeManagerType != null) break;
        }

        if (runtimeManagerType == null && !warnedMissingFmod)
        {
            warnedMissingFmod = true;
            Debug.Log("[FMOD] FMOD Unity no esta importado todavia. Los eventos quedan configurados y se activaran al importar FMOD y sus Banks.");
        }

        return runtimeManagerType;
    }

    private static void InvokeLoadBank(Type runtimeType, string bankName)
    {
        try
        {
            MethodInfo loadBank = runtimeType.GetMethod(
                "LoadBank",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(string), typeof(bool) },
                null);

            if (loadBank != null)
            {
                loadBank.Invoke(null, new object[] { bankName, true });
                return;
            }

            loadBank = runtimeType.GetMethod(
                "LoadBank",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(string) },
                null);

            loadBank?.Invoke(null, new object[] { bankName });
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"[FMOD] No se pudo cargar el Bank '{bankName}': {exception.Message}");
        }
    }

    private static void InvokePlayOneShot(Type runtimeType, string eventPath, Vector3? position)
    {
        try
        {
            MethodInfo positionedPlayOneShot = runtimeType.GetMethod(
                "PlayOneShot",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(string), typeof(Vector3) },
                null);

            if (positionedPlayOneShot != null)
            {
                positionedPlayOneShot.Invoke(null, new object[] { eventPath, position ?? Vector3.zero });
                return;
            }

            MethodInfo playOneShot = runtimeType.GetMethod(
                "PlayOneShot",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(string) },
                null);

            if (playOneShot != null)
            {
                playOneShot.Invoke(null, new object[] { eventPath });
                return;
            }

            Debug.LogWarning($"[FMOD] No se encontro RuntimeManager.PlayOneShot para reproducir '{eventPath}'.");
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"[FMOD] No se pudo reproducir el Event '{eventPath}': {exception.Message}");
        }
    }
}
