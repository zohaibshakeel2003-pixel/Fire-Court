using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Coroutine ke liye zaroori hai

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 50f;
    public float health = 50f;
    private Animator anim;
    public Slider healthSlider;
    private bool isDead = false;

    [Header("Dodge Settings")]
    public float dodgeDistance = 2.0f; // Kitna door move hona hai
    public float dodgeSpeed = 5.0f;    // Kitni tezi se move hona hai

    void Start()
    {
        anim = GetComponent<Animator>();
        health = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        healthSlider.value = health;

        if (health <= 0f)
        {
            Die();
        }
        else
        {
            // --- INCREASED DODGE CHANCE (60%) ---
            float dodgeChance = Random.Range(0f, 1f); 

            if (dodgeChance > 0.4f) // 0.4 se upar matlab 60% chance
            {
                if (anim != null) anim.SetTrigger("Dodge");
                StartCoroutine(DodgeMove()); // Physically move karne ke liye coroutine
            }
            else 
            {
                if (anim != null) anim.SetTrigger("GetHit");
            }
        }
    }

    // Dushman ko side par move karne ka logic
    IEnumerator DodgeMove()
    {
        Vector3 startPosition = transform.position;
        // Randomly decide karega ke Left jana hai ya Right
        Vector3 direction = Random.value > 0.5f ? transform.right : -transform.right;
        Vector3 targetPosition = startPosition + direction * dodgeDistance;

        float elapsed = 0;
        float duration = 0.5f; // Dodge kitni dair mein mukammal ho

        while (elapsed < duration)
        {
            // Smoothly move karne ke liye Lerp ka istemal
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void Die()
    {
        isDead = true;
        if (anim != null) anim.SetTrigger("Die");
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject, 3f);
    }
}