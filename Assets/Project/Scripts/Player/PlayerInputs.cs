using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    MainInputActions mainInputActions;
    Vector2 inputVector;
    public event Action OnAttackEvent;

    void Awake()
    {
        mainInputActions = new MainInputActions();
        mainInputActions.Enable();

        mainInputActions.Player.Movement.performed += OnInputAction;
        mainInputActions.Player.Movement.canceled += OnInputAction;

        mainInputActions.Player.Attack.performed += OnAttackInput;
    }

    private void OnAttackInput(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {
            OnAttackEvent?.Invoke();
        }
    }

    private void OnInputAction(InputAction.CallbackContext context)
    {
        inputVector = context.ReadValue<Vector2>();
    }

    public Vector2 GetInputVector => inputVector;


    #region Helpers
    void OnDestroy()
    {
        mainInputActions.Disable();
    }
    void OnDisable()
    {
        mainInputActions.Disable();
    }
    #endregion 
}
