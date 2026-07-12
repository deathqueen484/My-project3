using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthSystem : MonoBehaviour
{
    [Header("Здоровье")]
    [Tooltip("Спрайты от полного HP до критического. Индекс 0 = полное.")]
    public Sprite[] healthStages;

    [Header("UI")]
    [Tooltip("Перетащи сюда объект pixil-frame-0 (22)_0 из player")]
    public SpriteRenderer healthBarRenderer;

    // ──────────────────────────────────────────────
    private int currentStage = 0;
    private bool isDead = false;

    void Start()
    {
        if (healthStages == null || healthStages.Length == 0)
        {
            Debug.LogError("[HealthSystem] Массив healthStages пустой!");
            return;
        }

        currentStage = 0;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentStage++;
        UpdateHealthBar();

        if (currentStage >= healthStages.Length)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarRenderer == null) return;

        int safeIndex = Mathf.Clamp(currentStage, 0, healthStages.Length - 1);
        healthBarRenderer.sprite = healthStages[safeIndex];
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("[HealthSystem] Игрок умер — рестарт уровня");
        Invoke(nameof(RestartLevel), 0.5f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}