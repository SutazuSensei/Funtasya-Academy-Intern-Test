using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)] public float bgmVolume = 0.4f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    [Header("BGM Clips")]
    public AudioClip menuBgm;
    public AudioClip gameplayBgm;

    [Header("SFX Clips")]
    public AudioClip buttonClick;
    public AudioClip blockPickup;
    public AudioClip blockPlace;
    public AudioClip blockInvalid;
    public AudioClip lineClear;
    public AudioClip comboClear;
    public AudioClip colorBonus;
    public AudioClip colorUnlock;
    public AudioClip newShapes;
    public AudioClip gameOver;
    public AudioClip newBestScore;

    private const string MutePrefKey = "audio_muted";
    private const string BgmVolPrefKey = "bgm_volume";
    private const string SfxVolPrefKey = "sfx_volume";
    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;

        bgmVolume = PlayerPrefs.GetFloat(BgmVolPrefKey, bgmVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxVolPrefKey, sfxVolume);
        bgmSource.volume = bgmVolume;

        IsMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
        ApplyMuteState();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayBgmForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBgmForScene(scene.name);
    }

    private void PlayBgmForScene(string sceneName)
    {
        if (sceneName == "MainMenu")
        {
            PlayBgm(menuBgm);
        }
        else if (sceneName == "Game")
        {
            PlayBgm(gameplayBgm);
        }
    }

    public void PlayBgm(AudioClip clip)
    {
        if (clip == null || bgmSource == null)
        {
            return;
        }

        if (bgmSource.clip == clip && bgmSource.isPlaying)
        {
            return;
        }

        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    public void SetBgmVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
        PlayerPrefs.SetFloat(BgmVolPrefKey, bgmVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SfxVolPrefKey, sfxVolume);
        PlayerPrefs.Save();
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt(MutePrefKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (bgmSource != null) bgmSource.mute = IsMuted;
        if (sfxSource != null) sfxSource.mute = IsMuted;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip == null || sfxSource == null || IsMuted)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayButtonClick() => PlaySfx(buttonClick);
    public void PlayBlockPickup() => PlaySfx(blockPickup);
    public void PlayBlockPlace() => PlaySfx(blockPlace);
    public void PlayBlockInvalid() => PlaySfx(blockInvalid);
    public void PlayLineClear() => PlaySfx(lineClear);
    public void PlayComboClear() => PlaySfx(comboClear);
    public void PlayColorBonus() => PlaySfx(colorBonus);
    public void PlayColorUnlock() => PlaySfx(colorUnlock);
    public void PlayNewShapes() => PlaySfx(newShapes);
    public void PlayGameOver(bool isNewBest) => PlaySfx(isNewBest && newBestScore != null ? newBestScore : gameOver);
}
