using UnityEngine;
using TMPro;

public class ScoreCalculator : MonoBehaviour
{
    [Range(0f, 100f)] private float valueA = 50f;
    [Range(0f, 100f)] private float valueB = 50f;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        valueA= (float) GlobalValues.morality;
        valueB=(float) GlobalValues.corporate_royalty;
        
        // Normalize values to 0–1
        float normA = valueA / 100f;
        float normB = valueB / 100f;

        // Inverted Tug-of-War score: rewards alignment
        float invertedScore = normA * normB + (1 - normA) * (1 - normB);

        // Add random number between 0 and 100
        float randomAddition = Random.Range(0f, 100f);
        float finalScore = invertedScore + randomAddition;

        // Display final score
        scoreText.text = $"Your Final Score is {finalScore:F2}";
    }
}
