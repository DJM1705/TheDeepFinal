using UnityEngine;
using UnityEngine.UI;

public class UIFlipbook : MonoBehaviour
{
    public Sprite[] frames;
    public float frameRate = 4f; // frames per second

    private Image img;
    private int index = 0;
    private float timer = 0f;

    void Awake()
    {
        img = GetComponent<Image>();
        if (frames.Length > 0)
            img.sprite = frames[0];
    }

    void Update()
    {
        if (frames.Length < 2) return;

        timer += Time.deltaTime;

        if (timer >= 1f / frameRate)
        {
            timer = 0f;
            index = (index + 1) % frames.Length;
            img.sprite = frames[index];
        }
    }
}