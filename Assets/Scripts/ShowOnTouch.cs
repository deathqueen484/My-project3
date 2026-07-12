using UnityEngine;

public class ShowOnTouch : MonoBehaviour
{
    [Header("Настройки")]
    public string playerTag = "Player";

    [Tooltip("Объект с картинкой/текстом который нужно показать")]
    public SpriteRenderer targetSprite;

    [Tooltip("Сколько секунд показывать")]
    public float showDuration = 3f;

    void Start()
    {
        if (targetSprite != null)
            targetSprite.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (targetSprite == null)
        {
            Debug.LogWarning("[ShowOnTouch] Target Sprite не назначен!");
            return;
        }

        CancelInvoke(nameof(HideSprite));

        targetSprite.enabled = true;
        Invoke(nameof(HideSprite), showDuration);
    }

    void HideSprite()
    {
        if (targetSprite != null)
            targetSprite.enabled = false;
    }
}