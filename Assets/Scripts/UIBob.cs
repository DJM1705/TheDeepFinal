using UnityEngine;

public class UIBob : MonoBehaviour
{
    public float amplitude = 10f;   // how high it moves
    public float speed = 2f;        // how fast it moves

    private RectTransform rect;
    private float startY;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        startY = rect.anchoredPosition.y;
    }

    void Update()
    {
        float newY = startY + Mathf.Sin(Time.time * speed) * amplitude;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, newY);
    }
}