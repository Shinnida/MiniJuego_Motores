using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1;
    [SerializeField] private AudioClip healSound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);

                if (healSound != null)
                {
                    AudioSource.PlayClipAtPoint(healSound, transform.position);
                }

                Destroy(gameObject); 

            }
        }
    }
}
