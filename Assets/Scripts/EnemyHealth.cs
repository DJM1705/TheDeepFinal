using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int health = 5;

    private Renderer rend;
    private Color originalColor;
    private bool isShaking = false;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        originalColor = rend.material.color;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        StartCoroutine(DamageFlash());
        StartCoroutine(ShakeEffect());

        if (health <= 0)
        {
            Die();
        }
    }

    IEnumerator DamageFlash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        rend.material.color = originalColor;
    }

    IEnumerator ShakeEffect()
    {
        if (isShaking) yield break;
        isShaking = true;

        Vector3 originalPos = transform.localPosition;

        float duration = 0.15f;
        float timer = 0f;
        float strength = 0.15f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            transform.localPosition = originalPos + (Random.insideUnitSphere * strength);
            yield return null;
        }

        transform.localPosition = originalPos;
        isShaking = false;
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
