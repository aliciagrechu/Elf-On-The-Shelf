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
    private bool jumpRequested = false;
    private bool grounded = true;
    
    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        direction = 0;

        Vector2 playerFeetPos = new Vector2(boxCollider.bounds.center.x, boxCollider.bounds.min.y);
        Vector2 groundColliderSize = new Vector2(boxCollider.bounds.size.x * 0.9f, 0.1f);
        Collider2D landed = Physics2D.OverlapBox(playerFeetPos, groundColliderSize, 0.0f, groundLayer);
        grounded = landed != null && rigidBody.linearVelocityY <= 0.01f;
        
        if (Keyboard.current.dKey.isPressed)
        {
            direction += 1;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            direction -= 1;
        }

        if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpRequested = true;

        if (AudioManager.Instance)
        {
            if (direction != 0 && grounded && !jumpRequested)
                AudioManager.Instance.StartWalking();
            else
                AudioManager.Instance.StopWalking();
        }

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

    private void OnDisable()
    {
        direction = 0;
        jumpRequested = false;
        if (AudioManager.Instance)
            AudioManager.Instance.StopWalking();
    }

    private void FixedUpdate()
    {
        rigidBody.linearVelocity = new Vector2(playerMoveSpeed * direction, rigidBody.linearVelocityY);

        if (jumpRequested && grounded)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocityX, playerJumpSpeed);
            grounded = false;
            if (AudioManager.Instance)
                AudioManager.Instance.PlayJump();
        }
        jumpRequested = false;
    }
}
