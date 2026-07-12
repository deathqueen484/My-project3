using UnityEngine;

public class TrapsControler : MonoBehaviour
{
    [Header("Настройки шипов")]
    public float damageDelay = 1f;
    public int damageAmount = 20;
    private float lastDamageTime;

    void Start()
    {
        lastDamageTime = -damageDelay;
    }

    void OnTriggerStay2D(Collider2D other)
    {

        if (other.CompareTag("Player") && Time.time >= lastDamageTime + damageDelay)
        {

            HealthSystem health = other.GetComponent<HealthSystem>();

            if (health != null)
            {

                health.TakeDamage(damageAmount);
                lastDamageTime = Time.time;
            }

            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 knockback = (other.transform.position - transform.position).normalized;
                rb.AddForce(knockback * 5f, ForceMode2D.Impulse);
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }
    }
}