using UnityEngine;

public class JumpSound : MonoBehaviour
{
    public AudioSource jumpAudioSource; // источник звука
    public KeyCode jumpKey = KeyCode.Space; // клавиша прыжка

    void Update()
    {
        if (Input.GetKeyDown(jumpKey))
        {
            jumpAudioSource.Play();
        }
    }
}