using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerMoveSpeed = 10.0f;
    [SerializeField] private float playerJumpSpeed = 7.5f;
    
    [SerializeField] private LayerMask groundLayer;
    
    private Rigidbody2D rigidBody;
    private BoxCollider2D boxCollider;

    private int direction = 0;
    private bool isJumping = false;
    private bool grounded = true;
    
    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }
    
    void Update()
    {
        // reset every frame
        direction = 0;

        // check if player is currently on the ground to see if they can jump
        Vector2 playerFeetPos = new Vector2(boxCollider.bounds.center.x, boxCollider.bounds.min.y);
        Vector2 groundColliderSize = new Vector2(boxCollider.bounds.size.x * 0.9f, 0.1f);
        Collider2D landed = Physics2D.OverlapBox(playerFeetPos, groundColliderSize, 0.0f, groundLayer);
        if (landed != null)
            grounded = true;
        else 
            grounded = false;
        
        // keyboard input
        if (Keyboard.current.dKey.isPressed)
            direction += 1;
        
        if (Keyboard.current.aKey.isPressed)
            direction -= 1;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            isJumping = true;
    }

    private void FixedUpdate()
    {
        // adjust player velocity for left/right movement
        rigidBody.linearVelocity = new Vector2(playerMoveSpeed * direction, rigidBody.linearVelocityY);

        // adjust player velocity for jumping
        if (isJumping && grounded)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocityX, playerJumpSpeed);
        }
        isJumping = false;
    }
}
