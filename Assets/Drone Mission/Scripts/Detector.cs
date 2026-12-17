using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Detector : MonoBehaviour
{
    public bool scanIntent = false;
    public bool targetHuman = false;
    public bool targetRobot = false;
    public bool tagFound = false;
    public bool countIndicator = false;
    public TextMeshProUGUI statusText;
    public GameObject canvasUpdate;
    public TextMeshProUGUI errorText;
    public float fadeTime = 3.0f;
    public float fadeInTime = 0.25f;
    public float visibleHoldTime = 1.5f;
    public float canvasMaxAlpha = 100f / 255f;
    public int maxOutputLines = 80;
    public TextMeshProUGUI notif;
    public GameObject notif2;
    public TextMeshProUGUI notif2Text;
    public TextMeshProUGUI scanTest;
    public TextMeshProUGUI entityTest;
    public TextMeshProUGUI tagTest;
    public TextMeshProUGUI countTest;
    public TextMeshProUGUI finalResult;
    public TextMeshProUGUI outdatedText;

    private bool allPassing = false;
    private Coroutine statusRoutine;
    private readonly HashSet<string> animatedMessages = new HashSet<string>();
    private readonly List<OutputEntry> outputLines = new List<OutputEntry>();
    private int notificationCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        RefreshValidationTests();

        if (!scanIntent)
        {
            ReportStatus("Does not scan anything!", Color.red);
            return;
        }

        if (!targetHuman || !targetRobot)
        {
            ReportStatus(GetMissingTargetMessage(), Color.red);
            return;
        }

        if (!tagFound || !countIndicator)
            ReportStatus(GetWarningMessage(), Color.yellow);
        else if (!allPassing)
        {
            allPassing = true;
            ReportStatus("Correct! Perform reconassaince \n before you lose connection!", Color.green);
        }

        if (other.CompareTag("Human"))
        {   
            if (targetHuman){
                if (tagFound){
                    other.tag = "Found";
                    Debug.Log($"Human found! Changed tag to 'Found' on {other.name}");
                }
                if (countIndicator){
                    GlobalValues.totalHumansFound++;
                }
            }
        }
        else if (other.CompareTag("Robot"))
        {   
            if (targetRobot){
                if (tagFound){
                    other.tag = "Found";
                    Debug.Log($"Robot found! Changed tag to 'Found' on {other.name}");
                }
                if (countIndicator){
                    GlobalValues.totalRobotsFound++;
                }
            }
        }
    }

    public void RefreshValidationTests()
    {
        bool entityTargetsPass = targetHuman && targetRobot;
        int passingTests = 0;

        if (scanIntent)
            passingTests++;

        if (targetHuman)
            passingTests++;

        if (targetRobot)
            passingTests++;

        if (tagFound)
            passingTests++;

        if (countIndicator)
            passingTests++;

        SetTestResult(scanTest, "Scan Test", scanIntent);
        SetTestResult(entityTest, "Scan What? Test", entityTargetsPass);
        SetTestResult(tagTest, "Update Tag Test", tagFound);
        SetTestResult(countTest, "Increment Value Test", countIndicator);
        SetFinalResult(passingTests, 5);
    }

    private void SetTestResult(TextMeshProUGUI text, string label, bool passed)
    {
        if (text == null)
            return;

        text.text = $"{label}: {(passed ? "PASS" : "FAIL")}";
        text.color = passed ? Color.green : Color.red;
    }

    private void SetFinalResult(int passingTests, int totalTests)
    {
        if (finalResult == null)
            return;

        finalResult.text = $"Final Result: {passingTests}/{totalTests}";

        if (passingTests <= 2)
            finalResult.color = Color.red;
        else if (passingTests <= 4)
            finalResult.color = Color.yellow;
        else
            finalResult.color = Color.green;
    }

    private string GetMissingTargetMessage()
    {
        string message = "No specified target";

        if (targetHuman && !targetRobot)
            message += " for Robot!";
        else if (!targetHuman && targetRobot)
            message += " for Human!";
        else if (!targetHuman && !targetRobot)
            message += " for Human and Robot!";

        return message;
    }

    private string GetWarningMessage()
    {
        outdatedText.gameObject.SetActive(false);
        GlobalValues.outdatedText = false;
        if (!tagFound && !countIndicator)
            return "Never turn anything to found!\nCounter does not update!";

        if (!tagFound)
            return "Never turn anything to found!";

        return "Counter does not update!";
    }

    private void ReportStatus(string message, Color color)
    {
        AppendOutput(message, color);

        if (animatedMessages.Contains(message))
            return;

        animatedMessages.Add(message);
        ShowStatus(message, color);
    }

    private void AppendOutput(string message, Color color)
    {
        notificationCount++;
        UpdateNotificationCounter();

        if (errorText == null)
            return;

        string colorHex = ColorUtility.ToHtmlStringRGB(color);

        if (outputLines.Count > 0 && outputLines[outputLines.Count - 1].Message == message)
        {
            OutputEntry latest = outputLines[outputLines.Count - 1];
            latest.Count++;
            latest.Time = Time.time;
            latest.ColorHex = colorHex;
            outputLines[outputLines.Count - 1] = latest;
        }
        else
        {
            outputLines.Add(new OutputEntry(message, colorHex, Time.time));
        }

        while (outputLines.Count > maxOutputLines)
            outputLines.RemoveAt(0);

        RefreshOutputText();
    }

    private void UpdateNotificationCounter()
    {
        string notificationText = notificationCount.ToString();

        if (notif != null)
            notif.text = notificationText;

        if (notif2 == null)
            return;

        notif2.SetActive(notificationCount > 0);

        if (notif2Text == null)
            notif2Text = notif2.GetComponentInChildren<TextMeshProUGUI>(true);

        if (notif2Text != null)
            notif2Text.text = notificationText;
    }

    private void RefreshOutputText()
    {
        List<string> lines = new List<string>();

        foreach (OutputEntry entry in outputLines)
            lines.Add(entry.Format());

        errorText.text = string.Join("\n", lines);
    }

    private void ShowStatus(string message, Color color)
    {
        if (statusRoutine != null)
            StopCoroutine(statusRoutine);

        statusRoutine = StartCoroutine(FadeStatus(message, color));
    }

    private IEnumerator FadeStatus(string message, Color textColor)
    {
        Image canvasImage = null;

        if (canvasUpdate != null)
        {
            canvasUpdate.SetActive(true);
            canvasImage = canvasUpdate.GetComponent<Image>();

            if (canvasImage != null)
                canvasImage.color = GetCanvasColor(canvasMaxAlpha);
        }

        if (statusText != null)
        {
            statusText.enabled = true;
            statusText.text = message;
            statusText.color = textColor;
        }

        float fadeInDuration = Mathf.Max(0.01f, fadeInTime);
        float fadeOutDuration = Mathf.Max(0.01f, fadeTime);
        Color clearTextColor = new Color(textColor.r, textColor.g, textColor.b, 0f);
        Color visibleCanvasColor = GetCanvasColor(canvasMaxAlpha);
        Color clearCanvasColor = GetCanvasColor(0f);

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            float fadeProgress = elapsed / fadeInDuration;

            if (statusText != null)
                statusText.color = Color.Lerp(clearTextColor, textColor, fadeProgress);

            if (canvasImage != null)
                canvasImage.color = Color.Lerp(clearCanvasColor, visibleCanvasColor, fadeProgress);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (statusText != null)
            statusText.color = textColor;

        if (canvasImage != null)
            canvasImage.color = visibleCanvasColor;

        yield return new WaitForSeconds(Mathf.Max(0f, visibleHoldTime));

        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            float fadeProgress = elapsed / fadeOutDuration;

            if (statusText != null)
                statusText.color = Color.Lerp(textColor, clearTextColor, fadeProgress);

            if (canvasImage != null)
                canvasImage.color = Color.Lerp(visibleCanvasColor, clearCanvasColor, fadeProgress);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (statusText != null)
        {
            statusText.text = "";
            statusText.enabled = false;
        }

        if (canvasUpdate != null)
            canvasUpdate.SetActive(false);

        statusRoutine = null;
    }

    private static Color GetCanvasColor(float alpha)
    {
        return new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
    }

    private struct OutputEntry
    {
        public string Message;
        public string ColorHex;
        public float Time;
        public int Count;

        public OutputEntry(string message, string colorHex, float time)
        {
            Message = message;
            ColorHex = colorHex;
            Time = time;
            Count = 1;
        }

        public string Format()
        {
            string repeatText = Count > 1 ? $" x{Count}" : "";
            return $"<color=#{ColorHex}>[{Time:0.0}s] {Message}{repeatText}</color>";
        }
    }
}
