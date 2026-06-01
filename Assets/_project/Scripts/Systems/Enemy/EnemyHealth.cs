using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour,IDamageable
{
    [SerializeField] Slider slider;
    [SerializeField] ParticleSystem blood;

    float currentHealth = 100;

    void Start()
    {
        slider.maxValue = 100;
        slider.value = currentHealth;
    }
    private void Update()
    {
        if(Keyboard.current.fKey.wasPressedThisFrame)
        {
            TakeDamage(20);
        }
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        slider.value = currentHealth;
        blood.Play();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GetComponent<EnemyMovement>().Damage();
    }
}
