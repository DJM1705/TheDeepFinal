using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PopUp : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TextMeshProUGUI textField;
    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] float displayTime = 5f;

    private bool isShowing = false;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
    }

    public void Show(string message)
    {
        if (isShowing) return;

        isShowing = true;
        textField.text = message;
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        // Fade in
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        // Hold
        yield return new WaitForSeconds(displayTime);

        // Fade out
        t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }

        Destroy(gameObject);
    }
}