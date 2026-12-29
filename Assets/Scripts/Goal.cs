using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private GameObject winScreen;
    [SerializeField] private Rigidbody2D rigidBody;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
        PlayerHide playerHide = other.GetComponent<PlayerHide>();

        if (playerMovement && playerHide && playerHide.enabled && !winScreen.activeSelf)
        {
            rigidBody.linearVelocity = Vector2.zero;
            playerMovement.enabled = false;
            if (AudioManager.Instance)
                AudioManager.Instance.PlayWin();
            playerHide.FinishLevel();
            winScreen.SetActive(true);
        }
    }
}