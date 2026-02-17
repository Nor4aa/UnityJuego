using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;
    public GameObject mainPanel;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";

    void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.value = PlayerPrefs.GetFloat(MusicKey, 1f);
            musicSlider.onValueChanged.AddListener(delegate { ApplyVolume(); });
        }
        
        if (sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat(SFXKey, 1f);
            sfxSlider.onValueChanged.AddListener(delegate { ApplyVolume(); });
        }

        ApplyVolume();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    void ApplyVolume()
    {
        if (musicSource != null && musicSlider != null)
            musicSource.volume = musicSlider.value;
        
        if (sfxSource != null && sfxSlider != null)
            sfxSource.volume = sfxSlider.value;

        if (musicSlider != null)
            PlayerPrefs.SetFloat(MusicKey, musicSlider.value);
        
        if (sfxSlider != null)
            PlayerPrefs.SetFloat(SFXKey, sfxSlider.value);
        
        PlayerPrefs.Save();
    }

    public void OpenSettings()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (mainPanel != null)
            mainPanel.SetActive(true);
    }
}