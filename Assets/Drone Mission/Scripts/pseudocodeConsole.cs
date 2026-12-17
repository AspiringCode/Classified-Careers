using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class pseudocodeConsole : MonoBehaviour
{
    private const string HumanTag = "Human";
    private const string RobotTag = "Robot";

    private const string DefaultProgram =
        "on collision enter other:\n" +
        "    if other is Human:\n" +
        "        tag other as Found\n" +
        "        count Human\n" +
        "    else if other is Robot:\n" +
        "        tag other as Found\n" +
        "        count Robot";

    public TMP_InputField codeInput;
    public TextMeshProUGUI codeDisplay;
    public TextMeshProUGUI statusDisplay;
    public Button compileButton;
    public Button submitButton;
    public Color neutralStatusColor = Color.white;
    public Color successStatusColor = Color.green;
    public Color warningStatusColor = Color.yellow;
    public Color errorStatusColor = Color.red;
    public Detector detector;
    public TextMeshProUGUI errorText;
    public TextMeshProUGUI outdatedText;
    

    private static readonly HashSet<string> CompiledTargets = new HashSet<string>();

    public static bool DetectionProgramReady { get; private set; }
    public static bool LastCompileHadWarnings { get; private set; }
    public static string LastCompileMessage { get; private set; }

    void Awake()
    {
        DetectionProgramReady = false;
        LastCompileHadWarnings = false;
        LastCompileMessage = string.Empty;
        CompiledTargets.Clear();
    }

    void Start()
    {
        if (codeInput == null && codeDisplay != null && LooksLikePlaceholder(codeDisplay.text))
            codeDisplay.text = DefaultProgram;
    }

    public void CompileProgram()
    {
        GlobalValues.resources -= 100;
        CompileCurrentProgram(showSuccessMessage: true);
    }

    public void Compile()
    {
        CompileProgram();
    }

    public void SubmitAndRun()
    {
        if (!CompileCurrentProgram(showSuccessMessage: false))
            return;

        if (LastCompileHadWarnings)
            WriteStatus(LastCompileMessage, warningStatusColor);
        else
            WriteStatus("Commit + Push accepted. Detection scripts will handle scan behavior.", successStatusColor);
    }

    public void Submit()
    {
        SubmitAndRun();
    }

    public void ResetCompiledProgram()
    {
        DetectionProgramReady = false;
        LastCompileHadWarnings = false;
        LastCompileMessage = string.Empty;
        CompiledTargets.Clear();
        ApplyDetectorValidation(false, false, false, false, false);
        WriteStatus("Status: Compile to See Status.", neutralStatusColor);
    }

    private bool CompileCurrentProgram(bool showSuccessMessage)
    {
        string source = GetSourceCode();
        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();
        HashSet<string> targets = ParseTargets(source, errors, warnings);
        if (errorText != null)
        {
            if (errorText.text == "Compile to See Errors")
                errorText.text = "";
            else
                errorText.text += "\n Exit Terminal & Test Code";
            
            GlobalValues.outdatedText = true;
        }

        if (errors.Count > 0)
        {
            DetectionProgramReady = false;
            LastCompileHadWarnings = false;
            CompiledTargets.Clear();
            WriteStatus("Status: Compile Failed.", errorStatusColor);
            return false;
        }

        CompiledTargets.Clear();
        foreach (string target in targets)
            CompiledTargets.Add(target);

        DetectionProgramReady = true;
        LastCompileHadWarnings = warnings.Count > 0;

        string message = "Status: Compile Successful.";
        if (warnings.Count > 0)
            message = "Status: Compile Has Warnings. Run to check bugs.";

        LastCompileMessage = message;

        if (showSuccessMessage)
            WriteStatus(message, warnings.Count > 0 ? warningStatusColor : successStatusColor);

        return true;
    }

    private HashSet<string> ParseTargets(string source, List<string> errors, List<string> warnings)
    {
        HashSet<string> targets = new HashSet<string>();
        string normalized = Normalize(source);

        if (string.IsNullOrWhiteSpace(normalized))
        {
            ApplyDetectorValidation(false, false, false, false, false);
            errors.Add("Missing source code.");
            return targets;
        }

        bool hasScanCommand =
            ContainsAny(normalized, "ontriggerenter", "trigger", "collision", "collide", "collider", "scan", "detect", "sensor", "radius", "range");

        bool hasHumanTarget = ContainsAny(normalized, "human", "humans", "civilian", "civilians", "person", "people");
        bool hasRobotTarget = ContainsAny(normalized, "robot", "robots", "bot", "bots", "machine", "machines");
        bool hasAllTargets = ContainsAny(normalized, "all entities", "all targets", "entities", "targets", "friendly", "hostile");
        bool hasFoundTagCommand = ContainsAny(normalized, "found", "tag other", "other.tag", "set tag");
        bool hasCountCommand = ContainsAny(normalized, "count", "totalhumansfound", "totalrobotsfound", "increment", "++");

        if (hasAllTargets)
        {
            hasHumanTarget = true;
            hasRobotTarget = true;
        }

        ApplyDetectorValidation(hasScanCommand, hasHumanTarget, hasRobotTarget, hasFoundTagCommand, hasCountCommand);

        if (!hasScanCommand)
            errors.Add("Missing scan intent.");

        if (hasHumanTarget)
            targets.Add(HumanTag);

        if (hasRobotTarget)
            targets.Add(RobotTag);

        if (targets.Count == 0)
            errors.Add("Missing target.");

        if (!hasFoundTagCommand)
            warnings.Add("Missing Found tag command.");

        if (!hasCountCommand)
            warnings.Add("Missing count command.");

        return targets;
    }

    private void ApplyDetectorValidation(bool scanIntent, bool targetHuman, bool targetRobot, bool tagFound, bool countIndicator)
    {
        if (detector == null)
            detector = FindFirstObjectByType<Detector>(FindObjectsInactive.Include);

        if (detector == null)
            return;

        detector.scanIntent = scanIntent;
        detector.targetHuman = targetHuman;
        detector.targetRobot = targetRobot;
        detector.tagFound = tagFound;
        detector.countIndicator = countIndicator;
    }

    private string GetSourceCode()
    {
        if (codeInput != null)
            return codeInput.text;

        if (codeDisplay != null)
            return codeDisplay.text;

        return string.Empty;
    }

    private void WriteStatus(string message, Color color)
    {
        LastCompileMessage = message;

        if (statusDisplay != null)
        {
            statusDisplay.text = message;
            statusDisplay.color = color;
        }

        Debug.Log(message);
    }

    private static string Normalize(string text)
    {
        return text == null ? string.Empty : text.ToLowerInvariant();
    }

    private static bool ContainsAny(string text, params string[] terms)
    {
        foreach (string term in terms)
        {
            if (text.Contains(term))
                return true;
        }

        return false;
    }

    private static bool LooksLikePlaceholder(string text)
    {
        string normalized = Normalize(text);
        return normalized.Contains("sample code") || normalized.Contains("rah");
    }
}
