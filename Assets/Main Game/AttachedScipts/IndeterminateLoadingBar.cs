using UnityEngine;
using UnityEngine.UI;

public class IndeterminateLoadingBar : MonoBehaviour
{
    public RectTransform movingBlock;
    public RectTransform barBackground;
    public float speed = 300f;

    private float startX=(float)-359;
    private float endX=(float) 337;
    private float blockWidth;
    private float startY = (float) -67.7;
    void Start()
    {
        blockWidth = movingBlock.rect.width;
        float barWidth = barBackground.rect.width;

        // Start position
        movingBlock.anchoredPosition = new Vector2(startX, startY);
    }

    void Update()
    {
        Vector2 pos = movingBlock.anchoredPosition;
        pos.x += speed * Time.deltaTime;

        if (pos.x > endX)
        {
            pos.x = startX;
        }

        movingBlock.anchoredPosition = pos;
    }
}
