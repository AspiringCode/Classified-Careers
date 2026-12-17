using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using JetBrains.Annotations;

public class PanelManager : MonoBehaviour
{
    [Header("Main Panels")]
    public GameObject panelA;
    public GameObject panelB;

    [Header("Zoom Panels for A")]
    public List<GameObject> zoomPanelsA;

    [Header("Zoom Panels for B")]
    public List<GameObject> zoomPanelsB;

    [Header("UI Elements")]
    public GameObject undoZoomButton;

    [Header("Contextual UI Panels")]
    public GameObject parentMapUI;
    public GameObject childZoomUI;
    public GameObject postChildUI;

    private GameObject currentZoomPanel = null;
    private enum ParentPanel { None, A, B }
    private ParentPanel currentParent = ParentPanel.None;
    private int currentZoomIndex = -1;

    private bool childButtonPressed = false;

    void Start()
    {
        ShowPanelA();
    }

    // Left UI Button
    public void OnLeftButtonPressed()
    {
        if (currentZoomPanel == null)
        {
            if (currentParent == ParentPanel.B)
                ShowPanelA();
        }
        else
        {
            SwitchZoomSibling(-1);
        }
    }

    public void onOptionsPressed()
    {
        GlobalValues.options = true;
        SceneManager.LoadScene("Configuration");
        
    }

    public void onHelpPressed()
    {
        Debug.Log("Im Helping");
        GlobalValues.help = true;
        SceneManager.LoadScene("Controls");
        
    }
    // Right UI Button
    public void OnRightButtonPressed()
    {
        if (currentZoomPanel == null)
        {
            if (currentParent == ParentPanel.A)
                ShowPanelB();
        }
        else
        {
            SwitchZoomSibling(1);
        }
    }

    public void ShowPanelA()
    {
        panelA.SetActive(true);
        panelB.SetActive(false);
        DeactivateAllZoomPanels();

        currentZoomPanel = null;
        currentParent = ParentPanel.A;
        currentZoomIndex = -1;

        undoZoomButton.SetActive(false);
        parentMapUI.SetActive(true);
        childZoomUI.SetActive(false);
        postChildUI.SetActive(false);
    }

    public void ShowPanelB()
    {
        panelA.SetActive(false);
        panelB.SetActive(true);
        DeactivateAllZoomPanels();

        currentZoomPanel = null;
        currentParent = ParentPanel.B;
        currentZoomIndex = -1;

        undoZoomButton.SetActive(false);
        parentMapUI.SetActive(true);
        childZoomUI.SetActive(false);
        postChildUI.SetActive(false);
    }

    public void OpenZoomA(int index)
    {
        if (index >= 0 && index < zoomPanelsA.Count)
        {
            panelA.SetActive(false);
            DeactivateAllZoomPanels();

            currentZoomPanel = zoomPanelsA[index];
            currentZoomPanel.SetActive(true);
            currentParent = ParentPanel.A;
            currentZoomIndex = index;

            undoZoomButton.SetActive(true);
            parentMapUI.SetActive(false);
            childZoomUI.SetActive(!childButtonPressed);
            postChildUI.SetActive(childButtonPressed);
        }
    }

    public void OpenZoomB(int index)
    {
        if (index >= 0 && index < zoomPanelsB.Count)
        {
            panelB.SetActive(false);
            DeactivateAllZoomPanels();

            currentZoomPanel = zoomPanelsB[index];
            currentZoomPanel.SetActive(true);
            currentParent = ParentPanel.B;
            currentZoomIndex = index;

            undoZoomButton.SetActive(true);
            parentMapUI.SetActive(false);
            childZoomUI.SetActive(!childButtonPressed);
            postChildUI.SetActive(childButtonPressed);
        }
    }

    public void UndoZoom()
    {
        if (currentZoomPanel != null)
        {
            currentZoomPanel.SetActive(false);
            currentZoomPanel = null;
        }

        switch (currentParent)
        {
            case ParentPanel.A:
                panelA.SetActive(true);
                break;
            case ParentPanel.B:
                panelB.SetActive(true);
                break;
        }

        currentZoomIndex = -1;

        undoZoomButton.SetActive(false);
        parentMapUI.SetActive(true);
        childZoomUI.SetActive(false);
        postChildUI.SetActive(false);
    }

    private void SwitchZoomSibling(int direction)
    {
        List<GameObject> zoomList = (currentParent == ParentPanel.A) ? zoomPanelsA : zoomPanelsB;
        int newIndex = currentZoomIndex + direction;

        if (newIndex >= 0 && newIndex < zoomList.Count)
        {
            zoomList[currentZoomIndex].SetActive(false);
            currentZoomIndex = newIndex;
            currentZoomPanel = zoomList[currentZoomIndex];
            currentZoomPanel.SetActive(true);

            childZoomUI.SetActive(!childButtonPressed);
            postChildUI.SetActive(childButtonPressed);
        }
    }

    private void DeactivateAllZoomPanels()
    {
        foreach (var panel in zoomPanelsA) panel.SetActive(false);
        foreach (var panel in zoomPanelsB) panel.SetActive(false);
    }

    // Called when player presses the special child-panel button
    public void OnChildActionPressed()
    {
        childButtonPressed = true;

        childZoomUI.SetActive(false);
        postChildUI.SetActive(true);
    }
}
