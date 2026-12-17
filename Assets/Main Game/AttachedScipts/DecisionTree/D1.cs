using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ? ADD THIS

public class DOne : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;

    [Header("Timing Settings")]
    public float nameDelay = 1.5f;
    public float dialogueStartDelay = 0.5f;
    public float typingSpeed = 0.05f;

    [Header("Scene Settings")]
    public string nextSceneName; // ? Set this in the inspector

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
            // All dialogues finished ? load new scene
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
