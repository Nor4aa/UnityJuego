using UnityEngine;

public class PlayerSkinManager : MonoBehaviour
{
    public Animator playerAnimator;
    public RuntimeAnimatorController[] skins; // diferentes animators para cada personaje

    private int currentIndex = 0;
    private const string PrefKey = "PlayerSkinIndex";

    private void Awake()
    {
        if (playerAnimator == null)
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null)
            {
                playerAnimator = player.GetComponent<Animator>();
            }
        }

        currentIndex = PlayerPrefs.GetInt(PrefKey, 0);
        ApplySkin();
    }

    public void NextSkin()
    {
        if (skins == null || skins.Length == 0) return;
        currentIndex = (currentIndex + 1) % skins.Length;
        SaveAndApply();
    }

    public void PreviousSkin()
    {
        if (skins == null || skins.Length == 0) return;
        currentIndex--;
        if (currentIndex < 0) currentIndex = skins.Length - 1;
        SaveAndApply();
    }

    public void SetSkin(int index)
    {
        if (skins == null || skins.Length == 0) return;
        if (index < 0 || index >= skins.Length) return;
        currentIndex = index;
        SaveAndApply();
    }

    private void SaveAndApply()
    {
        PlayerPrefs.SetInt(PrefKey, currentIndex);
        PlayerPrefs.Save();
        ApplySkin();
    }

    private void ApplySkin()
    {
        if (playerAnimator != null && skins != null && skins.Length > 0)
        {
            int safeIndex = Mathf.Clamp(currentIndex, 0, skins.Length - 1);
            playerAnimator.runtimeAnimatorController = skins[safeIndex];
        }
    }
}
