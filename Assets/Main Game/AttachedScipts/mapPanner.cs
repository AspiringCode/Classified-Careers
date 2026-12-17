using UnityEngine;

public class MapPanner : MonoBehaviour
{
    public RectTransform map;
    public RectTransform viewport;

    public float dragDeceleration = 5f;
    public float keyPanSpeed = 800f;
    public float keyDeceleration = 10f;
    public float maxFlickSpeed = 2000f;

    private Vector2 velocity;
    private Vector2 keyVelocity;
    private Vector2 lastMousePosition;
    private bool isDragging;

    void Update()
    {
        HandleMouseDrag();
        HandleKeyboardInput();

        Vector2 totalVelocity = velocity + keyVelocity;

        if (!isDragging || keyVelocity != Vector2.zero)
        {
            if (totalVelocity.magnitude > 1f)
            {
                map.anchoredPosition = ClampToBounds(map.anchoredPosition + totalVelocity * Time.deltaTime);
                velocity = Vector2.Lerp(velocity, Vector2.zero, dragDeceleration * Time.deltaTime);
                keyVelocity = Vector2.Lerp(keyVelocity, Vector2.zero, keyDeceleration * Time.deltaTime);
            }
        }
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
            velocity = Vector2.zero;
            isDragging = true;
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 mouseDelta = (Vector2)Input.mousePosition - lastMousePosition;
            map.anchoredPosition = ClampToBounds(map.anchoredPosition + mouseDelta);
            velocity = Vector2.ClampMagnitude(mouseDelta / Time.deltaTime, maxFlickSpeed);
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void HandleKeyboardInput()
    {
        Vector2 input = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (input != Vector2.zero)
        {
            keyVelocity = input.normalized * -1 * keyPanSpeed;
        }
    }

    Vector2 ClampToBounds(Vector2 position)
    {
        Vector2 min = viewport.rect.min - map.rect.min;
        Vector2 max = viewport.rect.max - map.rect.max;

        float clampedX = Mathf.Clamp(position.x, max.x, min.x);
        float clampedY = Mathf.Clamp(position.y, max.y, min.y);

        return new Vector2(clampedX, clampedY);
    }
}
