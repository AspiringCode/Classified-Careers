using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoPanelDismiss : MonoBehaviour
{
    public GameObject infoPanel;

    public void Dismiss()
    {
        infoPanel.SetActive(false);
    }
}
