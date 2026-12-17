using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonActivatorManager : MonoBehaviour
{
    [Header("Button that will trigger activation")]
    public GameObject triggerButtonObject;

    [Header("Buttons or GameObjects to activate")]
    public List<GameObject> buttonsToActivate;

    [Header("Only trigger once")]
    public bool onlyOnce = true;

    private bool hasTriggered = false;
    private Button triggerButton;
    private bool listenerAttached = false;

    void Update()
    {
        if (hasTriggered || listenerAttached) return;

        if (triggerButtonObject != null && triggerButtonObject.activeInHierarchy)
        {
            triggerButton = triggerButtonObject.GetComponent<Button>();
            if (triggerButton != null)
            {
                triggerButton.onClick.AddListener(OnTriggerClick);
                listenerAttached = true;
            }
        }
    }

    void OnTriggerClick()
    {
        if (onlyOnce && hasTriggered) return;

        foreach (GameObject obj in buttonsToActivate)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        hasTriggered = true;
    }
}
