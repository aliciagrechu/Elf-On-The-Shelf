using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerHide : MonoBehaviour
{
    [SerializeField] private Sprite regularSprite;
    [SerializeField] private Sprite hidingSprite;

    [SerializeField] private int regularSpriteDrawOrder;
    [SerializeField] private int hiddenSpriteDrawOrder;

    [SerializeField] private PenguinWatcher penguin;
    [SerializeField] private GameObject caughtText;
    
    private ObstacleHidingSpot nearestHidingSpot = null;
    private PlayerMovement playerMovement;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rigidBody;
    
    private bool isHidden = false;
    private bool isCaught = false;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isCaught)
        {
            playerMovement.enabled = false;
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }
        
        if (Keyboard.current.eKey.wasPressedThisFrame && !isHidden && nearestHidingSpot != null)
        {
            transform.position =
                new Vector3(nearestHidingSpot.HidePosition.x, transform.position.y, transform.position.z);
            playerMovement.enabled = false;
            rigidBody.linearVelocity = Vector2.zero;
            spriteRenderer.flipX = false;
            spriteRenderer.sprite = hidingSprite;
            spriteRenderer.sortingOrder = hiddenSpriteDrawOrder;
            isHidden = true;
            if (AudioManager.Instance)
                AudioManager.Instance.PlayHide();
        }
        else if (Keyboard.current.eKey.wasPressedThisFrame && isHidden)
        {
            playerMovement.enabled = true;
            spriteRenderer.sprite = regularSprite;
            spriteRenderer.sortingOrder = regularSpriteDrawOrder;
            isHidden = false;
        }
        
        if (!isHidden && penguin.IsWatching)
        {
            isCaught = true;
            playerMovement.enabled = false;
            rigidBody.linearVelocity = Vector2.zero;
            if (AudioManager.Instance)
                AudioManager.Instance.PlayLose();
            caughtText.SetActive(true);
            Invoke(nameof(RestartLevel), 2.0f);
        }
    }

    public void FinishLevel()
    {
        enabled = false;
        penguin.enabled = false;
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

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
