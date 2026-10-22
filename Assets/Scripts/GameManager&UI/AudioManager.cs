using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer & Sources")]
    public AudioMixer mainMixer;
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM - Clips")]
    public AudioClip menuBGM;
    public AudioClip gameBGM;

    [Header("SFX - Environment & Machines")]
    public AudioClip conveyorBeltSFX;
    public AudioClip fanSFX;
    public AudioClip hydraulicSmashSFX;
    public AudioClip valveSpinSFX;
    public AudioClip steamZoneSFX;
    public AudioClip lidSFX;
    public AudioClip checkpointSFX;

    [Header("SFX - Crab Actions")]
    public AudioClip crabDamageSFX;
    public AudioClip crabDeathSFX;
    public AudioClip crabHealSFX;
    public AudioClip hotOilSFX;
    public AudioClip waterSplashSFX;
    public AudioClip crabDangerFearSFX;

    [Header("SFX - Ending")]
    public AudioClip endingLaunchSFX;
    public AudioClip endingSplashSFX;

    private void Awake()
    {
 
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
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

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return; 
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void SetBGMVolume(float sliderValue)
    {
        float decibel = Mathf.Log10(sliderValue) * 20f;
        mainMixer.SetFloat("BGMVolume", decibel);
        PlayerPrefs.SetFloat("BGMVolume", sliderValue); 
    }

    public void SetSFXVolume(float sliderValue)
    {
        float decibel = Mathf.Log10(sliderValue) * 20f;
        mainMixer.SetFloat("SFXVolume", decibel);
        PlayerPrefs.SetFloat("SFXVolume", sliderValue);
    }
}