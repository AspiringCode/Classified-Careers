using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;

    [Header("Timing Settings")]
    public float nameDelay = 1.5f;
    public float dialogueStartDelay = 0.5f;
    public float typingSpeed = 0.15f;

    [Header("Scene Settings")]
    public string nextSceneName;

    private string characterName = "Dr. Voss:";
    private string[] dialogueLines = {
        "Johannes, begin the recording. \n\nWelcome, new cadet. \n\nAt the Classified Careers program, you'll be trained to become an elite operative knowledgeable in various fields, including programming, engineering, and medicine.",
        "Here's how it works (GAME RULES): \n\nYou'll start with real-world careers and then lock more advanced modules. \n\nFret not, you'll have access to hint and instructions to help you navigate through the challenges.",
        "Finish the tasks accordingly, and build your resume to become the top cadet. \n\nNow, let's get started with your first task. \n\nGood luck, cadet."
    };

    private int currentLineIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private string currentLineText;

    void Start()
    {
        nameText.text = "";
        dialogueText.text = "";
        nextButton.gameObject.SetActive(true);
        nextButton.onClick.AddListener(NextDialogue);

        StartCoroutine(ShowNameThenStartDialogue());
    }

    IEnumerator ShowNameThenStartDialogue()
    {
        yield return new WaitForSeconds(nameDelay);
        nameText.text = characterName;

        yield return new WaitForSeconds(dialogueStartDelay);
        typingCoroutine = StartCoroutine(TypeText(dialogueLines[currentLineIndex]));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        currentLineText = text;
        dialogueText.text = "";

        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            // Skip typing animation and show full line
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentLineText;
            isTyping = false;
            return;
        }

        currentLineIndex++;
        if (currentLineIndex < dialogueLines.Length)
        {
            typingCoroutine = StartCoroutine(TypeText(dialogueLines[currentLineIndex]));
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
