using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    private GameInput _inputActions;

    public event Action JumpPressed;
    public event Action ShootPressed;

    private void Awake()
    {
        _inputActions = new();
    }

    private void OnEnable()
    {
        _inputActions.Enable();

        _inputActions.Bird.Jump.started += OnJump;
        _inputActions.Bird.Shoot.started += OnShoot;
    }

    private void OnDisable()
    {
        _inputActions.Bird.Jump.started -= OnJump;
        _inputActions.Bird.Shoot.started -= OnShoot;

        _inputActions.Disable();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        JumpPressed?.Invoke();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        ShootPressed?.Invoke();
    }
}