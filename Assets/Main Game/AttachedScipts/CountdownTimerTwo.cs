using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CountdownTimerTwo : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public Button startButton;
    public static int countdownSeconds = GlobalValues.time; // set in Inspector

    private float remainingTime;
    private bool timerActive = false;

    void Start()
    {
        remainingTime = countdownSeconds;
        UpdateTimerText();
        startButton.onClick.AddListener(StartTimer);
    }

    void Update()
    {
        if (timerActive)
        {
            remainingTime -= Time.deltaTime;
            GlobalValues.resources -= remainingTime / 20000;
            if (remainingTime <= 0)
            {
                remainingTime = 0;
                timerActive = false;
                TimerEnded();
            }
            UpdateTimerText();
        }
        if (GlobalValues.resources <= 0)
        {
            SceneManager.LoadScene("ResultsScene");
        }
    }

    void StartTimer()
    {
        timerActive = true;
    }

    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timerText.text = $"00:{minutes:00}:{seconds:00}";
    }

    void TimerEnded()
    {
        SceneManager.LoadScene("ResultsScene"); // replace with your actual scene name
    }
}
