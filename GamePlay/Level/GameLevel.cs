using System;
using Spine.Unity;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.TerrainUtils;
[Serializable]
public class LevelData
{
    public bool locked;
    public string lastSceneName;
    public int maxCombo;
    public int perfects;
    public float perfectPercent;
    public int goods;
    public int misses;
    public int hearts;
    public int score;
    public LevelMuti scoreLevel;
}
[Serializable]
public class GameLevel 
{
    public SkeletonDataAsset UICard;
    public string scene;
    
    #region LevelData
    public bool locked;
    public int score;
    public int maxCombo;
    public int perfects;
    public int goods;
    public int misses;
    public float perfectPercent;
    public LevelMuti scoreLevel;
    
    #endregion

    #region LevelUI
    
    #endregion
    
    public virtual LevelData ToData()
    {
        return new LevelData()
        {
            locked = this.locked,
            maxCombo = this.maxCombo,
            perfects = this.perfects,
            goods = this.goods,
            score = this.score,
            misses = this.misses,
            perfectPercent = this.perfectPercent,
            scoreLevel=this.scoreLevel
        };
    }

    public virtual void LoadState(LevelData data)
    {
        locked = data.locked;
        maxCombo = data.maxCombo;
        perfects = data.perfects;
        goods = data.goods;
        misses = data.misses;
        scoreLevel = data.scoreLevel;
    }
}