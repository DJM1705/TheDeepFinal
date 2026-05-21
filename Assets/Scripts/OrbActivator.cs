using UnityEngine;
using UnityEngine.InputSystem;

public class OrbActivator : MonoBehaviour
{
    [SerializeField] private Sprite activatedSprite;
    [SerializeField] private SpriteRenderer orbRenderer;
    [SerializeField] private DoorController door;

    private bool playerInside = false;
    private bool activated = false;

    void Update()
    {
        if (!playerInside || activated)
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ActivateOrb();
        }
    }

    private void ActivateOrb()
    {
        activated = true;
        orbRenderer.sprite = activatedSprite;
        door.AdvanceStage();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}