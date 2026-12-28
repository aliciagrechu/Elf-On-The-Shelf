using UnityEngine;

public class TextDisappearing : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 4.0f);
    }
}
