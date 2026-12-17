using UnityEngine;
using StarterAssets;
using UnityEngine.UI;


public class MouseLock : MonoBehaviour
{
    public GameObject terminalPanel;
    public StarterAssetsInputs starterAssetsInputs;
    public MonoBehaviour droneMovementScript;
    public CountdownAndTimer CountdownAndTimer;
    public GameObject codingPanel;
    public GameObject notif;

    private bool terminalOpen = false;

    void Start()
    {
        CloseTerminal();
    }

    public void OpenTerminal()
    {   
        if (codingPanel != null)
        {
            codingPanel.SetActive(true);
            codingPanel.GetComponent<Image>().color = Color.white;
        }
        CountdownAndTimer.timerActive = false;
        terminalOpen = true;
        terminalPanel.SetActive(true);
        notif.gameObject.SetActive(true);

        starterAssetsInputs.cursorLocked = false;
        starterAssetsInputs.cursorInputForLook = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (droneMovementScript != null)
            droneMovementScript.enabled = false;
    }

    public void CloseTerminal()
    {
        if (codingPanel != null)
        {
            codingPanel.SetActive(false);
        }
        CountdownAndTimer.timerActive = true;
        terminalOpen = false;
        terminalPanel.SetActive(false);
        notif.gameObject.SetActive(false);

        starterAssetsInputs.cursorLocked = true;
        starterAssetsInputs.cursorInputForLook = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (droneMovementScript != null)
            droneMovementScript.enabled = true;
    }

    public void ToggleTerminal()
    {
        if (terminalOpen)
            CloseTerminal();
        else
            OpenTerminal();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ToggleTerminal();
        }
    }

}
