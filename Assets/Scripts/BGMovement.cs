using UnityEngine;

public class MovingBackground : MonoBehaviour
{
    public float speed = 2f;
    public float resetPositionX = -20f;
    public float startPositionX = 20f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x <= resetPositionX)
        {
            transform.position = new Vector3(
                startPositionX,
                transform.position.y,
                transform.position.z
            );
        }
    }
}
