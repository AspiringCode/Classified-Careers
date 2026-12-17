using UnityEngine;

public class InfiniteDownwardScroll : MonoBehaviour
{
    public RectTransform image1;
    public RectTransform image2;
    public float scrollSpeed = 100f;

    private float imageHeight;

    void Start()
    {
        if (image1 != null)
            imageHeight = image1.rect.height;
    }

    void Update()
    {
        float movement = scrollSpeed * Time.deltaTime;
        image1.anchoredPosition -= new Vector2(0, movement);
        image2.anchoredPosition -= new Vector2(0, movement);

        // If an image goes completely below the screen, move it back on top
        if (image1.anchoredPosition.y <= -imageHeight)
            image1.anchoredPosition += new Vector2(0, imageHeight * 2);

        if (image2.anchoredPosition.y <= -imageHeight)
            image2.anchoredPosition += new Vector2(0, imageHeight * 2);
    }
}
