using UnityEngine;
using UnityEngine.UI;

public class ProgressButton : MonoBehaviour
{
    public int sentenceIndex;
    public SentenceTracker sentenceTracker;
    public GameObject infoPanelToShow;
    public GameObject iconToEnableAfterPress;

    private bool hasBeenPressed = false;

    void Start()
    {
        // Make sure the icon starts disabled
        if (iconToEnableAfterPress != null)
            iconToEnableAfterPress.SetActive(false);
    }

    public void OnClick()
    {
        if (hasBeenPressed) return;

        hasBeenPressed = true;

        // Update sentence progress
        if (sentenceTracker != null)
            sentenceTracker.RegisterProgress(sentenceIndex);

        // Show info panel
        if (infoPanelToShow != null)
            infoPanelToShow.SetActive(true);

        // Enable the icon
        if (iconToEnableAfterPress != null)
            iconToEnableAfterPress.SetActive(true);
    }
}
