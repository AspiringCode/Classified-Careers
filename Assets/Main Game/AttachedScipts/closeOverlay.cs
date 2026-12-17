using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionOverlayController : MonoBehaviour
{
    public TextMeshProUGUI display;
    [Header("Overlay Control")]
    public GameObject overlayPanel;

    [Header("Scene To Load")]
    public string sceneToLoad;

    [Header("Config")]
    public string config;

    // Call this from the Launch Button
    public void LaunchMission()
    {
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("Scene name not set for mission launch.");
        }
    }

    public void Configuration()
    {
        if (!string.IsNullOrEmpty(config))
        {
            SceneManager.LoadScene(config);
        }
        else
        {
            Debug.LogWarning("Scene name not set for mission launch.");
        }
    }

    // Call this from the Close Button
    public void CloseOverlay()
    {
        display.rectTransform.anchoredPosition = new Vector2(142, display.rectTransform.anchoredPosition.y);
        if (overlayPanel != null)
            overlayPanel.SetActive(false);
    }
}
