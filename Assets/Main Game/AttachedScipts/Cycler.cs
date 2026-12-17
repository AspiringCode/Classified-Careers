using System.Collections;
using UnityEngine;
using TMPro; // For TextMeshPro
using UnityEngine.SceneManagement; // For scene loading

public class DotsCycler : MonoBehaviour
{
    public TextMeshProUGUI textComponent; // Assign your UI text in the inspector
    public float cycleDuration = 5f; // Duration of the dot animation
    public float dotSpeed = 0.5f; // Speed of the dot animation
    public float bootCompleteDuration = 2f; // Time to display "Boot-up complete"
    //public string nextSceneName = "MainScene"; // Set this to the scene you want to load

    private void Start()
    {
        StartCoroutine(CycleDots());
    }

    IEnumerator CycleDots()
    {
        float timer = 0f;
        string baseText = "BOOTING";
        int dotCount = 0;

        // Animate dots for the duration
        while (timer < cycleDuration)
        {
            dotCount = (dotCount % 3) + 1;
            textComponent.text = baseText + new string('.', dotCount);

            yield return new WaitForSeconds(dotSpeed);
            timer += dotSpeed;
        }

        // Show "Boot-up complete"
        textComponent.text = "COMPLETE";
        yield return new WaitForSeconds(bootCompleteDuration);

        // Load next scene
        SceneManager.LoadScene("First_Meeting");
    }
}
