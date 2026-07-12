using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Мгновенный рестарт уровня при касании объекта.
/// Вешается на опасный объект. Collider2D → Is Trigger.
/// </summary>
public class InstantKill : MonoBehaviour
{
    public string playerTag = "Player";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

