using UnityEngine;
using TMPro;

public class CountdownPanelSwitcher : MonoBehaviour
{
    public GameObject panelToDisable;
    public GameObject panelToEnable;
    public TextMeshProUGUI countdownText;
    public GameObject collisionTrue;

    public int countdownSeconds = 5;

    void Start()
    {
        if (countdownText != null){
        StartCoroutine(CountdownAndSwitch());
        }
        else if (collisionTrue != null){
            collisionTrue.SetActive(false);
        }
    }

    private System.Collections.IEnumerator CountdownAndSwitch()
    {
        int timeLeft = countdownSeconds;

        while (timeLeft > 0)
        {
            if (countdownText != null)
                countdownText.text = $"Starting in {timeLeft}";

            yield return new WaitForSeconds(1f);
            timeLeft--;
        }

        if (countdownText != null)
            countdownText.text = "";

        if (panelToDisable != null)
            panelToDisable.SetActive(false);

        if (panelToEnable != null)
            panelToEnable.SetActive(true);
    }

    private void CollisionTrue()
    {
    if (collisionTrue.activeSelf){
        panelToEnable.SetActive(true);
    }
    else {
        panelToDisable.SetActive(false);
    }
    }
}
