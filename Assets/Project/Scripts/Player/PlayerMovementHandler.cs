using UnityEngine;

public class PlayerMovementHandler : MonoBehaviour
{
    PlayerInputs playerInputs;
    Rigidbody2D rigidbody2D;
    Vector2 movementDirection;
    [SerializeField]float forcePower;
    

    void Awake()
    {
        playerInputs = GetComponent<PlayerInputs>();
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        movementDirection = playerInputs.GetInputVector;
        rigidbody2D.AddRelativeForce(movementDirection * forcePower,ForceMode2D.Force);
    }

    public float GetLinearVelocityX()
    {
        float linearVelocity = rigidbody2D.linearVelocity.x;
        return linearVelocity;
    }
}
