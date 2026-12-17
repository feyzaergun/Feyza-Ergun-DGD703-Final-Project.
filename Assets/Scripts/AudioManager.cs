using UnityEngine;
using DG.Tweening;

/// <summary>
/// Keeps the music playing across scenes and plays UI sound effects.
/// One instance lives for the whole session (DontDestroyOnLoad); extra copies
/// placed in other scenes destroy themselves.
/// Volumes and the music toggle are stored in PlayerPrefs.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public enum Sfx { Click, Hover, Whoosh, Chime, Pop, Tick }

    public const string MusicVolumeKey = "MusicVolume";
    public const string SfxVolumeKey = "SfxVolume";
    public const string MusicOnKey = "MusicOn";

    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip musicLoop;
    [SerializeField] private float musicFadeInTime = 2f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip whooshClip;
    [SerializeField] private AudioClip chimeClip;
    [SerializeField] private AudioClip popClip;
    [SerializeField] private AudioClip tickClip;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;
    private Tween _musicFade;

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }
    public bool MusicOn { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f);
        MusicOn = PlayerPrefs.GetInt(MusicOnKey, 1) == 1;

        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.clip = musicLoop;
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = 0f;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        if (musicLoop == null) return;
        _musicSource.Play();
        FadeMusicTo(TargetMusicVolume, musicFadeInTime);
    }

    private float TargetMusicVolume => MusicOn ? MusicVolume : 0f;

    private void FadeMusicTo(float target, float time)
    {
        _musicFade?.Kill();
        _musicFade = DOVirtual.Float(_musicSource.volume, target, time, v => _musicSource.volume = v)
            .SetId(TweenSafety.PersistentId)
            .SetUpdate(true);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        _musicFade?.Kill();
        _musicSource.volume = TargetMusicVolume;
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
    }

    public void SetMusicOn(bool on)
    {
        MusicOn = on;
        PlayerPrefs.SetInt(MusicOnKey, on ? 1 : 0);
        FadeMusicTo(TargetMusicVolume, 0.6f);
    }

    /// <summary>Safe to call from anywhere, even if there is no AudioManager in the scene.</summary>
    public static void Play(Sfx sfx, float volumeScale = 1f, float pitchJitter = 0.05f)
    {
        if (Instance == null) return;
        Instance.PlayInternal(sfx, volumeScale, pitchJitter);
    }

    private void PlayInternal(Sfx sfx, float volumeScale, float pitchJitter)
    {
        AudioClip clip = sfx switch
        {
            Sfx.Click => clickClip,
            Sfx.Hover => hoverClip,
            Sfx.Whoosh => whooshClip,
            Sfx.Chime => chimeClip,
            Sfx.Pop => popClip,
            Sfx.Tick => tickClip,
            _ => null
        };
        if (clip == null || SfxVolume <= 0f) return;

        _sfxSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        _sfxSource.PlayOneShot(clip, SfxVolume * volumeScale);
    }

    private void OnDestroy()
    {
        _musicFade?.Kill();
        if (Instance == this) Instance = null;
    }
}
