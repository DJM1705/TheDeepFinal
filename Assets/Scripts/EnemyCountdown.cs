using UnityEngine;
using TMPro;

public class EnemyCountdown : MonoBehaviour
{
    public TMP_Text countdownText;
    public float timeRemaining;
    public bool countingDown;
    public DeathManager deathManager;


    public void StartCountdown(float startTime)
    {
        timeRemaining = startTime;
        countingDown = true;
        countdownText.gameObject.SetActive(true);
    }

    public void StopCountdown()
    {
        countingDown = false;
        countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!countingDown) return;

        timeRemaining -= Time.deltaTime;
        countdownText.text = Mathf.Ceil(timeRemaining).ToString();
    }

    public void Die()
    {
        countingDown = false;
        countdownText.gameObject.SetActive(false);

        if (deathManager != null)
            deathManager.EnemyDied(this);

        Destroy(gameObject);
    }

}