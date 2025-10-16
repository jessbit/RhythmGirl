using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;


[System.Serializable]
public struct AttackData
{
    public int damage;
    //攻击位移距离
    public int moveStep;
    //击退距离
    public int repelStep;
    //是否击飞
    public bool beFlied;
    //攻击范围
    public int attackRange;
    public int waitBeat;
    public bool isBounced;
    public bool isSkilled;
}
public interface IAgent{
    void Init();
    void OnPause();
    void OnResume();
    void OnOnDestroy();
    void Attacked(AttackData attackData);
}
public abstract class Agent : MonoBehaviour, IAgent
{
    [SerializeField]protected string Name{ get; private set;}
    [SerializeField]protected float health;
    public float Health{ get => health; }
    [SerializeField]protected float gridSize;
    [SerializeField]protected StateMachine stateMachine;
    [SerializeField]protected List<State> states;

    public SkeletonAnimation m_anim;
    public virtual void ChangeAnim(string animName,int trackIndex = 0,bool loop = false){
        if(m_anim.AnimationName!=animName){
            m_anim.AnimationState.SetAnimation(trackIndex ,animName,loop);
        }
    }

    protected virtual void Start()
    {
        gridSize = GameManager.Instance.m_gridSize;
    }

    public virtual bool AnimPlaying(int trackIndex = 0)
    {
        var trackEntry = m_anim.AnimationState.GetCurrent(trackIndex);
        return (trackEntry != null)&&!trackEntry.IsComplete;
    }
    public virtual void Attack(AttackData attackData)
    {
    }
    public virtual void RaycastToEnemy(AttackData attackData,Vector2 dir){
    }
    public virtual bool CanHitEnemy(int attackRange){
        return false;
    }
    public virtual int GetLookRange(){
        return 0;
    }
    public virtual void Attacked(AttackData attackData)
    {
    }
    protected virtual void Move(Vector2 dir){
        
    }
    public virtual void Init()
    {
    }
    protected virtual void OnUpdate()
    {
    }
    protected virtual void OnFixedUpdate()
    {
    }
    public virtual void OnOnDestroy()
    {

    }
    public virtual void OnPause()
    {
    }

    public virtual void OnResume()
    {
    }
    protected virtual void InitStates()
    {
        if (states == null || states.Count == 0) return;

        foreach (var state in states)
        {
            State newState = Instantiate(state);
            newState.Agent = this;
            stateMachine.AddState(newState);
        }
    }
}
