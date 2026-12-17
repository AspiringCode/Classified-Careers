using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class SentenceData
{
    public TextMeshProUGUI sentenceText;     // The main sentence (e.g., "No civilians...")
    public TextMeshProUGUI counterText;      // The counter next to it (e.g., (1/3))
    public int totalButtons;                 // Total related buttons
    [TextArea] public List<string> sentenceVariants; // Variants based on progress

    [HideInInspector] public int pressedCount = 0;   // How many buttons have been pressed
}

public class SentenceTracker : MonoBehaviour
{
    public List<SentenceData> trackedSentences; // List of all sentence groups

    /// <summary>
    /// Call this when a button related to a sentence is pressed.
    /// </summary>
    /// <param name="sentenceIndex">Index into the trackedSentences list</param>
    public void RegisterProgress(int sentenceIndex)
    {
        if (sentenceIndex < 0 || sentenceIndex >= trackedSentences.Count) return;

        SentenceData data = trackedSentences[sentenceIndex];
        if (data.pressedCount >= data.totalButtons) return;

        data.pressedCount++;
        ClueProgressTracker.Instance.totalCluesFound++;

        // Update the sentence text using the best matching variant
        int variantIndex = Mathf.Min(data.pressedCount - 1, data.sentenceVariants.Count - 1);
        if (data.sentenceText != null && data.sentenceVariants.Count > 0)
            data.sentenceText.text = data.sentenceVariants[variantIndex];

        // Update the progress counter
        if (data.counterText != null)
            data.counterText.text = $"({data.pressedCount}/{data.totalButtons})";
    }
}
