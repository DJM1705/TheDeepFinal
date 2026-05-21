using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class SubtitleManager : MonoBehaviour
{
    [SerializeField] private GameObject subtitlePrefab;
    [SerializeField] private Transform subtitleContainer;

    private Dictionary<string, GameObject> activeLoopingSubs = new Dictionary<string, GameObject>();

    public void ShowSubtitle(string text, float duration)
    {
        GameObject sub = Instantiate(subtitlePrefab, subtitleContainer);
        TMP_Text tmp = sub.GetComponent<TMP_Text>();
        tmp.text = text;

        StartCoroutine(RemoveAfterDelay(sub, duration));
    }

    public void ShowLoopingSubtitle(string key, string text)
    {
        if (activeLoopingSubs.ContainsKey(key))
            return;

        GameObject sub = Instantiate(subtitlePrefab, subtitleContainer);
        TMP_Text tmp = sub.GetComponent<TMP_Text>();
        tmp.text = text;

        activeLoopingSubs.Add(key, sub);
    }

    public void HideLoopingSubtitle(string key)
    {
        if (!activeLoopingSubs.ContainsKey(key))
            return;

        Destroy(activeLoopingSubs[key]);
        activeLoopingSubs.Remove(key);
    }

    private IEnumerator RemoveAfterDelay(GameObject sub, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(sub);
    }
}