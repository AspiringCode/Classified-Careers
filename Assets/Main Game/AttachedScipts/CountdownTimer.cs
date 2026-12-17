using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;


public class CountdownAndTimer : MonoBehaviour
{
    [Header("Pre-Timer Countdown")]
    public TextMeshProUGUI preCountdownText;
    public int preCountdownSeconds = 5;

    [Header("Main Timer")]
    public TextMeshProUGUI timerText;
    public bool isHard = false;
    public static int countdownSeconds = GlobalValues.time;
    

    private float remainingTime;
    public bool timerActive = false;

    public string newScene;

    void Start()
    {
        if(isHard) {
        countdownSeconds = GlobalValues.timeHard;
        }
        remainingTime = countdownSeconds;
        UpdateTimerText();
        StartCoroutine(PreCountdown());
    }

    private System.Collections.IEnumerator PreCountdown()
    {
        int timeLeft = preCountdownSeconds;

        while (timeLeft > 0)
        {
            if (preCountdownText != null)
                preCountdownText.text = $"Starting in {timeLeft}";
            yield return new WaitForSeconds(1f);
            timeLeft--;
        }

        if (preCountdownText != null)
            preCountdownText.text = "";

        StartTimer();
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
        SceneManager.LoadScene(newScene);
    }
}
