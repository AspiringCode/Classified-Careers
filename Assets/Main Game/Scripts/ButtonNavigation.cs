using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonNavigation : MonoBehaviour
{
    [System.Serializable]
    public class ButtonData
    {
        public Button button;
        public Sprite normalSprite;
        public Sprite highlightedSprite;
    }

    public ButtonData[] buttons; // Assign each button & its sprites in the Inspector

    private int selectedIndex = 0; // Tracks the currently selected button

    void Start()
    {
        UpdateButtonSprites();
        Debug.Log("Make sure stuffs working");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex = (selectedIndex + 1) % buttons.Length;
            UpdateButtonSprites();
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex = (selectedIndex - 1 + buttons.Length) % buttons.Length;
            UpdateButtonSprites();
        }
        else if (Input.GetKeyDown(KeyCode.Return)) // Press Enter to activate button
        {
            buttons[selectedIndex].button.onClick.Invoke();
        }
    }

    void UpdateButtonSprites()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Image buttonImage = buttons[i].button.GetComponent<Image>();
            buttonImage.sprite = (i == selectedIndex) ? buttons[i].highlightedSprite : buttons[i].normalSprite;
        }
    }

    // Assign these functions to buttons in the Inspector or dynamically
    public void PlayGame()
    {
        Debug.Log("Play Game!");
        SceneManager.LoadScene("Introduction"); // Uncomment to load a scene
    }

    public void OpenOptions()
    {
        Debug.Log("Open Options!");
        SceneManager.LoadScene("Controls");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
