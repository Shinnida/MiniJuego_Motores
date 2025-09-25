using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;       
    public float speed = 2f;       
    public float followRange = 5f; 

    private void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= followRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            direction = new Vector2(direction.x, 0).normalized; 
            transform.position += (Vector3)direction * speed * Time.deltaTime;
        }

    }
}

