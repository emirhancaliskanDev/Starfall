using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    MainInputActions mainInputActions;
    Vector2 inputVector;

    void Awake()
    {
        mainInputActions = new MainInputActions();
        mainInputActions.Enable();

        mainInputActions.Player.Movement.performed += OnInputAction;
        mainInputActions.Player.Movement.canceled += OnInputAction;
    }

    private void OnInputAction(InputAction.CallbackContext context)
    {
        inputVector = context.ReadValue<Vector2>();
    }


    void Update()
    {
        print(inputVector);
    }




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
