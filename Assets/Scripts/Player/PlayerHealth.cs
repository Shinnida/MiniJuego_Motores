using UnityEngine;
using UnityEngine.UI; // Importante para usar Slider

public class PlayerHealth : MonoBehaviour
{

    public int maxHealth = 5;
    private int currentHealth;

    public Slider healthSlider; // referencia a la barra

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage, Vector2 knockback)
    {
        currentHealth -= damage;
        Debug.Log("Vida actual: " + currentHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockback, ForceMode2D.Impulse);
        }

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Debug.Log("Jugador curado. Vida actual: " + currentHealth);
    }

    void Die()
    {
        Debug.Log("El jugador murió");
        // aquí puedes reiniciar el nivel
    }
}
