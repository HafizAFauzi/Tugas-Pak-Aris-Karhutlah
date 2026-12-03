using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Clips - BGM")]
    [SerializeField]
    [Tooltip("Looping background music played across MainMenu and Gameplay")]
    private AudioClip bgmClip;

    [Header("Audio Clips - SFX")]
    [SerializeField]
    [Tooltip("Looping fire crackle ambience while active fire targets exist in gameplay")]
    private AudioClip fireLoopClip;

    [SerializeField]
    [Tooltip("Arcade water burst played when starting/holding the water hose spray")]
    private AudioClip waterBurstClip;

    [SerializeField]
    [Tooltip("8-bit water splash played when water droplets hit a target")]
    private AudioClip waterSplashClip;

    [SerializeField]
    [Tooltip("Cartoon fire sizzle played when a target fire is extinguished")]
    private AudioClip fireExtinguishedClip;

    [SerializeField]
    [Tooltip("Arcade victory ding played when extinguishing a target (score/bonus gain)")]
    private AudioClip victoryDingClip;

    [Header("Volume Settings")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float bgmVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;
    [SerializeField, Range(0f, 1f)] private float fireLoopVolume = 0.45f;

    [Header("SFX Throttling & Behavior")]
    [SerializeField]
    [Tooltip("Minimum seconds between water spray start bursts to prevent rapid-click clipping")]
    private float waterBurstCooldown = 0.15f;

    [SerializeField]
    [Tooltip("If true, re-pulses the water burst SFX periodically while holding spray")]
    private bool repeatBurstWhileSpraying = true;

    [SerializeField]
    [Tooltip("Interval in seconds between repeated water bursts while holding left click")]
    private float waterBurstRepeatInterval = 0.85f;

    [SerializeField]
    [Tooltip("Minimum seconds between water splash SFX on particle collisions")]
    private float waterSplashCooldown = 0.18f;

    [SerializeField]
    [Tooltip("If true, Victory Ding only plays when the eliminated target's time modifier is >= 0")]
    private bool onlyVictoryDingOnNonNegativeTime = false;

    private AudioSource bgmSource;
    private AudioSource fireLoopSource;
    private AudioSource waterSfxSource;
    private AudioSource eventSfxSource;

    private float lastWaterBurstTime = -999f;
    private float lastWaterSplashTime = -999f;
    private bool isGameplayActive;

    private static int activeBurningTargets;

    public float MasterVolume => masterVolume;
    public float BGMVolume => bgmVolume;
    public float SFXVolume => sfxVolume;
    public float FireLoopVolume => fireLoopVolume;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneLoadHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureInstanceExists();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureInstanceExists();

        if (Instance != null)
        {
            // Non-gameplay scenes (e.g. MainMenu) have neither Player nor Target
            bool hasGameplayActors = FindObjectOfType<Player>() != null || FindObjectOfType<Target>() != null;
            if (!hasGameplayActors)
            {
                Instance.SetGameplayActive(false);
            }

            Instance.EnsureBGMPlaying();
            Instance.RefreshFireLoopState();
        }
    }

    private static void EnsureInstanceExists()
    {
        if (Instance != null)
            return;

        AudioManager existing = FindObjectOfType<AudioManager>();
        if (existing != null)
            return;

        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Instance.AdoptMissingClipsFrom(this);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadFallbackClipsInEditor();
        InitializeAudioSources();
        ApplyVolumes();
        EnsureBGMPlaying();
        RefreshFireLoopState();
    }

    private void AdoptMissingClipsFrom(AudioManager other)
    {
        if (other == null)
            return;

        bool updated = false;

        if (bgmClip == null && other.bgmClip != null) { bgmClip = other.bgmClip; updated = true; }
        if (fireLoopClip == null && other.fireLoopClip != null) { fireLoopClip = other.fireLoopClip; updated = true; }
        if (waterBurstClip == null && other.waterBurstClip != null) { waterBurstClip = other.waterBurstClip; updated = true; }
        if (waterSplashClip == null && other.waterSplashClip != null) { waterSplashClip = other.waterSplashClip; updated = true; }
        if (fireExtinguishedClip == null && other.fireExtinguishedClip != null) { fireExtinguishedClip = other.fireExtinguishedClip; updated = true; }
        if (victoryDingClip == null && other.victoryDingClip != null) { victoryDingClip = other.victoryDingClip; updated = true; }

        if (updated)
        {
            EnsureBGMPlaying();
            RefreshFireLoopState();
        }
    }

    private void InitializeAudioSources()
    {
        bgmSource = CreateChildAudioSource("BGM_Source", true);
        bgmSource.ignoreListenerPause = true;

        fireLoopSource = CreateChildAudioSource("FireLoop_Source", true);
        waterSfxSource = CreateChildAudioSource("WaterSFX_Source", false);
        eventSfxSource = CreateChildAudioSource("EventSFX_Source", false);
    }

    private AudioSource CreateChildAudioSource(string sourceName, bool loop)
    {
        Transform existingChild = transform.Find(sourceName);
        GameObject childObj = existingChild != null ? existingChild.gameObject : new GameObject(sourceName);
        if (existingChild == null)
        {
            childObj.transform.SetParent(transform, false);
        }

        AudioSource source = childObj.GetComponent<AudioSource>();
        if (source == null)
        {
            source = childObj.AddComponent<AudioSource>();
        }

        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        return source;
    }

    private void LoadFallbackClipsInEditor()
    {
#if UNITY_EDITOR
        if (bgmClip == null)
            bgmClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/BGM/bgm_circus_chase.mp3");
        if (fireLoopClip == null)
            fireLoopClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/SFX/sfx_fire_loop.mp3");
        if (waterBurstClip == null)
            waterBurstClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/SFX/sfx_water_burst.mp3");
        if (waterSplashClip == null)
            waterSplashClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/SFX/sfx_water_splash.mp3");
        if (fireExtinguishedClip == null)
            fireExtinguishedClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/SFX/sfx_fire_extinguished.mp3");
        if (victoryDingClip == null)
            victoryDingClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/SFX/sfx_victory_ding.mp3");
#endif
    }

