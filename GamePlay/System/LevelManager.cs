using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[System.Serializable]
public class LevelManager : BaseGameSystem
{
    public ConfigData configData;
    private GameObject levelManagerObject;
    private GameObject blockManager;
    private float blocksize;
    private List<Vector3> blockPositions = new List<Vector3>();
	public static readonly string PlayerPrefab = "Prefabs/Player" ;
    protected GameObject playerPrefab;
    protected bool playerDie;
    protected bool isRestart;
    [NonSerialized]public GridPlayerController m_player;
    public LevelManager()
    {
        systemName = "LevelManager";
        priority = 80;
    }

    public override void OnInit()
    {
        base.OnInit();
		var obj =  Resources.Load<GameObject>(PlayerPrefab);
        playerPrefab = obj;
        EnemyFactory.AllEnemyDown += LevelClear;
        //SystemManager.Instance.GetSystem<RythmSystem>().beatManager.OnSongEnd += LevelClear;
    }

    protected override void OnUpdate()
    {
        if (m_player!=null&&m_player.Health <= 0 && !playerDie)
        {
            GameManager.Instance.StartCoroutine(AfterToReturn());
            playerDie = true;
        }
    }

    IEnumerator AfterToReturn()
    {
        yield return new WaitForSeconds(2f);
        GameManager.Instance.Load("LEVELSELECT");
    }
    public void LevelClear()
    {
        if(isRestart)return;
        SystemManager.Instance.GetSystem<ScoreSystem>().SaveLastData();
        GameManager.Instance.RequestSaving();
        GameManager.Instance.UnlockNextLevel();
        GameManager.Instance.Load("LEVELSELECT");
    }
    
    public void LoadLevel()
    {
        m_player= GameObject.Instantiate(playerPrefab,Vector3.zero,Quaternion.identity).GetComponent<GridPlayerController>();
        SystemManager.Instance.ResetAllSystems();
        HUD.Instance.OnGameStart();
        string sceneName = SceneManager.GetActiveScene().name;
        configData = Resources.Load<ConfigData>($"LevelSO/Block/{sceneName}");
        if (configData == null)
        {
            Debug.LogError("ConfigData not found in Resources folder!");
            return;
        }
        SpriteRenderer spriteRenderer = configData.blockPrefab.GetComponent<SpriteRenderer>();
        configData.distance = spriteRenderer.bounds.size.x;
        GenerateLevel();
    }
    public override void OnReset()
    {
        base.OnReset();
        playerDie= false;
        isRestart=false;
        EnemyFactory.ClearAllEnemies();
    }

    protected void GenerateLevel()
    {
        // 创建 levelManager 根物体
        levelManagerObject = new GameObject("levelManager");

        // 创建 blockManager 子物体
        blockManager = new GameObject("blockManager");
        blockManager.transform.SetParent(levelManagerObject.transform);

        // 生成块并记录位置
        blockPositions.Clear();
        int totalBlocks = configData.blocksForwardSide + configData.blocksBackwardSide + 1;

        for (int i = 0; i < totalBlocks; i++)
        {
            int blockIndex = i - configData.blocksBackwardSide;
            Vector3 blockPos = new Vector3(
                configData.blockAnchorPoint.x + blockIndex * configData.distance,
                configData.blockAnchorPoint.y,
                0
            );

            Object.Instantiate(
                configData.blockPrefab,
                blockPos,
                configData.blockPrefab.transform.rotation,
                blockManager.transform
            );
            blockPositions.Add(blockPos);
        }
        
        // 生成敌人
        foreach (EnemySpawn data in configData.dataGroups)
        {
            int blockIndex = data.blockIndex + configData.blocksBackwardSide;
            if (blockIndex >= 0 && blockIndex < blockPositions.Count)
            {
                Vector3 pos = blockPositions[blockIndex];
                EnemyFactory.CreateEnemy(data.Enemytype, data.blockIndex,0);
            }
        }
    }
    public override void OnDestroy()
    {
       if (levelManagerObject != null)
       {
           Object.DestroyImmediate(levelManagerObject);
       }
       EnemyFactory.AllEnemyDown -= LevelClear;
       SystemManager.Instance.GetSystem<RythmSystem>().beatManager.OnSongEnd -= LevelClear;
       EnemyFactory.ClearAllEnemies();
       base.OnDestroy();
    }
}