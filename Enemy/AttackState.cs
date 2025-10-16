using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackState", menuName = "States/AttackState")]

public class AttackState : State
{
    [SerializeField] AttackData attackData;
    [SerializeField]protected string attackTime ="attack";
    protected string moveTime ="move";
    protected string bounceTime ="bounceOn";
    protected string bounceEnd ="bounceOff";
    void OnEnable(){
        StateType = (int)EnemyState.AttackState;
        animName = "hurtAttack";
    }
    public override void Enter()
    {
        Agent.m_anim.AnimationState.Event += HandleAnimationEvent;
        SetAnim(animName);
    }

    public override State Execute()
    {
        if(Agent.Health<=0){
            return stateMachine.Transition((int)EnemyState.Died);
        }
        if(Agent.CanHitEnemy(attackData.attackRange)&&!Agent.AnimPlaying()){

            return stateMachine.Transition((int)EnemyState.AttackReadyState);
        }
        else if(!Agent.AnimPlaying()){
            SetAnim("idle",true);
            return stateMachine.Transition((int)EnemyState.IdleState);
        }
        return this;
    }

    public override void Exit()
    {
        Agent.m_anim.AnimationState.Event -= HandleAnimationEvent;
        Enemy enmey = Agent as Enemy;
        enmey.StopActionAnim();
    }

    private void OnDestroy()
    {
    }

    private void HandleAnimationEvent(TrackEntry entry, Spine.Event e)
    {
        if (e.Data.Name == attackTime)
        {
            Agent.Attack(attackData); // 攻击逻辑
            QuickEvent.DispatchMessage<BounceEvent>(new BounceEvent(false));
        }
        else if (e.Data.Name == moveTime)
        {
            // 移动逻辑
        }
        else if (e.Data.Name == bounceTime)
        {
            QuickEvent.DispatchMessage<BounceEvent>(new BounceEvent(true));
        }
    }
}
