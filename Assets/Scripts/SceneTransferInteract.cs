using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneTransferInteract : MonoBehaviour
{
    [SerializeField] string sceneToLoad;
    [SerializeField] GameObject interactCanvas; // the world-space canvas child
    [SerializeField] KeyCode fallbackKey = KeyCode.E;

    private bool playerInRange = false;

    private void Start()
    {
        if (interactCanvas != null)
            interactCanvas.SetActive(false);
    }

    private void Update()
    {
        if (!playerInRange) return;

        bool pressedE = Keyboard.current != null
                        ? Keyboard.current.eKey.wasPressedThisFrame
                        : Input.GetKeyDown(fallbackKey);

        if (pressedE)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerInRange = true;
        if (interactCanvas != null)
            interactCanvas.SetActive(true);
    }

    private void OnTriggerExit(Collider collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerInRange = false;
        if (interactCanvas != null)
            interactCanvas.SetActive(false);
    }
}