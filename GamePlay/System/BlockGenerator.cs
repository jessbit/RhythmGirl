using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 简易地块生成器 - 沿X轴生成地块并保持持久化
/// </summary>
public class BlockGenerator : MonoBehaviour
{
    [Header("怪物生成设置")]
    [Tooltip("相对路径: Assets/Resources/Txt/ ")]
    [SerializeField] private TextAsset _masterOrdinaltxt;
    [SerializeField] public List<int> _masterOrdinalList = new List<int>();
    private Dictionary<int,Vector3> masterPosDic = new Dictionary<int, Vector3>();
    [Header("生成设置")]
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private GameObject blockAnchorPoint;// 锚点
    [SerializeField] private float distance = 2.0f;
    [SerializeField] private int blocksForwardSide = 5;
    [SerializeField] private int blockbackwardSide = 5;

    [Header("调试信息")]
    [SerializeField] private List<GameObject> generatedBlocks = new List<GameObject>();

    private Transform parentTransform;

    public void Start()
    {
        _masterOrdinalList = SetOrdinalList(_masterOrdinaltxt.text);

        // 步骤2：生成地块
        GenerateBlocks();
        // GenerateBlocks();
    }
    //针对文本的配置解析
    private List<int> SetOrdinalList(string fileName)
    {
        List<int> ordinalList = new List<int>();

        if (fileName == null)
        {
            Debug.LogError($"配置文件未找到: {fileName}");
            return ordinalList;
        }

        string[] values = fileName.Split(',');

        foreach (string value in values)
        {
            if (int.TryParse(value.Trim(), out int positionIndex))
            {
                ordinalList.Add(positionIndex);
            }
        }
        Debug.Log($"从 {fileName} 加载了 {ordinalList.Count} 个怪物位置");
        return ordinalList;
    }
    /// <summary>
    /// 生成地块
    /// </summary>
    public void GenerateBlocks()
    {
        if (blockPrefab == null)
        {
            Debug.LogError("请先设置地块预制体！");
            return;
        }

        // 清理之前生成的地块
        ClearBlocks();

        // 设置父对象
        SetupParentObject();

        // 基础位置为当前物体位置
        Vector3 basePosition = blockAnchorPoint.transform.position;

        Debug.Log($"开始生成地块，基础位置: {basePosition}");

        // 生成X轴正方向的地块
        int masterPointer = 0;
        // 预先获取列表长度避免重复计算
        int masterListCount = _masterOrdinalList.Count;

        // 生成X轴正方向的地块
        for (int i = 1; i <= blocksForwardSide; i++)
        {
            Vector3 position = basePosition + Vector3.right * (distance * i);
            CreateBlock(position, i);
            if (masterPointer >= masterListCount) continue;
            if (i == _masterOrdinalList[masterPointer])
            {
                masterPosDic[i] = position;
                masterPointer++;
            }
        }

        // 生成X轴负方向的地块
        for (int i = 1; i <= blockbackwardSide; i++)
        {
            Vector3 position = basePosition + Vector3.left * (distance * i);
            CreateBlock(position, -i);
        }

#if UNITY_EDITOR
        // 标记场景为脏，确保更改被保存
        if (!Application.isPlaying)
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        }
#endif

        Debug.Log($"生成完成，共生成 {generatedBlocks.Count} 个地块");
    }

    /// <summary>
    /// 创建单个地块
    /// </summary>
    private GameObject CreateBlock(Vector3 position, int index)
    {
        GameObject newBlock;

#if UNITY_EDITOR
        // 在编辑器模式下使用PrefabUtility来确保持久化
        if (!Application.isPlaying)
        {
            newBlock = PrefabUtility.InstantiatePrefab(blockPrefab) as GameObject;
        }
        else
        {
            newBlock = Instantiate(blockPrefab);
        }
#else
            newBlock = Instantiate(blockPrefab);
#endif

        if (newBlock != null)
        {
            // 设置位置和父对象
            newBlock.transform.position = position;
            newBlock.transform.SetParent(parentTransform);

            // 设置名称
            newBlock.name = $"Block_{index}";

            // 添加到列表
            generatedBlocks.Add(newBlock);
        }

        return newBlock;
    }

    /// <summary>
    /// 设置父对象
    /// </summary>
    private void SetupParentObject()
    {
        GameObject parentObj = GameObject.Find("Generated Blocks");
        if (parentObj == null)
        {
            parentObj = new GameObject("Generated Blocks");
        }

        parentTransform = parentObj.transform;
    }

    /// <summary>
    /// 清理生成的地块
    /// </summary>
    public void ClearBlocks()
    {
        for (int i = generatedBlocks.Count - 1; i >= 0; i--)
        {
            if (generatedBlocks[i] != null)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    DestroyImmediate(generatedBlocks[i]);
                }
                else
                {
                    Destroy(generatedBlocks[i]);
                }
#else
                    Destroy(generatedBlocks[i]);
#endif
            }
        }

        generatedBlocks.Clear();

        // 清理空的父对象
        if (parentTransform != null && parentTransform.childCount == 0)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                DestroyImmediate(parentTransform.gameObject);
            }
            else
            {
                Destroy(parentTransform.gameObject);
            }
#else
                Destroy(parentTransform.gameObject);
#endif
            parentTransform = null;
        }

#if UNITY_EDITOR
        // 标记场景为脏
        if (!Application.isPlaying)
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        }
#endif

        Debug.Log("已清理所有生成的地块");
    }

    public void DebugMasterDic()
    { 
        foreach(var item in masterPosDic)
        {
            Debug.Log($"{item.Key} : {item.Value}");
        }
    }

    // 属性访问器
    public int GeneratedBlockCount => generatedBlocks.Count;
    public List<GameObject> GeneratedBlocks => new List<GameObject>(generatedBlocks);
    public bool HasBlockPrefab => blockPrefab != null;
    public float BlockDistance => distance;
    public int BlocksPerSide => blocksForwardSide;

}