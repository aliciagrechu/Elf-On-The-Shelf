using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerMoveSpeed = 10.0f;
    [SerializeField] private float playerJumpSpeed = 7.5f;
    
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite jumpingSprite;
    [SerializeField] private Sprite[] walkingSprites;

    private SpriteRenderer spriteRenderer;
    
    private Rigidbody2D rigidBody;
    private BoxCollider2D boxCollider;

    private float timePerFrame = 0.15f;
    private float walkTimer = 0.0f;

    private int direction = 0;
    private bool isJumping = false;
    private bool grounded = true;
    
    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        {
            direction += 1;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            direction -= 1;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isJumping = true;
        }

        //walking and jumping sfx

        if (direction != 0 && grounded)
        {
            AudioManager.Instance.StartWalking();
        }
        else
        {
            AudioManager.Instance.StopWalking();
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isJumping = true;
            AudioManager.Instance.PlayJump();
        }


        // movement animations
        if (direction < 0)
            spriteRenderer.flipX = true;
        else if (direction > 0)
            spriteRenderer.flipX = false;
        
        if (!grounded)
        {
            spriteRenderer.sprite = jumpingSprite;
        }
        else if (direction != 0)
        {
            walkTimer += Time.deltaTime;
            int frame = (int)(walkTimer / timePerFrame) % walkingSprites.Length;
            
            spriteRenderer.sprite = walkingSprites[frame];
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
            walkTimer = 0.0f;
        }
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
