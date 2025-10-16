using UnityEngine;
using UnityEngine.UI;

public class UVDebugger : MonoBehaviour
{
    [Header("拖入你的窗口")]
    public RawImage windowA;
    public RawImage windowB;

    [Header("调试信息")]
    public Text debugText;  // 可选：用于显示调试信息

    void Start()
    {
        Debug.Log("=== UV调试开始 ===");
        CheckCurrentUV();
        FixUV();
    }

    void CheckCurrentUV()
    {
        if (windowA)
        {
            Rect uvA = windowA.uvRect;
            Debug.Log($"窗口A当前UV: X={uvA.x:F3}, Y={uvA.y:F3}, W={uvA.width:F3}, H={uvA.height:F3}");

            if (uvA.width >= 0.9f && uvA.height >= 0.9f)
            {
                Debug.LogWarning("❌ 窗口A显示整张图片！UV尺寸过大");
            }
            else
            {
                Debug.Log("✅ 窗口A UV尺寸正常");
            }
        }

        if (windowB)
        {
            Rect uvB = windowB.uvRect;
            Debug.Log($"窗口B当前UV: X={uvB.x:F3}, Y={uvB.y:F3}, W={uvB.width:F3}, H={uvB.height:F3}");

            if (uvB.width >= 0.9f && uvB.height >= 0.9f)
            {
                Debug.LogWarning("❌ 窗口B显示整张图片！UV尺寸过大");
            }
            else
            {
                Debug.Log("✅ 窗口B UV尺寸正常");
            }
        }
    }

    void FixUV()
    {
        // 强制设置小的UV区域来验证效果
        if (windowA)
        {
            // 设置窗口A显示图片左上角的一小块
            windowA.uvRect = new Rect(0.1f, 0.7f, 0.2f, 0.2f);
            Debug.Log("🔧 已修正窗口A UV为左上角小块区域");
        }

        if (windowB)
        {
            // 设置窗口B显示图片右下角的一小块
            windowB.uvRect = new Rect(0.7f, 0.1f, 0.2f, 0.2f);
            Debug.Log("🔧 已修正窗口B UV为右下角小块区域");
        }
    }

    void Update()
    {
        // 实时调试：按键测试不同UV区域
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            TestUVRegion(0.0f, 0.8f, 0.2f, 0.2f, "左上角");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TestUVRegion(0.8f, 0.8f, 0.2f, 0.2f, "右上角");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            TestUVRegion(0.0f, 0.0f, 0.2f, 0.2f, "左下角");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            TestUVRegion(0.8f, 0.0f, 0.2f, 0.2f, "右下角");
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            TestUVRegion(0.4f, 0.4f, 0.2f, 0.2f, "中心");
        }

        // 重置为整张图片
        if (Input.GetKeyDown(KeyCode.R))
        {
            TestUVRegion(0.0f, 0.0f, 1.0f, 1.0f, "整张图片");
        }

        // 显示调试信息
        if (debugText && windowA)
        {
            Rect uv = windowA.uvRect;
            debugText.text = $"窗口A UV:\nX: {uv.x:F3}\nY: {uv.y:F3}\nW: {uv.width:F3}\nH: {uv.height:F3}\n\n按键测试:\n1-左上 2-右上\n3-左下 4-右下\n5-中心 R-重置";
        }
    }

    void TestUVRegion(float x, float y, float w, float h, string regionName)
    {
        if (windowA)
        {
            windowA.uvRect = new Rect(x, y, w, h);
            Debug.Log($" 窗口A设置为{regionName}区域: ({x:F1}, {y:F1}, {w:F1}, {h:F1})");
        }

        if (windowB)
        {
            windowB.uvRect = new Rect(x, y, w, h);
            Debug.Log($" 窗口B设置为{regionName}区域: ({x:F1}, {y:F1}, {w:F1}, {h:F1})");
        }
    }
}