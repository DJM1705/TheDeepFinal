using UnityEngine;

public class MagazinePickup : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;

    [System.Obsolete]
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GunHitscan gun = other.GetComponentInChildren<GunHitscan>();

            if (gun != null)
            {
                gun.RefillMagazines();

                if (pickupSound != null)
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);

                FindObjectOfType<MagazinePickupSpawner>().PickupCollected();

                Destroy(gameObject);
            }
        }
    }
}