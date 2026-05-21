using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DeathManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup staticCanvas;
    [SerializeField] private float countdownTime = 10f;
    [SerializeField] private AudioSource heartbeatAudio;

    private List<EnemyCountdown> activeEnemies = new List<EnemyCountdown>();

    private SubtitleManager subs;
    private bool heartbeatSubActive = false;

    [System.Obsolete]
    void Start()
    {
        subs = FindObjectOfType<SubtitleManager>();
    }

    public void EnemyEntered(EnemyCountdown enemy)
    {
        if (!activeEnemies.Contains(enemy))
        {
            activeEnemies.Add(enemy);
            enemy.StartCountdown(countdownTime);

            if (!heartbeatAudio.isPlaying)
            {
                heartbeatAudio.Play();

                if (!heartbeatSubActive)
                {
                    subs.ShowLoopingSubtitle("heartbeat", "Heartbeat");
                    heartbeatSubActive = true;
                }
            }
        }
    }

    public void EnemyLeft(EnemyCountdown enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            enemy.StopCountdown();
        }
    }

    public void EnemyDied(EnemyCountdown enemy)
    {
        if (activeEnemies.Contains(enemy))
            activeEnemies.Remove(enemy);

        activeEnemies.RemoveAll(e => e == null);
    }

    void Update()
    {
        activeEnemies.RemoveAll(e => e == null);

        if (activeEnemies.Count == 0)
        {
            staticCanvas.alpha = Mathf.MoveTowards(staticCanvas.alpha, 0f, Time.deltaTime * 2f);

            if (staticCanvas.alpha < 0.02f)
                staticCanvas.alpha = 0f;

            heartbeatAudio.volume = Mathf.MoveTowards(heartbeatAudio.volume, 0f, Time.deltaTime * 2f);
            heartbeatAudio.pitch = Mathf.MoveTowards(heartbeatAudio.pitch, 1f, Time.deltaTime * 2f);

            if (heartbeatAudio.volume <= 0.01f && heartbeatSubActive)
            {
                subs.HideLoopingSubtitle("heartbeat");
                heartbeatSubActive = false;
            }

            return;
        }

        float highestDanger = 0f;

        foreach (var enemy in activeEnemies)
        {
            if (enemy == null) continue;

            float t = enemy.timeRemaining;

            if (t <= 0f)
            {
                SceneManager.LoadScene("DeathMenu");
                return;
            }

            float danger = 1f - (t / countdownTime);
            if (danger > highestDanger)
                highestDanger = danger;
        }

        staticCanvas.alpha = Mathf.Lerp(staticCanvas.alpha, highestDanger, Time.deltaTime * 3f);
        heartbeatAudio.volume = Mathf.Lerp(heartbeatAudio.volume, highestDanger, Time.deltaTime * 3f);
        heartbeatAudio.pitch = Mathf.Lerp(heartbeatAudio.pitch, 1f + highestDanger * 1.5f, Time.deltaTime * 3f);
    }
}