using UnityEngine;

public class TriggerArea : MonoBehaviour
{
    public Enemy enemy; // —сылка на врага

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (enemy != null)
            {
                enemy.ActivateEnemy();
            }
        }
    }
}