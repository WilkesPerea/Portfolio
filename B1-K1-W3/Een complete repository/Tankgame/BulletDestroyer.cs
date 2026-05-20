using UnityEngine;

public class BulletDestroyer : MonoBehaviour
{
    public Transform shootPoint;
    public float bulletMaxDistance = 50f; 
    public int damage = 10;

    private Vector3 startPosition;
    private float maxDistance;

    void Start()
    {
        startPosition = shootPoint != null ? shootPoint.position : transform.position;
        maxDistance = bulletMaxDistance;
    }

    void Update()
    {
        if (Vector3.Distance(startPosition, transform.position) > maxDistance)
        {
            Destroy(gameObject);
        }
    }
}