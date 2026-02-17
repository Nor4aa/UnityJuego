using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Panels")]
    public Canvas settingsCanvas;

    [Header("Audio")]
    public AudioSource musicSource;
    public Slider volumeSlider;
    private bool isMuted = false;

    [Header("Player Skin")]
    public PlayerSkinManager skinManager;

    private void Start()
    {
        if (settingsCanvas != null)
        {
            settingsCanvas.enabled = false; // oculto por defecto
        }

        if (volumeSlider != null && musicSource != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = musicSource.volume;
            volumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    // ---- Abrir / cerrar panel ----
    public void OpenSettings()
    {
        if (settingsCanvas != null)
        {
            settingsCanvas.enabled = true;
        }
    }

    public void CloseSettings()
    {
        if (settingsCanvas != null)
        {
            settingsCanvas.enabled = false;
        }
    }

    // ---- Volumen ----
    public void SetMusicVolume(float value)
    {
        if (musicSource != null)
        {
            musicSource.volume = value;
        }
    }

    // ---- Mute / Unmute ----
    public void ToggleMusicMute()
    {
        if (musicSource == null) return;

        isMuted = !isMuted;
        musicSource.mute = isMuted;
    }

    // ---- Cambio de personaje ----
    public void NextPlayerSkin()
    {
        if (skinManager != null)
        {
            skinManager.NextSkin();
        }
    }

    public void PreviousPlayerSkin()
    {
        if (skinManager != null)
        {
            skinManager.PreviousSkin();
        }
    }
}
