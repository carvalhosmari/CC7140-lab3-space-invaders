using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float limitX = 3f;
    public GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    void Update()
    {
        float move = Input.GetAxis("Horizontal");

        transform.Translate(Vector2.right * move * speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -limitX, limitX);
        transform.position = new Vector3(clampedX, transform.position.y, 0);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }
}