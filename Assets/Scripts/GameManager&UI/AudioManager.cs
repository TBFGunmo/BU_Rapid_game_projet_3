using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SoundData
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer & Sources")]
    public AudioMixer mainMixer;
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM - Clips")]
    public SoundData menuBGM;
    public SoundData gameBGM;

    [Header("SFX - Crab Actions")]
    public SoundData checkpointSFX;
    public SoundData pipeFallSFX;
    public SoundData crabDamageSFX;
    public SoundData crabDeathSFX;
    public SoundData crabHealSFX;
    public SoundData hotOilSFX;
    public SoundData waterSplashSFX;
    public SoundData crabDangerFearSFX;

    [Header("SFX - Ending")]
    public SoundData endingLaunchSFX;
    public SoundData endingSplashSFX;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (GetComponent<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 1f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);
        SetBGMVolume(savedBGM);
        SetSFXVolume(savedSFX);
    }

    private void LateUpdate()
    {
        if (SceneManager.GetActiveScene().name == "GamePlay")
        {
            if (Camera.main != null)
            {
                transform.position = Camera.main.transform.position;
            }
        }
    }

    public void PlayBGM(SoundData data)
    {
        if (data == null || data.clip == null) return;
        if (bgmSource.clip == data.clip) return;

        bgmSource.clip = data.clip;
        bgmSource.volume = data.volume;
        bgmSource.Play();
    }

    public void PlaySFX(SoundData data)
    {
        if (data != null && data.clip != null)
        {
            sfxSource.PlayOneShot(data.clip, data.volume);
        }
    }

    public void SetBGMVolume(float sliderValue)
    {
        float safeValue = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float decibel = Mathf.Log10(safeValue) * 20f;
        mainMixer.SetFloat("BGMVolume", decibel);
        PlayerPrefs.SetFloat("BGMVolume", sliderValue);
    }

    public void SetSFXVolume(float sliderValue)
    {
        float safeValue = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float decibel = Mathf.Log10(safeValue) * 20f;
        mainMixer.SetFloat("SFXVolume", decibel);
        PlayerPrefs.SetFloat("SFXVolume", sliderValue);
    }
}