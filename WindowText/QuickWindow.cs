using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class QuickWindow : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    public Image backgroundImage;
    public Image windowImage;

    private RectTransform rectTransform;
    private Canvas canvas;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        // 设置窗口为圆形
        windowImage.sprite = CreateCircleSprite();
    }

    void Update()
    {
        // 简单的遮罩效果：只在窗口区域显示背景
        Vector2 windowPos = rectTransform.anchoredPosition;

        // 这里是简化版，实际项目中需要用Shader实现
        if (backgroundImage.color == Color.black)
        {
            windowImage.color = Color.white;
        }
        else
        {
            windowImage.color = Color.clear;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }

    Sprite CreateCircleSprite()
    {
        // 创建一个简单的白色圆形
        Texture2D texture = new Texture2D(128, 128);
        Color[] pixels = new Color[128 * 128];

        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < 128; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(64, 64));
                if (distance <= 60)
                {
                    pixels[y * 128 + x] = Color.white;
                }
                else
                {
                    pixels[y * 128 + x] = Color.clear;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
    }
}