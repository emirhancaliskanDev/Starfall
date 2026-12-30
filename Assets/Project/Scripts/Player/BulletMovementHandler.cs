using UnityEngine;

public class BulletMovementHandler : MonoBehaviour
{
    [SerializeField]float bulletSpeed;
    Rigidbody2D rigidbody2D;

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rigidbody2D.linearVelocity = transform.up * bulletSpeed;
    }
}
