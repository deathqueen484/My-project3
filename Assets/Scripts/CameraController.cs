using UnityEngine;

public class CameraController : MonoBehaviour
{


    public Transform target;

    public Transform farBackground, middleBackground;

    private float lastXPos;

    public float minHeight;
    public float maxHeight;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastXPos = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(target.position.x, transform.position.y, transform.position.z);

        transform.position = new Vector3(target.position.x, Mathf.Clamp(target.position.y, minHeight, maxHeight), transform.position.z);

        float amountToMoveX = transform.position.x - lastXPos;

        farBackground.position = transform.position + new Vector3(amountToMoveX, 0f, 0f);
        middleBackground.position += new Vector3(amountToMoveX * .5f, 0f, 0f);

        lastXPos = transform.position.x;
    }
}
