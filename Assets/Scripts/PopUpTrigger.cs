using UnityEngine;

public class PopUpTrigger : MonoBehaviour
{
    [SerializeField] PopUp popupPrefab;
    [SerializeField] string message;

    private bool triggered = false;

    private void OnTriggerEnter(Collider collision)
    {
        if (triggered) return;
        if (!collision.CompareTag("Player")) return;

        Debug.Log("Working");

        triggered = true;

        PopUp popup = Instantiate(popupPrefab, FindFirstObjectByType<Canvas>().transform);
        popup.Show(message);
    }
}