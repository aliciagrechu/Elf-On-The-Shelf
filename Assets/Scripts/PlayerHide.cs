using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHide : MonoBehaviour
{
    [SerializeField] private Sprite regularSprite;
    [SerializeField] private Sprite hidingSprite;

    [SerializeField] private int regularSpriteDrawOrder;
    [SerializeField] private int hiddenSpriteDrawOrder;
    
    private ObstacleHidingSpot nearestHidingSpot = null;
    private PlayerMovement playerMovement;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rigidBody;
    private bool isHidden = false;
    
    // trigger for caught script
    public bool IsHidden => isHidden;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // if not already hidden, hide (disable player movement while hidden)
        if (Keyboard.current.eKey.wasPressedThisFrame && !isHidden && nearestHidingSpot != null)
        {
            transform.position =
                new Vector3(nearestHidingSpot.HidePosition.x, transform.position.y, transform.position.z);
            playerMovement.enabled = false;
            rigidBody.linearVelocity = Vector2.zero;
            spriteRenderer.sprite = hidingSprite;
            spriteRenderer.sortingOrder = hiddenSpriteDrawOrder;
            isHidden = true;
        }
        // if already hidden, come out
        else if (Keyboard.current.eKey.wasPressedThisFrame && isHidden)
        {
            playerMovement.enabled = true;
            spriteRenderer.sprite = regularSprite;
            spriteRenderer.sortingOrder = regularSpriteDrawOrder;
            isHidden = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ObstacleHidingSpot spot = other.GetComponent<ObstacleHidingSpot>();

        if (spot != null)
        {
            nearestHidingSpot = spot;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        ObstacleHidingSpot spot = other.GetComponent<ObstacleHidingSpot>();

        if (spot != null && spot == nearestHidingSpot)
        {
            nearestHidingSpot = null;
        }
    }
}
