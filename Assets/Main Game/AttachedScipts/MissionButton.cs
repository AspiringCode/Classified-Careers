using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class MissionButton : MonoBehaviour
{
    public int missionID; // 1 to 5
    public GameObject overlayPanel;
    public TextMeshProUGUI display;
    void Start()
    {
        
        bool isUnlocked = missionID == 1 || missionID == 2 || PlayerPrefs.GetInt("Mission" + (missionID - 1) + "_Completed", 0) == 1;
        GetComponent<UnityEngine.UI.Button>().interactable = isUnlocked;
    }

    public void OnClick()
    {
        if (overlayPanel != null)
        {
            display.rectTransform.anchoredPosition = new Vector2(-1370f, display.rectTransform.anchoredPosition.y);
            overlayPanel.SetActive(true);
            Debug.Log("Hello");
        }
        else
        {
            Debug.LogWarning("Overlay panel not assigned for MissionButton " + missionID);
        }
    }
}
