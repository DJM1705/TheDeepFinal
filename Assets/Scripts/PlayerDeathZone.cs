using UnityEngine;
using System.Collections.Generic;

public class PlayerDeathZone : MonoBehaviour
{
    [SerializeField] private DeathManager deathManager;

    private List<EnemyCountdown> enemiesInside = new List<EnemyCountdown>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            var countdown = other.GetComponent<EnemyCountdown>();
            if (countdown != null)
            {
                countdown.deathManager = deathManager;
                deathManager.EnemyEntered(countdown);
            }
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            var countdown = other.GetComponent<EnemyCountdown>();
            if (countdown != null)
            {
                enemiesInside.Remove(countdown);
                deathManager.EnemyLeft(countdown);
            }
        }
    }
}