using UnityEngine;

public class AlienShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float shootRate = 3f;

    

    void Shoot()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.identity);
    }
}