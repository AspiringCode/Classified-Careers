using UnityEngine;

public class FollowMap : MonoBehaviour
{
    public RectTransform mapToFollow; // Set this in the Inspector

    private Vector2 initialOffset;
    private RectTransform buttonRect;

    void Start()
    {
        buttonRect = GetComponent<RectTransform>();
        initialOffset = buttonRect.anchoredPosition - mapToFollow.anchoredPosition;
    }

    void LateUpdate()
    {
        if (mapToFollow != null)
        {
            buttonRect.anchoredPosition = mapToFollow.anchoredPosition + initialOffset;
        }
    }
}
