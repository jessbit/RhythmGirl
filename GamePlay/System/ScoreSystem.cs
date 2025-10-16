using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public enum LevelMuti{
    B=9,A=10,S=11
}

[Serializable]
public struct JudgeScore
{
    public JudgeState judgeState;
    public int score;

    public JudgeScore(JudgeState judgeState,int score=0)
    {
        this.judgeState = judgeState;
        this.score = score;
    }
}
[Serializable]
public class ScoreSystem : BaseGameSystem
{
    private bool isPlaying;
    private int m_score = 0;
    private int combo = 0;
    private int maxCombo = 0;
    private int level2Score = 1000;
    private int level3Score = 3000;
    private int canMissCard;
    private int maxCanMissCards;
    private int missese;
    private int goods;
    private int perfects;
    private int greats;
    public GameLevel curGameLevel;
    public  LevelMuti curLevel;
    public Action<LevelMuti> OnLevelChange;
    public Action<int> OnScoreChange;
    public Action<int> OnComboChange;
    public Action<int> OnMissCardChange;
    public ScoreSystem(){
        systemName = "ScoreSystem";
        priority = 60;
    }
    public int Combo{
        get{
            return combo;
        }
    }
    public int Score{
        get{
            return m_score;
        }
    }
    
    public override void OnInit()
    {
        base.OnInit();
        QuickEvent.SubscribeListener<EnemyDeathEvent>(OnEnemyDeath);
        QuickEvent.SubscribeListener<JudgeScore>(AddScore);
		maxCanMissCards=GameManager.Instance.InitMissCards;
    }
    public override void OnReset(){
        base.OnReset();
        curGameLevel = GameManager.Instance.GetCurrentLevel();
        m_score = 0;
        combo = 0;
        curLevel = LevelMuti.B;
        canMissCard = 0;
    }
    public void StartPlay(){
        OnReset();
        isPlaying = true;
    }
    public void OnEnemyDeath(EnemyDeathEvent enemyDeathEvent){
        int score = enemyDeathEvent.scoreValue;
        if (enemyDeathEvent.bounceDown) score = 50;
        AddScore(score);
    }
    public void AddScore(JudgeScore judgeScore){
        if(judgeScore.judgeState==JudgeState.Miss){
            ResetCombo();
            missese++;
            return;
        }
        var levelMutiple = 1 + ((int)curLevel) * 0.01;
        if (judgeScore.judgeState == JudgeState.Perfect)
        {
            perfects++;
        }else if (judgeScore.judgeState == JudgeState.Good)
        {
            goods++;
        }else if (judgeScore.judgeState == JudgeState.Great)
        {
            greats++;
        }
        int totalScore = (int)(judgeScore.score*levelMutiple*(int)judgeScore.judgeState*0.1f);
        m_score += totalScore;
        AddCombo(1);
        LevelCheck();
        OnScoreChange?.Invoke(m_score);
    }

    protected void AddScore(int score)
    {
        var levelMutiple = 1 + ((int)curLevel) * 0.01;
        int totalScore = (int)(score*levelMutiple);
        m_score += totalScore;
    }
    public void AddCombo(int n){
        combo += n;
        if (combo >= maxCombo) maxCombo=combo;
        if(combo%16==0&&canMissCard<maxCanMissCards){
            canMissCard++;
            OnMissCardChange?.Invoke(canMissCard);
        }
        if(combo%8==0){
            QuickEvent.DispatchMessage<PlayerHPChangeEvent>(new PlayerHPChangeEvent(-1));
        }
        OnComboChange?.Invoke(combo);
    }
    public void ResetCombo(){
        if(DefendMiss()) return;
        if (curLevel == LevelMuti.S)
        {
            curLevel = LevelMuti.A;
        }
        combo = 0;
        OnComboChange?.Invoke(combo);
    }
    public bool DefendMiss(){
        if(canMissCard>0){
            canMissCard--;
            OnMissCardChange?.Invoke(canMissCard);
            return true;
        }
        return false;
    }
    public void LevelCheck(){
        if(m_score >= level2Score){
            curLevel = LevelMuti.A;
            OnLevelChange?.Invoke(curLevel);
        }
        if(m_score >= level3Score){
            if (combo > 8)
            {
                curLevel = LevelMuti.S;
                OnLevelChange?.Invoke(curLevel);
            }
        }
    }

    public void SaveLastData()
    {
        if (curGameLevel == null) return;
        if(curGameLevel.maxCombo<maxCombo)curGameLevel.maxCombo=maxCombo;
        curGameLevel.scoreLevel = curLevel;
        if(curGameLevel.score<m_score)curGameLevel.score = m_score;
        curGameLevel.perfects=perfects;
        curGameLevel.goods=goods;
        var totalCounts = missese + goods + greats + perfects;
        if (BeatManager.Instance.AudioComplete) totalCounts = BeatManager.Instance.BeatCounts;
        var percent = Mathf.Clamp01((float)perfects / (float)totalCounts);
        if (curGameLevel.perfectPercent < percent) curGameLevel.perfectPercent = percent;
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        QuickEvent.UnsubscribeListener<EnemyDeathEvent>(OnEnemyDeath);
    }
}
