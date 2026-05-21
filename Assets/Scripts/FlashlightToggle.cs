using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightToggle : MonoBehaviour
{
    public GameObject lightPoint;

    public AudioClip clickOn;
    public AudioClip clickOff;
    public AudioClip humLoop;

    private AudioSource audioSource;
    private bool isOn = false;

    private SubtitleManager subs;

    [System.Obsolete]
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        subs = FindObjectOfType<SubtitleManager>();
    }

    public void OnFlashlight(InputValue value)
    {
        if (value.isPressed)
        {
            isOn = !isOn;

            lightPoint.SetActive(isOn);

            if (isOn)
            {
                audioSource.PlayOneShot(clickOn);
                subs.ShowSubtitle("Flashlight on", 0.5f);

                audioSource.loop = true;
                audioSource.clip = humLoop;
                audioSource.Play();

                subs.ShowLoopingSubtitle("flashlightHum", "Flashlight humming");
            }
            else
            {
                audioSource.PlayOneShot(clickOff);
                subs.ShowSubtitle("Flashlight off", 0.5f);

                audioSource.loop = false;
                audioSource.clip = null;

                subs.HideLoopingSubtitle("flashlightHum");
            }
        }
    }
}