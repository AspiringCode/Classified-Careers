using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Typer1 : MonoBehaviour
{
    public TextMeshProUGUI textBox;
    [TextArea]
    public string fullText;
    public float typingSpeed = 0.05f;

    private Coroutine typingCoroutine;

    void Start()
    {
        StartTyping();
    }

    public void StartTyping() {
        if (typingCoroutine!=null) {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText());

    }

    IEnumerator TypeText() {
        textBox.text = "";
        foreach (char c in fullText) {
            textBox.text+=c;
             yield return new WaitForSeconds(typingSpeed);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)) {
            if (typingCoroutine !=null) {
                StopCoroutine(typingCoroutine);
                textBox.text = fullText;
            }
        }
    }
}
