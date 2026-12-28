using System;
using UnityEngine;
using UnityEngine.UI;

public class WarningFlash : MonoBehaviour
{
    [SerializeField] private PenguinWatcher penguin;
    [SerializeField] private float pulseSpeed = 1.0f;
    
    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        float alpha = 0.0f;

        // pulse a red vignette
        if (penguin.IsTurningToward)
        {
            alpha = Mathf.PingPong(Time.time * pulseSpeed, 0.5f);
        }
        
        // apply changes, if any
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}
