using System.Collections;
using TMPro;
using UnityEngine;

public class TextDisappearing : MonoBehaviour
{
    private IEnumerator Start()
    {
        var label = GetComponent<TextMeshProUGUI>();
        var rect = label.rectTransform;
        rect.anchorMin = new Vector2(0.05f, 0.06f);
        rect.anchorMax = new Vector2(0.95f, 0.32f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSizeMax = label.fontSize;
        label.fontSizeMin = 10f;
        label.enableAutoSizing = true;

        yield return new WaitForSecondsRealtime(5f);
        gameObject.SetActive(false);
    }
}
