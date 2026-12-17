using UnityEngine;

public class ClueProgressTracker : MonoBehaviour
{
    public static ClueProgressTracker Instance;

    public int totalCluesFound = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persist between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