#if UNITY_EDITOR
    private void Reset()
    {
        LoadFallbackClipsInEditor();
    }

    private void OnValidate()
    {
        waterBurstCooldown = Mathf.Max(0f, waterBurstCooldown);
        waterBurstRepeatInterval = Mathf.Max(0.1f, waterBurstRepeatInterval);
        waterSplashCooldown = Mathf.Max(0f, waterSplashCooldown);

        if (Application.isPlaying)
        {
            ApplyVolumes();
        }
    }
#endif

    public void ApplyVolumes()
    {
        if (bgmSource != null)
            bgmSource.volume = masterVolume * bgmVolume;

        if (fireLoopSource != null)
            fireLoopSource.volume = masterVolume * fireLoopVolume;

        if (waterSfxSource != null)
            waterSfxSource.volume = masterVolume * sfxVolume;

        if (eventSfxSource != null)
            eventSfxSource.volume = masterVolume * sfxVolume;
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void SetFireLoopVolume(float value)
    {
        fireLoopVolume = Mathf.Clamp01(value);
        ApplyVolumes();
    }

    public void EnsureBGMPlaying()
    {
        if (bgmSource == null || bgmClip == null)
            return;

        if (bgmSource.clip != bgmClip)
        {
            bgmSource.clip = bgmClip;
        }

        bgmSource.volume = masterVolume * bgmVolume;
        if (!bgmSource.isPlaying)
        {
            bgmSource.Play();
        }
    }

    public void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }

    public void SetGameplayActive(bool active)
    {
        isGameplayActive = active;
        RefreshFireLoopState();
    }

    public static void RegisterBurningTarget()
    {
        activeBurningTargets++;
        if (Instance != null)
        {
            Instance.RefreshFireLoopState();
        }
    }

    public static void UnregisterBurningTarget()
    {
        activeBurningTargets = Mathf.Max(0, activeBurningTargets - 1);
        if (Instance != null)
        {
            Instance.RefreshFireLoopState();
        }
    }

    private void RefreshFireLoopState()
    {
        if (fireLoopSource == null || fireLoopClip == null)
            return;

        bool shouldPlayFire = isGameplayActive && activeBurningTargets > 0;

        if (shouldPlayFire)
        {
            if (fireLoopSource.clip != fireLoopClip)
            {
                fireLoopSource.clip = fireLoopClip;
            }

            fireLoopSource.volume = masterVolume * fireLoopVolume;
            if (!fireLoopSource.isPlaying)
            {
                fireLoopSource.Play();
            }
        }
        else if (fireLoopSource.isPlaying)
        {
            fireLoopSource.Pause();
        }
    }

    public void OnWaterSprayStarted()
    {
        float now = Time.unscaledTime;
        if (now - lastWaterBurstTime < waterBurstCooldown)
            return;

        PlayWaterBurstInternal(now, 1f);
    }

    public void OnWaterSprayHeld()
    {
        if (!repeatBurstWhileSpraying)
            return;

        float now = Time.unscaledTime;
        if (now - lastWaterBurstTime < waterBurstRepeatInterval)
            return;

        PlayWaterBurstInternal(now, 0.75f);
    }

    private void PlayWaterBurstInternal(float timestamp, float volumeScale)
    {
        if (waterSfxSource == null || waterBurstClip == null)
            return;

        lastWaterBurstTime = timestamp;
        waterSfxSource.pitch = Random.Range(0.96f, 1.04f);
        waterSfxSource.PlayOneShot(waterBurstClip, masterVolume * sfxVolume * volumeScale);
    }

    public void PlayWaterSplash()
    {
        if (waterSfxSource == null || waterSplashClip == null)
            return;

        float now = Time.unscaledTime;
        if (now - lastWaterSplashTime < waterSplashCooldown)
            return;

        lastWaterSplashTime = now;
        waterSfxSource.pitch = Random.Range(0.95f, 1.06f);
        waterSfxSource.PlayOneShot(waterSplashClip, masterVolume * sfxVolume * 0.85f);
    }

    public void PlayTargetExtinguished(float timeModifier)
    {
        if (eventSfxSource == null)
            return;

        eventSfxSource.pitch = 1f;
        float baseVol = masterVolume * sfxVolume;

        if (fireExtinguishedClip != null)
        {
            eventSfxSource.PlayOneShot(fireExtinguishedClip, baseVol);
        }

        if (victoryDingClip != null && (!onlyVictoryDingOnNonNegativeTime || timeModifier >= 0f))
        {
            eventSfxSource.PlayOneShot(victoryDingClip, baseVol * 0.9f);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
