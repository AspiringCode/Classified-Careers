using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ConfigManager : MonoBehaviour
{
    public string whatever;
    public void BackToMissionSelect() {
        SceneManager.LoadScene(whatever);
    }
}

