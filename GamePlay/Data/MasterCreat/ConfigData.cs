using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public struct EnemySpawn
{
    public EnemyType Enemytype;
    public int blockIndex;
    public EnemySpawn(EnemyType enemyType,int blockIndex)
    {
        Enemytype = enemyType;
        this.blockIndex = blockIndex;
    }
    public override string ToString()
    {
        return $"{Enemytype} {blockIndex}";
    }
}
[CreateAssetMenu(fileName = "ConfigData", menuName = "GameConfig/ConfigData")]
public class ConfigData : ScriptableObject
{
    [Header("基础配置")]
    [Tooltip("块预制体")]
    public GameObject blockPrefab;
    [Tooltip("起始坐标")]
    public Vector2 blockAnchorPoint = Vector2.zero;

    public int blocksForwardSide = 0;
    public int blocksBackwardSide = 0;
    [Tooltip("间距")]
    public float distance = 1;

    [Header("数据组")]
    [Tooltip("多组(enemyType, int)数据")]
    public List<EnemySpawn> dataGroups = new List<EnemySpawn>();
}
