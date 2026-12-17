using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SlideImageDown : MonoBehaviour
{
    public float moveDistance = 100f; // Distance to move down
    public float moveDuration = 2f;   // Time in seconds to complete the move
    public float delayBeforeMove = 2f; // Time to wait before starting movement

    private RectTransform rectTransform;
    private Vector2 startPos;
    private Vector2 targetPos;
    private float elapsedTime = 0f;
    private bool isMoving = true;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
        targetPos = new Vector2(startPos.x, startPos.y - moveDistance);
    }

    void Update()
    {
        if (isMoving)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / moveDuration);
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);

            if (t >= 1f)
            {
                isMoving = false;
            }
        }
    }
}
