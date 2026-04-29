using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public Collider2D floorCollider;

    private Rigidbody2D _rb;
    public bool isGrounded => _rb.IsTouching(floorCollider);
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void OnJump(InputValue inputValue)
    {
        if(isGrounded)
        {
            _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}
