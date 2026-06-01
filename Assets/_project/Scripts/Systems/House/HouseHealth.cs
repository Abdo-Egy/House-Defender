using UnityEngine;
using UnityEngine.UI;

public class HouseHealth : MonoBehaviour, IDamageable
{
    public float CurrentHealth { get; private set; }
    [SerializeField] GameManager gameManager;
    [SerializeField] Slider healthSlider;
    [SerializeField] float maxHealth = 100f;



    private void Start()
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        healthSlider.value = CurrentHealth;

        if(CurrentHealth <= 0)
        {
            gameManager.GameOver();
        }
    }
}
