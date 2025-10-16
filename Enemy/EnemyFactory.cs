using System;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyFactory
{
    private static float gridWidth;
    // 敌人预制体路径配置
    private static readonly Dictionary<EnemyType, string> enemyPrefabPaths = new Dictionary<EnemyType, string>()
    {
        { EnemyType.Pencil, "Prefabs/Enemy/Pencil" },
        { EnemyType.Bear, "Prefabs/Enemy/BearCandy" },
        { EnemyType.PunchGun, "Prefabs/Enemy/PunchGun" }
    };
    
    // 预制体缓存，避免重复加载
    private static readonly Dictionary<EnemyType, GameObject> prefabCache = new Dictionary<EnemyType, GameObject>();
    
    // 活跃敌人列表
    private static readonly List<GameObject> activeEnemies = new List<GameObject>();
    public static int EnemyID;
    // 敌人父对象
    private static Transform enemyParent;
    public static Action AllEnemyDown;
    /// <summary>
    /// 初始化敌人工厂
    /// </summary>
    public static void Initialize(float grid)
    {
        // 创建敌人父对象
        if (enemyParent == null)
        {
            GameObject parentObj = new GameObject("Enemies");
            enemyParent = parentObj.transform;
        }
        gridWidth = grid;
        // 预加载常用敌人预制体
        PreloadCommonEnemies();
    }
    
    /// <summary>
    /// 预加载常用敌人预制体
    /// </summary>
    private static void PreloadCommonEnemies()
    {
        foreach (var kvp in enemyPrefabPaths)
        {
            LoadEnemyPrefab(kvp.Key);
        }
    }
    
    /// <summary>
    /// 加载敌人预制体
    /// </summary>
    /// <param name="enemyType">敌人类型</param>
    /// <returns>敌人预制体</returns>
    private static GameObject LoadEnemyPrefab(EnemyType enemyType)
    {
        // 检查缓存
        if (prefabCache.ContainsKey(enemyType))
        {
            return prefabCache[enemyType];
        }
        
        // 从Resources加载
        if (enemyPrefabPaths.TryGetValue(enemyType, out string path))
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
            {
                prefabCache[enemyType] = prefab;
                return prefab;
            }
            else
            {
                UnityEngine.Debug.LogError($"[EnemyFactory] 无法加载敌人预制体: {enemyType} from {path}");
            }
        }
        else
        {
            UnityEngine.Debug.LogError($"[EnemyFactory] 未找到敌人类型的路径配置: {enemyType}");
        }
        
        return null;
    }
    
    /// <summary>
    /// 创建敌人（原EnemySwap方法的增强版本）
    /// </summary>
    /// <param name="enemyType">敌人类型</param>
    /// <param name="gridPos">网格位置</param>
    /// <returns>创建的敌人GameObject</returns>
    public static GameObject CreateEnemy(EnemyType enemyType,int gridPosX,int gridPosY)
    {
        return CreateEnemy(enemyType,new Vector2(gridPosX,gridPosY), Vector3.zero);
    }
    
    /// <summary>
    /// 创建敌人（支持世界坐标偏移）
    /// </summary>
    /// <param name="enemyType">敌人类型</param>
    /// <param name="gridPos">网格位置</param>
    /// <param name="worldOffset">世界坐标偏移</param>
    /// <returns>创建的敌人GameObject</returns>
    public static GameObject CreateEnemy(EnemyType enemyType, Vector2 gridPos, Vector3 worldOffset)
    {
        // 确保工厂已初始化
        if (enemyParent == null)
        {
            Initialize(GameManager.Instance.m_gridSize);
        }
        
        // 加载预制体
        GameObject prefab = LoadEnemyPrefab(enemyType);
        if (prefab == null)
        {
            UnityEngine.Debug.LogError($"[EnemyFactory] 无法创建敌人: {enemyType}");
            return null;
        }
        
        // 计算世界位置
        Vector3 worldPosition = GridToWorldPosition(gridPos) + worldOffset;
        
        // 实例化敌人
        GameObject enemyInstance = UnityEngine.Object.Instantiate(prefab, worldPosition, Quaternion.identity, enemyParent);
        enemyInstance.name = $"{enemyType}_{activeEnemies.Count}";
        
        // 配置敌人组件
        ConfigureEnemyComponents(enemyInstance, enemyType, gridPos);
         
        // 添加到活跃列表
        activeEnemies.Add(enemyInstance);
        
//        UnityEngine.Debug.Log($"[EnemyFactory] 成功创建敌人: {enemyType} at grid({gridPos.x}, {gridPos.y}) world({worldPosition})");
        
        return enemyInstance;
    }
    
    /// <summary>
    /// 配置敌人组件
    /// </summary>
    /// <param name="enemyInstance">敌人实例</param>
    /// <param name="enemyType">敌人类型</param>
    /// <param name="gridPos">网格位置</param>
    private static void ConfigureEnemyComponents(GameObject enemyInstance, EnemyType enemyType, Vector2 gridPos)
    {
        // 获取Enemy组件
        Enemy enemyComponent = enemyInstance.GetComponent<Enemy>();
        if (enemyComponent != null)
        {            
            // 可以在这里设置其他属性，如生命值、攻击力等
            switch (enemyType)
            {
                case EnemyType.Pencil:
                    // Pencil特定配置
                    
                    break;
                case EnemyType.Bear:
                    // Bear特定配置
                    break;
                case EnemyType.PunchGun:
                    // PunchGun特定配置
                    break;
            }
        }
        
        // 如果有Agent组件，设置网格位置
        Agent agentComponent = enemyInstance.GetComponent<Agent>();
        if (agentComponent != null)
        {
            // 这里可以设置Agent的网格位置等属性
            // agentComponent.SetGridPosition(gridPos);
        }
    }
    
    /// <summary>
    /// 网格坐标转世界坐标
    /// </summary>
    /// <param name="gridPos">网格位置</param>
    /// <returns>世界坐标</returns>
    private static Vector3 GridToWorldPosition(Vector2 gridPos)
    {
        // 这里需要根据你的网格系统来实现
        // 暂时使用简单的转换，你可能需要从GridPlayerController获取实际的转换逻辑
        return new Vector3(gridPos.x * gridWidth, gridPos.y * gridWidth,0 );
    }
    
    /// <summary>
    /// 销毁敌人
    /// </summary>
    /// <param name="enemyInstance">要销毁的敌人实例</param>
    public static void DestroyEnemy(GameObject enemyInstance)
    {
        if (enemyInstance != null && activeEnemies.Contains(enemyInstance))
        {
            activeEnemies.Remove(enemyInstance);
            if (activeEnemies.Count == 0)
            {
                Debug.Log("全部杀掉");
                AllEnemyDown?.Invoke();
            }
        }
    }
    
    /// <summary>
    /// 清理所有敌人
    /// </summary>
    public static void ClearAllEnemies()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] != null)
            {
                UnityEngine.Object.Destroy(activeEnemies[i]);
            }
        }
        activeEnemies.Clear();
    }
    
    /// <summary>
    /// 获取活跃敌人数量
    /// </summary>
    /// <returns>活跃敌人数量</returns>
    public static int GetActiveEnemyCount()
    {
        // 清理已销毁的引用
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }
    
    /// <summary>
    /// 获取指定类型的活跃敌人数量
    /// </summary>
    /// <param name="enemyType">敌人类型</param>
    /// <returns>指定类型的活跃敌人数量</returns>
    public static int GetActiveEnemyCount(EnemyType enemyType)
    {
        int count = 0;
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Enemy enemyComponent = enemy.GetComponent<Enemy>();
                if (enemyComponent != null && enemyComponent.EnemyType == enemyType)
                {
                    count++;
                }
            }
        }
        return count;
    }
    
    /// <summary>
    /// 获取所有活跃敌人
    /// </summary>
    /// <returns>活跃敌人列表的副本</returns>
    public static List<GameObject> GetActiveEnemies()
    {
        // 清理已销毁的引用
        activeEnemies.RemoveAll(enemy => enemy == null);
        return new List<GameObject>(activeEnemies);
    }
    
    /// <summary>
    /// 注册新的敌人类型路径
    /// </summary>
    /// <param name="enemyType">敌人类型</param>
    /// <param name="resourcePath">Resources路径</param>
    public static void RegisterEnemyType(EnemyType enemyType, string resourcePath)
    {
        enemyPrefabPaths[enemyType] = resourcePath;
        UnityEngine.Debug.Log($"[EnemyFactory] 注册敌人类型: {enemyType} -> {resourcePath}");
    }
    
    /// <summary>
    /// 批量创建敌人
    /// </summary>
    /// <param name="spawnData">生成数据列表</param>
    /// <returns>创建的敌人列表</returns>
    public static List<GameObject> CreateEnemies(List<(EnemyType type, Vector2 gridPos)> spawnData)
    {
        List<GameObject> createdEnemies = new List<GameObject>();
        
        foreach (var data in spawnData)
        {
            GameObject enemy = CreateEnemy(data.type,data.gridPos,Vector3.zero);
            if (enemy != null)
            {
                createdEnemies.Add(enemy);
            }
        }
        
        return createdEnemies;
    }
    
}

