using UnityEngine;
using TMPro;

public class Config : MonoBehaviour
{
    public int resourceCost = 200;
    public int timeReward = 30;
    public TextMeshProUGUI time;
    public TextMeshProUGUI ResourceTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (time != null)
            time.text = $"Time per Mission: {GlobalValues.time} seconds.";
        if (ResourceTime != null)
            ResourceTime.text = $"Resources Left: {(int)GlobalValues.resources}";
    }
    public void OnButtonClicked()
    {
        if (GlobalValues.resources >= resourceCost)
        {
            GlobalValues.resources -= resourceCost;
            GlobalValues.time += timeReward;
            GlobalValues.timeHard += timeReward;
            Debug.Log($"Resources: {GlobalValues.resources}, Time: {GlobalValues.time}");
        }
        else
        {
            Debug.Log("Not enough resources!");
        }
    }

}
