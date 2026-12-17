using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class ShowButtonAfterDelay : MonoBehaviour
{
    public GameObject buttons; // Assign the entire button GameObject in the Inspector
    private Button buttonComponent; // Store the Button component
    private bool isActive = false;
    public string thing;
    void Start()
    {
        buttons.SetActive(false); // Hide the button initially
        buttonComponent = buttons.GetComponent<Button>(); // Get the Button component
        StartCoroutine(ShowButtonAfterTime(0f)); // Start the coroutine
    }

    IEnumerator ShowButtonAfterTime(float delay)
    {
        yield return new WaitForSeconds(delay);
        buttons.SetActive(true); // Show the button
        isActive = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (isActive && buttonComponent != null)
            {
                buttonComponent.onClick.Invoke(); // Correctly invoking the button click
            }
        }
    }

    public void nextScene()
    {
        Debug.Log("Woohoo");
        SceneManager.LoadScene(thing); 
    }
}
