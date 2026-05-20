using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Health")]
    public Slider healthBar;
    public TMP_Text healthText;
    public int health = 100;
    public int maxHealth = 0;
    public int damagetaken = 20;
    public AudioClip deathSound;
    public ParticleSystem deathEffect;
    public SpawnManager spawnManager;

    void Start()
    {
        maxHealth = health;

        if (spawnManager == null)
        {
            spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
            if (spawnManager == null)
            {
                Debug.LogWarning("SpawnManager not found in the scene.");
            }
        }
    }

    void Update()
    {
        // health bar
        healthText.text = health + " / " + maxHealth;
        healthBar.value = (float)health / (float)maxHealth;

        OutOfBounds();

        if (health <= 0)
            Die();
    }

    private void OutOfBounds()
    {
        // check if player is out of bounds
        if (transform.position.y < -15f)
        {
            Die();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bullet")
        {
            health = health - damagetaken;
        }
    }

    void Die()
    {
        if (spawnManager != null)
        {
            spawnManager.UpdateScore(1);
        }
        else
        {
            Debug.LogWarning("SpawnManager reference not set on Health script.");
        }

        Debug.Log(gameObject.name + " died!");

        if (deathEffect != null)
        {
            ParticleSystem effect = Instantiate(deathEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);

            if (deathSound != null)
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position, 50.0f);
            }
        }
        Destroy(gameObject);
    }
}
