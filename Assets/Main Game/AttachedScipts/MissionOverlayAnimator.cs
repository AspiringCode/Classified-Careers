using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MissionOverlayAnimator : MonoBehaviour
{
    [Header("Image Expansion")]
    public RectTransform imageToExpand;
    public float targetHeight = 300f;
    public float expansionDuration = 0.5f;

    [Header("Text Typing")]
    public List<TextMeshProUGUI> textComponents;
    [TextArea(3, 10)]
    public List<string> textsToType;

    [Header("Optional Settings")]
    public float charactersPerSecond = 50f;

    private void OnEnable()
    {
        StartCoroutine(AnimateOverlay());
    }

    IEnumerator AnimateOverlay()
    {
        // Expand image
        if (imageToExpand != null)
        {
            float elapsed = 0f;
            float startHeight = 0f;
            Vector2 size = imageToExpand.sizeDelta;
            size.y = 0;
            imageToExpand.sizeDelta = size;

            while (elapsed < expansionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / expansionDuration);
                size.y = Mathf.Lerp(startHeight, targetHeight, t);
                imageToExpand.sizeDelta = size;
                yield return null;
            }

            // Ensure it ends at target height
            size.y = targetHeight;
            imageToExpand.sizeDelta = size;
        }

        // Start typing out text
        for (int i = 0; i < textComponents.Count && i < textsToType.Count; i++)
        {
            TextMeshProUGUI tmp = textComponents[i];
            string fullText = textsToType[i];
            tmp.text = "";

            for (int j = 0; j <= fullText.Length; j++)
            {
                tmp.text = fullText.Substring(0, j);
                yield return new WaitForSeconds(1f / charactersPerSecond);
            }
        }
    }
}
