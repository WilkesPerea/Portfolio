using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject shootPoint;
    public float bulletSpeed = 20f;
    public float bulletMaxDistance = 50f;
    public Transform player;
    public float attackInterval = 2f;
    public AudioClip shootSound;

    private float attackTimer = 0f;

    void Update()
    {
        if (player == null) return;

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            ShootAtPlayer();
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position, 1.0f);
            attackTimer = 0f;
        }
    }

    void ShootAtPlayer()
    {
        if (bulletPrefab != null && shootPoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, shootPoint.transform.position, shootPoint.transform.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 targetPosition = player.position;
                targetPosition.y = shootPoint.transform.position.y - 1f;
                Vector3 direction = (targetPosition - shootPoint.transform.position).normalized;
                rb.linearVelocity = direction * bulletSpeed;
            }
        }
    }
}
