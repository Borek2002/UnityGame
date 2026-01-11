using UnityEngine;

public class EagleController : MonoBehaviour
{
    public float speed = 5f;             // prêdkoœæ ruchu
    public float destroyX = -11f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        // sprawdzanie, czy obiekt przekroczy³ granicê
        if (transform.position.x <= destroyX)
        {
            Destroy(gameObject);  // usuwa obiekt ze sceny
        }
    }
}
