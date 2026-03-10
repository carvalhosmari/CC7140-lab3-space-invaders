using UnityEngine;

public class Alien : MonoBehaviour
{
    public int points = 10;
    
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("PlayerBullet"))
        {
            Destroy(col.gameObject);
            Destroy(gameObject);
            GameManager.instance.AddScore(points);
            GameManager.instance.KillAllien();
        }

        if (col.CompareTag("Bottom"))
        {
            GameManager.instance.GameOver();
        }
    }
}