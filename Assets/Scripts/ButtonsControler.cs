using UnityEngine;

public class ButtonsControler : MonoBehaviour
{
    public float displayDuration = 5f; // 5 или 10 секунд

    void Start()
    {
        Invoke("HideFrame", displayDuration);
    }

    void HideFrame()
    {
        gameObject.SetActive(false);
    }
}
