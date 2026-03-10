using UnityEngine;

public class AlienGrid : MonoBehaviour
{
    public float speed = .55f;
    public float moveDown = 0.25f;

    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
        updateSpeed();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Wall"))
        {
            direction *= -1;
            transform.position += Vector3.down * moveDown;
        }

    }

    void updateSpeed()
    {
        if (GameManager.instance.getLevel() == 2) {
            speed = 0.75f;
        } else if (GameManager.instance.getLevel() == 3) {
            speed = 0.95f;
        }
    }
    


}