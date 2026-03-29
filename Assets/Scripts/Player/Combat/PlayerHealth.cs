using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [HideInInspector]
    public float health;
    public float maxHealth;

    [Header("Health Bar")]
    public HealthBar healthBar;

    [Header("XP")]
    [HideInInspector]
    public float currentXp;

    private void Start()
    {
        health = maxHealth;
    }

    public void DamagePlayer(float damage)
    {
        health -= damage;
    }

    private void Update()
    {
        healthBar.SetHealth(health);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
