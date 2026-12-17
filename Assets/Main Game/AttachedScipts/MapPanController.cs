using UnityEngine;
using UnityEngine.EventSystems;

public class MapPanController : MonoBehaviour, IDragHandler
{
    public Vector2 minPosition; // Clamp limits for X and Y
    public Vector2 maxPosition;

    public float keyboardPanSpeed = 500f;

    private RectTransform rectTransform;
    private Vector2 inputMove = Vector2.zero;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        inputMove = new Vector2(
            Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? -1 :
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0,

            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? -1 :
            Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0
        );

        if (inputMove != Vector2.zero)
        {
            Pan(inputMove * keyboardPanSpeed * Time.deltaTime);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Pan(eventData.delta);
    }

    private void Pan(Vector2 delta)
    {
        Vector2 newPos = rectTransform.anchoredPosition + delta;
        newPos.x = Mathf.Clamp(newPos.x, minPosition.x, maxPosition.x);
        newPos.y = Mathf.Clamp(newPos.y, minPosition.y, maxPosition.y);
        rectTransform.anchoredPosition = newPos;
    }
}
