using UnityEngine;
using UnityEngine.UI;

public class SimpleWindowMask : MonoBehaviour
{
    [Header("拖入你的背景图片")]
    public Texture2D backgroundA;
    public Texture2D backgroundB;

    [Header("拖入UI组件")]
    public RawImage bgDisplayA;
    public RawImage bgDisplayB;
    public Image blackCover;
    public RawImage windowA;
    public RawImage windowB;

    void Start()
    {
        Setup();
    }

    void Setup()
    {
        // 设置背景图片
        if (bgDisplayA && backgroundA) bgDisplayA.texture = backgroundA;
        if (bgDisplayB && backgroundB) bgDisplayB.texture = backgroundB;

        // 设置黑色遮罩
        if (blackCover) blackCover.color = Color.black;

        // 设置窗口显示对应背景
        if (windowA && backgroundA) windowA.texture = backgroundA;
        if (windowB && backgroundB) windowB.texture = backgroundB;

        Debug.Log("双背景遮罩设置完成");
    }
}