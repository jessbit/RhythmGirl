#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// 简易地块生成器的编辑器
/// </summary>
[CustomEditor(typeof(BlockGenerator))]
public class BlockGeneratorEditor : Editor
{
    private BlockGenerator generator;

    void OnEnable()
    {
        generator = (BlockGenerator)target;
    }

    public override void OnInspectorGUI()
    {
        // 绘制默认Inspector
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("操作按钮", EditorStyles.boldLabel);

        // 检查预制体是否设置
        if (!generator.HasBlockPrefab)
        {
            EditorGUILayout.HelpBox("请先设置地块预制体！", MessageType.Warning);
        }

        EditorGUILayout.BeginHorizontal();

        // 生成按钮
        GUI.enabled = generator.HasBlockPrefab;
        if (GUILayout.Button("生成地块", GUILayout.Height(30)))
        {
            generator.GenerateBlocks();
        }
        // 删除按钮
        GUI.enabled = generator.GeneratedBlockCount > 0;
        if (GUILayout.Button("全部删除", GUILayout.Height(30)))
        {
            if (EditorUtility.DisplayDialog("确认删除", "确定要删除所有生成的地块吗？", "确定", "取消"))
            {
                generator.ClearBlocks();
            }
        }
        GUI.enabled = generator.GeneratedBlockCount > 0;
        if (GUILayout.Button("打印怪物信息", GUILayout.Height(30)))
        {
            generator.DebugMasterDic();
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // 状态信息
        EditorGUILayout.LabelField("状态信息", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"已生成地块数量: {generator.GeneratedBlockCount}");
        EditorGUILayout.LabelField($"每侧地块数量: {generator.BlocksPerSide}");
        EditorGUILayout.LabelField($"地块间距: {generator.BlockDistance:F2}");

        // 如果有修改，标记为脏
        if (GUI.changed)
        {
            EditorUtility.SetDirty(generator);
        }
    }
}
#endif