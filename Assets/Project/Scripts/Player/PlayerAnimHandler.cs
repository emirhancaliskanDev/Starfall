using UnityEngine;

public class PlayerAnimHandler : MonoBehaviour
{
    PlayerAnimState animState;
    [SerializeField]PlayerMovementHandler movementHandler;


    [SerializeField]Transform idleGameObject;
    [SerializeField]Transform rightGameObject;
    [SerializeField]Transform leftGameObject;

    void Start()
    {
        animState = PlayerAnimState.Idle;
        ChangeAnim();
    }

    void Update()
    {
        
        PlayerAnimState lastState = animState;

        if (movementHandler.GetLinearVelocityX() >=0.4)
        {
            animState = PlayerAnimState.Right;
        }

        if (movementHandler.GetLinearVelocityX() <= -0.4)
        {
            animState = PlayerAnimState.Left;
        }

        if (movementHandler.GetLinearVelocityX() > -0.4 && movementHandler.GetLinearVelocityX() < 0.4)
        {
            animState = PlayerAnimState.Idle;
        }
        if (lastState != animState)
        {
            ChangeAnim();
        }
        
    }

    void ChangeAnim()
    {
        switch (animState)
        {
            case PlayerAnimState.Idle:
                idleGameObject.gameObject.SetActive(true);
                rightGameObject.gameObject.SetActive(false);
                leftGameObject.gameObject.SetActive(false);
                break;
            case PlayerAnimState.Right:
                idleGameObject.gameObject.SetActive(false);
                rightGameObject.gameObject.SetActive(true);
                leftGameObject.gameObject.SetActive(false);
                break;
            case PlayerAnimState.Left:
                idleGameObject.gameObject.SetActive(false);
                rightGameObject.gameObject.SetActive(false);
                leftGameObject.gameObject.SetActive(true);
                break;
            
        }
    }

}
