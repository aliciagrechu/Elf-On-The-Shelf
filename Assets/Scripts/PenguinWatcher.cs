using UnityEngine;
using Random = UnityEngine.Random;

public class PenguinWatcher : MonoBehaviour
{
    private enum State
    {
        FacingAway,
        TurningToward,
        FacingPlayer,
        TurningAway
    }

    private State currState;
    
    private float watchingTime = 3.0f;
    private float turningTime = 3.0f;
    private float randomTimer;
    private float timer;
    
    private SpriteRenderer spriteRenderer;
    
    [SerializeField] private Sprite facingAwaySprite;
    [SerializeField] private Sprite watchingSprite;
    [SerializeField] private Sprite[] turningSprites;
    
    // triggers for vignette
    public bool IsTurningToward => currState == State.TurningToward;
    public bool IsWatching => currState == State.FacingPlayer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = facingAwaySprite;
    }

    private void Start()
    {
        RollRandom();
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        // if currently facing away, start turning toward the player when randomTimer value is reached
        if (currState == State.FacingAway)
        {
            if (timer >= randomTimer)
            {
                // start turning!!!!!!!
                currState = State.TurningToward;
                if (AudioManager.Instance)
                    AudioManager.Instance.PlayAlarm();
                ResetTimer();
            }
        }

        else if (currState == State.TurningToward)
        {
            // activate vignette for the duration of turningTime 
            if (timer >= turningTime)
            {
                // done turning, move to facing state
                spriteRenderer.sprite = watchingSprite;
                currState = State.FacingPlayer;
                ResetTimer();
            }
            else
            {
                // keep turning toward
                spriteRenderer.sprite = turningSprites[TurningFrame()];
            }
        }

        else if (currState == State.FacingPlayer)
        {
            if (timer >= watchingTime)
            {
                // done watching, start turning away
                currState = State.TurningAway;
                ResetTimer();
            }
        }

        else if (currState == State.TurningAway)
        {
            if (timer >= turningTime)
            {
                // done turning, return to facing away and repeat cycle
                spriteRenderer.sprite = facingAwaySprite;
                currState = State.FacingAway;
                RollRandom();
                ResetTimer();
            }
            else
            {
                // keep turning away
                int reverseFrame = turningSprites.Length - 1 - TurningFrame();
                spriteRenderer.sprite = turningSprites[reverseFrame];
            }
        }
    }

    void RollRandom()
    {
        randomTimer = Random.Range(3.0f, 10.0f);
    }

    void ResetTimer()
    {
        timer = 0.0f;
    }

    int TurningFrame()
    {
        return (int)((timer / turningTime) * turningSprites.Length);
    }
}