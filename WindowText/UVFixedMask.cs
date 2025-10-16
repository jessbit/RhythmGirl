using UnityEngine;
using UnityEngine.UI;

public class UVFixedMask : MonoBehaviour
{
    [Header("拖入组件")]
    public RawImage backgroundA;     // 全屏背景A
    public RawImage backgroundB;     // 全屏背景B
    public Image blackCover;         // 黑色遮罩
    public RawImage windowA;         // 窗口A
    public RawImage windowB;         // 窗口B

    [Header("窗口设置")]
    public Vector2 windowAPos = new Vector2(-200, 0);
    public Vector2 windowBPos = new Vector2(200, 0);
    public Vector2 windowSize = new Vector2(150, 150);

    void Start()
    {
        SetupSystem();
    }

    void SetupSystem()
    {
        // 设置背景纹理
        if (windowA && backgroundA) windowA.texture = backgroundA.texture;
        if (windowB && backgroundB) windowB.texture = backgroundB.texture;

        // 设置黑色遮罩
        if (blackCover) blackCover.color = Color.black;

        // 关键：设置正确的UV坐标
        SetCorrectUV(windowA, windowAPos);
        SetCorrectUV(windowB, windowBPos);

        Debug.Log("UV修正完成");
    }

    void SetCorrectUV(RawImage window, Vector2 windowPosition)
    {
        if (window == null) return;

        // 获取屏幕尺寸（假设1920x1080）
        float screenWidth = 1920f;
        float screenHeight = 1080f;

        // 计算窗口中心在屏幕中的位置（从Canvas坐标转换）
        float centerX = (windowPosition.x + screenWidth / 2) / screenWidth;
        float centerY = (windowPosition.y + screenHeight / 2) / screenHeight;

        // 计算窗口在UV坐标中的大小
        float uvWidth = windowSize.x / screenWidth;
        float uvHeight = windowSize.y / screenHeight;

        // 计算UV矩形的左下角位置
        float uvX = centerX - uvWidth / 2;
        float uvY = centerY - uvHeight / 2;

        // 设置UV矩形
        window.uvRect = new Rect(uvX, uvY, uvWidth, uvHeight);

        Debug.Log($"窗口UV: X={uvX:F3}, Y={uvY:F3}, W={uvWidth:F3}, H={uvHeight:F3}");
    }

    // 移动窗口A
    public void MoveWindowA(Vector2 newPos)
    {
        windowAPos = newPos;
        if (windowA)
        {
            windowA.GetComponent<RectTransform>().anchoredPosition = newPos;
            SetCorrectUV(windowA, newPos);
        }
    }

    // 移动窗口B
    public void MoveWindowB(Vector2 newPos)
    {
        windowBPos = newPos;
        if (windowB)
        {
            windowB.GetComponent<RectTransform>().anchoredPosition = newPos;
            SetCorrectUV(windowB, newPos);
        }
    }
}