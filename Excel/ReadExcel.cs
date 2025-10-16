using UnityEngine;
using OfficeOpenXml;
using System.IO;
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ReadExcel : MonoBehaviour
{
    [Tooltip("相对于 StreamingAssets 文件夹的 Excel 文件路径")]
    public string excelFilePath = "Excel/ConfigExcel.xlsx";

    [ContextMenu("从 Excel 生成关卡配置")]
    public void GenerateConfigsFromExcel()
    {
        string fullPath = Path.Combine(Application.streamingAssetsPath, excelFilePath);
        var fileInfo = new FileInfo(fullPath);

        if (!fileInfo.Exists)
        {
            Debug.LogError($"Excel 文件未找到，请检查路径：{fullPath}");
            return;
        }

        try
        {
            using (var package = new ExcelPackage(fileInfo))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    Debug.LogError("Excel 文件中没有找到任何工作表。");
                    return;
                }

                ExcelWorksheet worksheet = package.Workbook.Worksheets[1]; // 读取第一个工作表
                ReadConfigData(worksheet);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"读取 Excel 文件失败: {ex.Message}\n{ex.StackTrace}");
        }
    }

    private void ReadConfigData(ExcelWorksheet sheet)
    {
#if UNITY_EDITOR
        if (sheet.Dimension == null)
        {
            Debug.LogWarning("工作表为空，已跳过处理。");
            return;
        }

        int configIndex = 0;
        string folderPath = "Assets/Resources/LevelSO/Block";

        // 确保目标文件夹存在
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Resources/LevelSO"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "LevelSO");
        }
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets/Resources/LevelSO", "Block");
        }

        // 以3行为步长遍历，每次处理一个“标题行”+“数据行”的组合
        for (int row = 2; row <= sheet.Dimension.End.Row; row += 3)
        {
            // 检查数据行的第一列是否为结束标记 "end"
            if (sheet.Cells[row, 1].Text.Trim().Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            // 确保标题行在表格范围内
            int headerRow = row - 1;
            if (headerRow < 1)
            {
                break;
            }

            string assetPath = $"{folderPath}/ConfigData_{configIndex}.asset";
            ConfigData configData = AssetDatabase.LoadAssetAtPath<ConfigData>(assetPath);

            if (configData == null)
            {
                configData = ScriptableObject.CreateInstance<ConfigData>();
                AssetDatabase.CreateAsset(configData, assetPath);
            }

            configData.dataGroups.Clear();

            // 遍历所有列，查找有效的敌人数据对
            for (int col = 1; col <= sheet.Dimension.End.Column; col++)
            {
                string enemyTypeIdentifier = sheet.Cells[headerRow, col].Text?.Trim();
                string blockIndexStr = sheet.Cells[row, col].Text?.Trim();

                // 只有当敌人类型和块索引都不为空时，才视为有效数据
                if (!string.IsNullOrEmpty(enemyTypeIdentifier) && !string.IsNullOrEmpty(blockIndexStr))
                {
                    if (TryParseEnemyType(enemyTypeIdentifier, out EnemyType enemyType) && int.TryParse(blockIndexStr, out int blockIndex))
                    {
                        configData.dataGroups.Add(new EnemySpawn(enemyType, blockIndex));
                    }
                    else
                    {
                        Debug.LogWarning($"无法解析数据，位于第 {row} 行, 第 {col} 列. 类型: '{enemyTypeIdentifier}', 索引: '{blockIndexStr}'. 已跳过。");
                    }
                }
            }

            EditorUtility.SetDirty(configData);
            configIndex++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"成功创建/更新了 {configIndex} 个 ConfigData 资源。");
#else
        Debug.LogWarning("此功能仅在 Unity 编辑器中可用。");
#endif
    }

    private bool TryParseEnemyType(string value, out EnemyType enemyType)
    {
        switch (value.ToUpper())
        {
            case "A":
                enemyType = EnemyType.Bear;
                return true;
            case "B":
                enemyType = EnemyType.Pencil;
                return true;
            case "C":
                enemyType = EnemyType.PunchGun;
                return true;
            default:
                enemyType = default;
                return false;
        }
    }
}