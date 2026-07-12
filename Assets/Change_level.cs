using UnityEngine;
using UnityEngine.SceneManagement;
public class Change_level : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Настройки перехода")]
    [Tooltip("Точное имя сцены, которую нужно загрузить")]
    [SerializeField] private string NextSceneName = "New_level2";


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(NextSceneName);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
