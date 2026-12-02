using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public float Move { get; private set; } = 0;
    public bool IsStabilizing { get; private set; } = false;
    public bool IsAttacking { get; private set; } = false;

    private InputAction moveAction;
    private InputAction stabilizeAction;
    private InputAction attackAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        stabilizeAction = InputSystem.actions.FindAction("Stabilize");
        attackAction = InputSystem.actions.FindAction("Attack");
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;
        stabilizeAction.performed += OnStabilize;
        stabilizeAction.canceled += OnStabilize;
        attackAction.performed += OnAttack;
        attackAction.canceled += OnAttack;
    }

    void OnDestroy()
    {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;
        stabilizeAction.performed -= OnStabilize;
        stabilizeAction.canceled -= OnStabilize;
        attackAction.performed -= OnAttack;
        attackAction.canceled -= OnAttack;
    }

    void OnMove(InputAction.CallbackContext context)
    {
        Move = context.ReadValue<Vector2>().y;
    }

    void OnStabilize(InputAction.CallbackContext context)
    {
        IsStabilizing = context.performed;
    }

    void OnAttack(InputAction.CallbackContext context)
    {
        IsAttacking = context.performed;
    }
}
