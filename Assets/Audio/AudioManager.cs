using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    [Header("Volume")]
    [Range(0, 1)]
    public float masterVolume = 1f;
    [Range(0, 1)]
    public float musicVolume = 1f;
    [Range(0, 1)]
    public float ambienceVolume = 1f;
    [Range(0, 1)]
    public float SFXVolume = 1f;

    private Bus masterBus;
    private Bus musicBus;
    private Bus ambienceBus;
    private Bus sfxBus;

    private List<EventInstance> eventInstances;
    private List<StudioEventEmitter> eventEmitters;
    private EventInstance ambienceEventInstance;
    private EventInstance musicEventInstance;
    public EventInstance valleyMusicInstance;

    private FMOD.GUID currentMusicGuid;
    private FMOD.GUID currentAmbienceGuid;
    private int lastSceneBuildIndex = -1;

    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        ambienceVolume = PlayerPrefs.GetFloat("AmbienceVolume", 1f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        eventInstances = new List<EventInstance>();
        eventEmitters = new List<StudioEventEmitter>();

        masterBus = RuntimeManager.GetBus("bus:/");
        musicBus = RuntimeManager.GetBus("bus:/Music");
        ambienceBus = RuntimeManager.GetBus("bus:/Ambience");
        sfxBus = RuntimeManager.GetBus("bus:/SFX");
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (masterBus.isValid()) masterBus.setPaused(false);
        if (sfxBus.isValid()) sfxBus.setPaused(false);

        if (FMODEvents.instance == null) return;

        bool changedScene = (lastSceneBuildIndex != -1 && lastSceneBuildIndex != scene.buildIndex);
        lastSceneBuildIndex = scene.buildIndex;

        // Swap music if transitioning to a different scene OR if the music EventReference changed
        if (changedScene || FMODEvents.instance.music.Guid != currentMusicGuid)
        {
            StopMusic();
            InitializeMusic(FMODEvents.instance.music);
        }

        // Swap ambience if transitioning to a different scene OR if the ambience EventReference changed
        if (changedScene || FMODEvents.instance.ambience.Guid != currentAmbienceGuid)
        {
            StopAmbience();
            InitializeAmbience(FMODEvents.instance.ambience);
        }
    }

    private void Update()
    {
        if (masterBus.isValid()) masterBus.setVolume(masterVolume);
        if (musicBus.isValid()) musicBus.setVolume(musicVolume);
        if (ambienceBus.isValid()) ambienceBus.setVolume(ambienceVolume);
        if (sfxBus.isValid()) sfxBus.setVolume(SFXVolume);
    }

    public void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("AmbienceVolume", ambienceVolume);
        PlayerPrefs.SetFloat("SFXVolume", SFXVolume);
        PlayerPrefs.Save();
    }

    private void InitializeAmbience(EventReference ambienceEventReference)
    {
        if (ambienceEventReference.IsNull)
        {
            currentAmbienceGuid = default;
            return;
        }

        currentAmbienceGuid = ambienceEventReference.Guid;
        ambienceEventInstance = CreateInstance(ambienceEventReference);
        ambienceEventInstance.start();
    }

    private void StopAmbience()
    {
        if (ambienceEventInstance.isValid())
        {
            ambienceEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            ambienceEventInstance.release();
        }
        currentAmbienceGuid = default;
    }

    private void InitializeMusic(EventReference musicEventReference)
    {
        if (musicEventReference.IsNull)
        {
            currentMusicGuid = default;
            return;
        }

        currentMusicGuid = musicEventReference.Guid;
        musicEventInstance = CreateInstance(musicEventReference);
        musicEventInstance.start();
    }

    private void StopMusic()
    {
        if (musicEventInstance.isValid())
        {
            musicEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicEventInstance.release();
        }
        currentMusicGuid = default;
    }

    public void SetAmbienceParameter(string ParameterName, float ParameterValue)
    {
        if (ambienceEventInstance.isValid())
        {
            ambienceEventInstance.setParameterByName(ParameterName, ParameterValue);
        }
    }

    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        if (sound.IsNull)
        {
            Debug.LogWarning("Attempted to play a null FMOD EventReference!");
            return;
        }

        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public EventInstance CreateInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstances.Add(eventInstance);
        return eventInstance;
    }

    public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
    {
        StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
        emitter.EventReference = eventReference;
        eventEmitters.Add(emitter);
        return emitter;
    }

    public void PlayValleyMusic(EventReference reference)
    {
        if (reference.IsNull) return;
        valleyMusicInstance = CreateInstance(reference);
        valleyMusicInstance.start();
    }

    public void StopValleyMusic()
    {
        if (valleyMusicInstance.isValid())
        {
            valleyMusicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            valleyMusicInstance.release();
        }
    }

    private void CleanUp()
    {
        foreach (EventInstance eventInstance in eventInstances)
        {
            if (eventInstance.isValid())
            {
                eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                eventInstance.release();
            }
        }

        foreach (StudioEventEmitter emitter in eventEmitters)
        {
            if (emitter != null)
            {
                emitter.Stop();
            }
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            CleanUp();
        }
    }
}