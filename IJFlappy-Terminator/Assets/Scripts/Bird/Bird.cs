//using System;
using UnityEngine;

[RequireComponent (typeof(Rigidbody2D), typeof(Collider2D))]

public class Bird : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private BirdMover _mover;
    [SerializeField] private BirdAnimator _animator;
    [SerializeField] private BirdShooter _birdShooter;

    //public event Action Died;
    
    private void Awake()
    {
        GetComponent<Rigidbody2D>().freezeRotation = true;
    }
   
    private void OnEnable()
    {
        _inputReader.JumpClicked += OnJumpClicked;
        _inputReader.ShootClicked += OnShootClicked;
    }

    private void OnDisable()
    {
        _inputReader.JumpClicked -= OnJumpClicked;
        _inputReader.ShootClicked -= OnShootClicked;
    }

    private void OnJumpClicked()
    {
        _mover.Jump();
    }

    private void OnShootClicked()
    {
        _animator.Shoot();

        //_birdShooter.Shoot();
    }
}