using UnityEngine;

public class DoorToggle : MonoBehaviour
{
    [SerializeField] private GameObject doorClosed;
    [SerializeField] private GameObject doorOpen;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        doorClosed.SetActive(false);
        doorOpen.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        doorClosed.SetActive(true);
        doorOpen.SetActive(false);
    }
}