using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MenuPanelSlide : MonoBehaviour
{
    public RectTransform panelsRoot;
    public RectTransform forestPanel;
    public float slideSpeed = 2f;

    bool sliding;
    Vector2 targetPos;

    public ScreenFade screenFade;
    public float delayBeforeTransition = 0.3f;

    public void StartTransition()
    {
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        // 1. Fade to black
        yield return StartCoroutine(screenFade.FadeToBlack());

        // 2. Small delay
        yield return new WaitForSeconds(delayBeforeTransition);

        // 3. Start the slide
        TriggerSlide();

        // 4. Wait until the slide is basically done
        while (Vector2.Distance(panelsRoot.anchoredPosition, targetPos) > 0.5f)
        {
            yield return null;
        }

        // 5. Fade back in
        yield return StartCoroutine(screenFade.FadeFromBlack());
    }


    void Start()
    {
        panelsRoot.anchoredPosition = Vector2.zero;
        targetPos = panelsRoot.anchoredPosition;
    }

    public void TriggerSlide()
    {
        sliding = true;
        // Move root up so forest panel comes into view
        targetPos = -forestPanel.anchoredPosition;
    }

    void Update()
    {
        if (!sliding) return;

        panelsRoot.anchoredPosition = Vector2.Lerp(
            panelsRoot.anchoredPosition,
            targetPos,
            Time.deltaTime * slideSpeed
        );
    }
}