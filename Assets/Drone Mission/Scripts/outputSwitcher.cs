using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class outputSwitcher : MonoBehaviour
{
    private static readonly Color32 ActiveButtonColor = new Color32(0x16, 0x16, 0x1C, 0xFF);
    private static readonly Color32 InactiveButtonColor = new Color32(0x69, 0x69, 0x69, 0xFF);

    public TextMeshProUGUI consoleTitle;
    public TextMeshProUGUI errorText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI codeDisplay;
    public TMP_InputField codeInput;
    public Button compileButton;
    public Button submitButton;
    public Button resetButton;
    public Button consoleButton;
    public Button outputButton;
    public TextMeshProUGUI notif;
    public GameObject notif2;
    public TextMeshProUGUI scanTest;
    public TextMeshProUGUI entityTest;
    public TextMeshProUGUI tagTest;
    public TextMeshProUGUI countTest;
    public TextMeshProUGUI finalResult;
    public Button unitTestButton;
    public TextMeshProUGUI outdatedText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetButtonColor(consoleButton, ActiveButtonColor);
        SetButtonColor(outputButton, InactiveButtonColor);
        SetButtonColor(unitTestButton, InactiveButtonColor);
        errorText.gameObject.SetActive(false);
        scanTest.gameObject.SetActive(false);
        entityTest.gameObject.SetActive(false);
        tagTest.gameObject.SetActive(false);
        countTest.gameObject.SetActive(false);
        finalResult.gameObject.SetActive(false);
        outdatedText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchToConsole()
    {
        consoleTitle.text = "Terminal:";
        errorText.gameObject.SetActive(false);
        statusText.gameObject.SetActive(true);
        codeDisplay.gameObject.SetActive(true);
        codeInput.gameObject.SetActive(true);
        compileButton.gameObject.SetActive(true);
        submitButton.gameObject.SetActive(true);
        resetButton.gameObject.SetActive(true);
        scanTest.gameObject.SetActive(false);
        entityTest.gameObject.SetActive(false);
        tagTest.gameObject.SetActive(false);
        countTest.gameObject.SetActive(false);
        finalResult.gameObject.SetActive(false);
        outdatedText.gameObject.SetActive(false);
        SetButtonColor(consoleButton, ActiveButtonColor);
        SetButtonColor(outputButton, InactiveButtonColor);
        SetButtonColor(unitTestButton, InactiveButtonColor);
    }

    public void SwitchToOutput()
    {
        consoleTitle.text = "Output Window:";
        errorText.gameObject.SetActive(true);
        statusText.gameObject.SetActive(false);
        codeDisplay.gameObject.SetActive(false);
        codeInput.gameObject.SetActive(false);
        compileButton.gameObject.SetActive(false);
        submitButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);
        scanTest.gameObject.SetActive(false);
        entityTest.gameObject.SetActive(false);
        tagTest.gameObject.SetActive(false);
        countTest.gameObject.SetActive(false);
        finalResult.gameObject.SetActive(false);
        outdatedText.gameObject.SetActive(false);
        SetButtonColor(consoleButton, InactiveButtonColor);
        SetButtonColor(outputButton, ActiveButtonColor);
        SetButtonColor(unitTestButton, InactiveButtonColor);
        notif.text = "0";
        
        TextMeshProUGUI notif2Text = notif2.GetComponentInChildren<TextMeshProUGUI>(true);
        if (notif2Text != null)
            notif2Text.text = "0";
        notif2.SetActive(false);
    }

    public void SwitchToUnitTest()
    {
        consoleTitle.text = "Unit Test Results:";
        errorText.gameObject.SetActive(false);
        statusText.gameObject.SetActive(false);
        codeDisplay.gameObject.SetActive(false);
        codeInput.gameObject.SetActive(false);
        compileButton.gameObject.SetActive(false);
        submitButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);
        scanTest.gameObject.SetActive(true);
        entityTest.gameObject.SetActive(true);
        tagTest.gameObject.SetActive(true);
        countTest.gameObject.SetActive(true);
        finalResult.gameObject.SetActive(true);
        outdatedText.gameObject.SetActive(GlobalValues.outdatedText);
        SetButtonColor(consoleButton, InactiveButtonColor);
        SetButtonColor(outputButton, InactiveButtonColor);
        SetButtonColor(unitTestButton, ActiveButtonColor);
        notif.text = "0";
    }

    private void SetButtonColor(Button button, Color color)
    {
        if (button != null && button.targetGraphic != null)
            button.targetGraphic.color = color;
    }
}
