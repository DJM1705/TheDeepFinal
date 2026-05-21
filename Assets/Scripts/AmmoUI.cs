using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private Image ammoImage;
    [SerializeField] private Sprite[] ammoSprites; // 0 = full, last = empty
    [SerializeField] private TMP_Text magazineText;

    public void UpdateAmmoDisplay(int currentAmmo, int maxAmmo)
    {
        int index = Mathf.Clamp(maxAmmo - currentAmmo, 0, ammoSprites.Length - 1);
        ammoImage.sprite = ammoSprites[index];
    }

    public void UpdateMagazineCount(int currentMagazines, int maxMagazines)
    {
        magazineText.text = $"{currentMagazines}/{maxMagazines}";
    }
}