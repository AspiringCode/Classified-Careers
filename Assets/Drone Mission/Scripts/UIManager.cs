using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI humanCounterText;
    public TextMeshProUGUI ResourceTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (humanCounterText != null)
        humanCounterText.text = $"Humans Found: {GlobalValues.totalHumansFound}\nRobots Found: {GlobalValues.totalRobotsFound}";
        if (ResourceTime != null)
        ResourceTime.text = $"Resources Left: {(int) GlobalValues.resources}";
    }
}
