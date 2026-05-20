using UnityEngine;

public class TheySayShooterShoots : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject shootPoint;
    public float bulletSpeed = 30f;
    public float bulletMaxDistance = 50f;
    public KeyCode shootKey = KeyCode.Mouse0;
    public AudioClip shootSound;

    void Update()
    {
        if (Input.GetKeyDown(shootKey))
        {
            Shoot();
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position, 80.0f);
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && shootPoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, shootPoint.transform.position, shootPoint.transform.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = shootPoint.transform.forward * bulletSpeed;
            }
        }
    }
}