using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderSync : MonoBehaviour
{
    [Header("Settings")]
    public bool isBGM = true; 

    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();

        float savedVol = PlayerPrefs.GetFloat(isBGM ? "BGMVolume" : "SFXVolume", 1f);
        slider.value = savedVol;

        slider.onValueChanged.AddListener(UpdateVolume);
    }

    private void UpdateVolume(float value)
    {
        if (AudioManager.Instance != null)
        {
            if (isBGM)
            {
                AudioManager.Instance.SetBGMVolume(value);
            }
            else
            {
                AudioManager.Instance.SetSFXVolume(value);
            }
        }
    }
}