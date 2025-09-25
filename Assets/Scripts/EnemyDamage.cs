using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;
    public float knockbackForce = 5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Vector2 direction = (collision.transform.position - transform.position).normalized;

            direction = new Vector2(direction.x, 0).normalized;

            collision.GetComponent<PlayerHealth>().TakeDamage(damage, direction * knockbackForce);
        }
    }
}
