using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GunHitscan : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float range = 200f;
    [SerializeField] private int damage = 1;
    [SerializeField] private GameObject Flash;
    [SerializeField] private float fireDelay = 0.2f;
    private float nextFireTime = 0f;

    [SerializeField] private AudioSource gunAudio;
    [SerializeField] private AudioClip gunshotClip;
    [SerializeField] private AudioClip emptyClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip emptyMag;

    [SerializeField] private AmmoUI ammoUI;
    [SerializeField] private int maxAmmo = 5;
    private int currentAmmo;
    private bool isReloading = false;

    [SerializeField] private int maxMagazines = 5;
    private int currentMagazines;

    private SubtitleManager subs;

    [System.Obsolete]
    void Start()
    {
        subs = FindObjectOfType<SubtitleManager>();

        currentAmmo = maxAmmo;
        currentMagazines = maxMagazines;

        ammoUI.UpdateAmmoDisplay(currentAmmo, maxAmmo);
        ammoUI.UpdateMagazineCount(currentMagazines, maxMagazines);
    }

    void Update()
    {
        HandleShootInput();
        HandleReloadInput();
    }

    private void HandleShootInput()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (isReloading) return;

            if (currentAmmo <= 0)
            {
                gunAudio.PlayOneShot(emptyClip);
                subs.ShowSubtitle("Empty gun", 0.5f);
                return;
            }

            if (Time.time < nextFireTime)
                return;

            nextFireTime = Time.time + fireDelay;
            currentAmmo--;

            Shoot();
            StartCoroutine(FlashRoutine());
            PlayGunshot();

            subs.ShowSubtitle("Gunshot", 0.5f);

            ammoUI.UpdateAmmoDisplay(currentAmmo, maxAmmo);
        }
    }

    private void HandleReloadInput()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (!isReloading && currentAmmo < maxAmmo)
                StartCoroutine(Reload());
        }
    }

    private void PlayGunshot()
    {
        gunAudio.PlayOneShot(gunshotClip);
    }

    private IEnumerator FlashRoutine()
    {
        Flash.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        Flash.SetActive(false);
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealth hp = hit.collider.GetComponent<EnemyHealth>();
                if (hp != null)
                    hp.TakeDamage(damage);
            }
        }
    }

    public void RefillMagazines()
    {
        currentMagazines = maxMagazines;
        ammoUI.UpdateMagazineCount(currentMagazines, maxMagazines);
        subs.ShowSubtitle("Magazines refilled", 1.2f);
    }

    private IEnumerator Reload()
    {
        if (currentMagazines <= 0)
        {
            gunAudio.PlayOneShot(emptyMag);
            subs.ShowSubtitle("No magazines left", 1.2f);
            yield break;
        }

        isReloading = true;

        if (reloadClip != null)
            gunAudio.PlayOneShot(reloadClip);

        subs.ShowSubtitle("Reloading", 1.5f);

        yield return new WaitForSeconds(1.5f);

        currentMagazines--;
        currentAmmo = maxAmmo;
        isReloading = false;

        ammoUI.UpdateAmmoDisplay(currentAmmo, maxAmmo);
        ammoUI.UpdateMagazineCount(currentMagazines, maxMagazines);
    }
}