using UnityEngine;

public class WaterfallLift : MonoBehaviour
{
    public float liftForce = 10f; // сила подъема

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D playerRigidbody = other.GetComponent<Rigidbody2D>();
            if (playerRigidbody != null)
            {
                // Применяем силу вверх
                playerRigidbody.AddForce(Vector3.up * liftForce, (ForceMode2D)ForceMode.Acceleration);
            }
        }
    }
}