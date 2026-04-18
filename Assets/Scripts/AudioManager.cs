using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioMixer masterMixer;

    private AudioSource bgmSource;

    public List<SceneBGM> sceneBGMList = new List<SceneBGM>();
    private Dictionary<string, AudioClip> sceneBGMDict = new Dictionary<string, AudioClip>();

    public AudioClip jumpClip;
    public AudioClip stompClip;
    public AudioClip deathClip;
    public AudioClip cherryPickupClip;
    public AudioClip gemPickupClip;

    // 用于播放音效的 AudioSource 池
    private Queue<AudioSource> sfxSourcePool = new Queue<AudioSource>();
    private const int SFX_SOURCE_COUNT = 5; // 预创建的音效播放器数量

    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildSceneBGMDictionary();
        InitializeAudio();
        LoadAllVolumes();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void BuildSceneBGMDictionary()
    {
        sceneBGMDict.Clear();
        foreach (var mapping in sceneBGMList)
        {
            if (!string.IsNullOrEmpty(mapping.sceneName) && mapping.bgmClip != null)
            {
                sceneBGMDict[mapping.sceneName] = mapping.bgmClip;
            }
        }
    }

    private void InitializeAudio()
    {
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("BGM")[0];

        for (int i = 0; i < SFX_SOURCE_COUNT; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = masterMixer.FindMatchingGroups("SFX")[0];
            sfxSourcePool.Enqueue(source);
        }

        PlayBGMForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBGMForCurrentScene();
    }

    private void PlayBGMForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        AudioClip clipToPlay = null;

        // 从字典中查找该场景对应的 BGM
        if (sceneBGMDict.ContainsKey(sceneName))
        {
            clipToPlay = sceneBGMDict[sceneName];
        }

        if (clipToPlay != null && bgmSource.clip != clipToPlay)
        {
            bgmSource.clip = clipToPlay;
            bgmSource.Play();
        }
        else if (clipToPlay == null)
        {
            Debug.LogWarning($"场景 {sceneName} 未配置 BGM，AudioManager 将不播放音乐。");
        }
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;

        AudioSource source = GetFreeSFXSource();
        if (source != null)
        {
            source.PlayOneShot(clip, volumeScale);
        }
    }

    private AudioSource GetFreeSFXSource()
    {
        foreach (var source in sfxSourcePool)
        {
            if (!source.isPlaying)
                return source;
        }

        AudioSource newSource = gameObject.AddComponent<AudioSource>();
        newSource.playOnAwake = false;
        newSource.outputAudioMixerGroup = masterMixer.FindMatchingGroups("SFX")[0];
        sfxSourcePool.Enqueue(newSource);
        return newSource;
    }

    public void SetMasterVolume(float volume)
    {
        SetVolume("MasterVolume", volume);
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, volume);
    }


    public void SetBGMVolume(float volume)
    {
        SetVolume("BGMVolume", volume);
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, volume);
    }


    public void SetSFXVolume(float volume)
    {
        SetVolume("SFXVolume", volume);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, volume);
    }

    private void SetVolume(string parameterName, float volume)
    {
        float volumeInDb = Mathf.Lerp(-80f, 0f, volume);
        masterMixer.SetFloat(parameterName, volumeInDb);
    }

    private void LoadAllVolumes()
    {
        float masterVol = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 0.75f);
        float bgmVol = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.75f);
        float sfxVol = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 0.75f);

        SetMasterVolume(masterVol);
        SetBGMVolume(bgmVol);
        SetSFXVolume(sfxVol);
    }


    public float GetSavedMasterVolume() => PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 0.75f);
    public float GetSavedBGMVolume() => PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.75f);
    public float GetSavedSFXVolume() => PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 0.75f);
}

[System.Serializable]
public class SceneBGM
{
    public string sceneName;      // 场景名称
    public AudioClip bgmClip;     // 该场景的背景音乐
}
