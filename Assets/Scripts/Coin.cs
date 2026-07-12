using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1; // Значение, которое прибавляется при сборе монеты
    public static int coinCounter = 0; // Общий счетчик монет, можно сделать статическим для доступа из другого скрипта

    // Метод вызывается при столкновении с объектом с тегом "Player"
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Увеличиваем счетчик монет
            PlayerController1.instance.IncreaseCoinCount(coinValue);

            // Можно добавить звук или анимацию исчезновения
            // Например, вызвать эффект исчезновения здесь

            // Удаляем монету
            Destroy(gameObject);
        }
    }
}