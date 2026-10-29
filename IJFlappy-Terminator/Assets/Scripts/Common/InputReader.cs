using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    private @GameInput _inputActions;

    public Action JumpClicked;
    public Action ShootClicked;

    private void Awake()
    {
        _inputActions = new();
        _inputActions.Enable();
    }

    private void OnEnable()
    {
        _inputActions.Bird.Jump.started += OnJump;
        _inputActions.Bird.Shoot.started += OnShoot;
    }

    private void OnDisable()
    {
        _inputActions.Bird.Jump.started -= OnJump;
        _inputActions.Bird.Shoot.started -= OnShoot;
    }

    private void OnDestroy()
    {
        _inputActions.Disable();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        JumpClicked?.Invoke();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        ShootClicked?.Invoke();
    }
}