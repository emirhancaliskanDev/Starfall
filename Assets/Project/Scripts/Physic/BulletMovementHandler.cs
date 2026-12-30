using UnityEngine;

public class BulletMovementHandler : MonoBehaviour
{
    [SerializeField]float bulletSpeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * Time.deltaTime * bulletSpeed);
    }
}
