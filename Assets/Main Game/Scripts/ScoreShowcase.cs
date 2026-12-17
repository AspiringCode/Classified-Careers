using TMPro;
using UnityEngine;

public class ScoreShowcase: MonoBehaviour
{
    public TextMeshProUGUI display;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (display != null)
            display.text = $"Spy Morality: {GlobalValues.morality}\nSpy Loyalty {GlobalValues.corporate_royalty}\nResources: {(int)GlobalValues.resources}";
        
    }
}
