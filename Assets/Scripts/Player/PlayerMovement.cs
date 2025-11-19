using UnityEngine;

using UniRx;
using System;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private float moveSpeed;


    private CompositeDisposable _cd = new CompositeDisposable();
    private Vector2 input;


    private void OnEnable()
    {
        playerInput.MoveStream.Subscribe(v => input = v.normalized).AddTo(_cd);
    }
    private void FixedUpdate()
    {
        Vector2 velocity =  moveSpeed * input;
        rb.linearVelocity = new Vector3(velocity.x, 0 , velocity.y);        
    }
    private void OnDisable()
    {
        _cd.Clear();
    }
}
