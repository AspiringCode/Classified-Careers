using UnityEngine;
using TMPro;

public class CreditsScroller : MonoBehaviour
{
    public RectTransform creditsContainer;     // Assign in Inspector
    public float scrollSpeed = 50f;            // Units per second
    public float pauseBeforeScroll = 2f;       // Time in seconds before scrolling begins

    private float startTime;
    private bool startedScrolling = false;

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        // Wait for the pauseBeforeScroll duration
        if (!startedScrolling)
        {
            if (Time.time - startTime >= pauseBeforeScroll)
            {
                startedScrolling = true;
            }
            else return; // Don't scroll yet
        }

        // Scroll the credits container upward
        creditsContainer.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
    }
}
