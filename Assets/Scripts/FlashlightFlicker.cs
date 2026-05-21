using UnityEngine;

public class FlashlightFlicker : MonoBehaviour
{
    private Light lightSource;

    [Header("Flicker Settings")]
    public bool enableFlicker = true;
    public float flickerIntensity = 0.2f;   // How strong the flicker is
    public float flickerSpeed = 20f;        // How fast it flickers

    private float baseIntensity;

    void Start()
    {
        lightSource = GetComponent<Light>();
        baseIntensity = lightSource.intensity;
    }

    void Update()
    {
        if (!enableFlicker || !lightSource.enabled)
            return;

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        lightSource.intensity = baseIntensity + (noise - 0.5f) * flickerIntensity;
    }
}