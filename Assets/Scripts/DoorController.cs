using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Sprite[] doorStages; // ExitDoor1–5
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private GameObject doorClosed;
    [SerializeField] private GameObject doorOpen;

    private int currentStage = 0;
    private bool unlocked = false;

    public void AdvanceStage()
    {
        if (currentStage >= doorStages.Length - 1)
            return;

        currentStage++;
        doorRenderer.sprite = doorStages[currentStage];

        if (currentStage == doorStages.Length - 1)
        {
            UnlockDoor();
        }
    }

    private void UnlockDoor()
    {
        unlocked = true;
        Debug.Log("Door unlocked!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!unlocked) return;
        if (!other.CompareTag("Player")) return;

        doorClosed.SetActive(false);
        doorOpen.SetActive(true);
        Debug.Log("Player entered — door opened!");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        doorClosed.SetActive(true);
        doorOpen.SetActive(false);
        Debug.Log("Player left — door closed!");
    }
}
