using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private GameObject winScreen;
    [SerializeField] private Rigidbody2D rigidBody;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
        PlayerHide playerHide = other.GetComponent<PlayerHide>();
        rigidBody.linearVelocity = Vector2.zero;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
            playerHide.enabled = false;
            winScreen.SetActive(true);
        }
    }
}