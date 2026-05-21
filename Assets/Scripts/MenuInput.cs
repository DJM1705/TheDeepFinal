using UnityEngine;
using UnityEngine.InputSystem;

public class MenuInput : MonoBehaviour
{
    private MenuControls controls;
    private MenuPanelSlide slide;

    [System.Obsolete]
    void Awake()
    {
        controls = new MenuControls();
        slide = FindObjectOfType<MenuPanelSlide>();
    }

    void OnEnable()
    {
        controls.UI.AnyKey.performed += ctx => slide.StartTransition();
        controls.UI.Enable();
    }

    void OnDisable()
    {
        controls.UI.Disable();
    }
}
