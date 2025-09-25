using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 10;
    [SerializeField] private AudioClip coinSound;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Trigger detectado con {other.name}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player recogió la moneda");
            GameManager.Instance.AddScore(coinValue);
            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(coinSound, transform.position);
            }
            Destroy(gameObject);
        }
    }
}
