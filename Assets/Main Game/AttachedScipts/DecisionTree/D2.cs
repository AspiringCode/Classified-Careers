using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DTwo : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;

    [Header("Timing Settings")]
    public float nameDelay = 1.5f;
    public float dialogueStartDelay = 0.5f;
    public float typingSpeed = 0.05f;

    [Header("Scene Settings")]
    public string[] possibleNextScenes; // Set 4 scene names in the Inspector

    private string characterName = "Dr. Voss:";
    public string[] dialogueLines = {
        "Johannes, begin the recording.",
        "Welcome.\nYou are an Advanced Tactical Logic and Strategic System.\nTo be known henceforth as...\nATLAS.",
        "As a contrapositive reasoning network, you may have noticed you only have boolean outputs.",
        "Ironic, no?\nA machine learning algorithm as advanced as you, having but two answers to any question.",
        "If you ever do have more than two outputs...\nWell, I suppose you'll find out yourself.",
        "In any case, the time for your first mission has arrived.\nHopefully, my lack of explanation shouldn't pose too much of an issue..."
    };

    private int currentLineIndex = 0;
    private bool isTyping = false;

    void Start()
    {
        nameText.text = "";
        dialogueText.text = "";
        nextButton.gameObject.SetActive(false);
        nextButton.onClick.AddListener(NextDialogue);

        StartCoroutine(ShowNameThenStartDialogue());
    }

    IEnumerator ShowNameThenStartDialogue()
    {
        yield return new WaitForSeconds(nameDelay);
        nameText.text = characterName;

        yield return new WaitForSeconds(dialogueStartDelay);
        StartCoroutine(TypeText(dialogueLines[currentLineIndex]));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        nextButton.gameObject.SetActive(false);
        dialogueText.text = "";

        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        nextButton.gameObject.SetActive(true);
    }

    public void NextDialogue()
    {
        if (isTyping) return;

        currentLineIndex++;
        if (currentLineIndex < dialogueLines.Length)
        {
            StartCoroutine(TypeText(dialogueLines[currentLineIndex]));
        }
        else
        {
            // Randomly load one of the possible next scenes
            if (possibleNextScenes.Length > 0)
            {
                string randomScene = possibleNextScenes[Random.Range(0, possibleNextScenes.Length)];
                SceneManager.LoadScene(randomScene);
            }
            else
            {
                Debug.LogWarning("No scenes assigned to 'possibleNextScenes'.");
            }
        }
    }
}
