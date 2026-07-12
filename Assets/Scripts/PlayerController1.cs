using UnityEngine;

public class PlayerController1 : MonoBehaviour
{
    public static PlayerController1 instance; // Для доступа из другого скрипта

    [Header("Счетчик монет")]
    public int coinCount = 0; // От 0 до 9
    public Sprite[] coinSprites; // Массив спрайтов для отображения цифр 0-9
    public SpriteRenderer coinDisplayRenderer; // Визуальный компонент для отображения цифры

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Метод для увеличения счетчика
    public void IncreaseCoinCount(int amount)
    {
        coinCount += amount;
        if (coinCount > 30)
        {
            coinCount = 30; // Ограничение до 9
        }
        UpdateCoinDisplay();
    }

    // Обновляем отображение цифры
    private void UpdateCoinDisplay()
    {
        if (coinSprites != null && coinDisplayRenderer != null)
        {
            int index = Mathf.Clamp(coinCount, 0, 30);
            coinDisplayRenderer.sprite = coinSprites[index];
        }
    }
}