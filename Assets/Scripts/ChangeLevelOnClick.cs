using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeLevelOnClick : MonoBehaviour
{
    [Header("Настройки перехода")]
    [Tooltip("Точное имя сцены, которую нужно загрузить")]
    [SerializeField] private string NextSceneName = "New_level2";

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Левый клик мыши
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                SceneManager.LoadScene(NextSceneName);
            }
        }
    }
}
