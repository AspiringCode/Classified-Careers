using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PostTimerResultDisplay : MonoBehaviour
{
    public GameObject panel2Clues;
    public GameObject panel5Clues;
    public GameObject panel8Clues;

    public TextMeshProUGUI lockText2;
    public TextMeshProUGUI lockText5;
    public TextMeshProUGUI lockText8;

    public Button panel2Button;
    public Button panel5Button;
    public Button panel8Button;

    public string sceneAfterPanel2;
    public string sceneAfterPanel5;
    public string sceneAfterPanel8;

    void Start()
    {
        int found = ClueProgressTracker.Instance.totalCluesFound;
        

        SetupPanel(found, 2, panel2Clues, lockText2, panel2Button, sceneAfterPanel2);
        SetupPanel(found, 5, panel5Clues, lockText5, panel5Button, sceneAfterPanel5);
        SetupPanel(found, 8, panel8Clues, lockText8, panel8Button, sceneAfterPanel8);
    }

    void SetupPanel(int found, int required, GameObject panel, TextMeshProUGUI lockText, Button button, string sceneName)
    {
        bool unlocked = found >= required;

        panel.SetActive(unlocked);
        lockText.gameObject.SetActive(!unlocked);


            // button.onClick.RemoveAllListeners(); // safety
            // button.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
    }

    public void DecisionScene(string sceneNamePlease) {
        SceneManager.LoadScene(sceneNamePlease);
    }
}
