using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackReadyState", menuName = "States/AttackReadyState")]
public class AttackReadyState : State
{
    [SerializeField] private AttackData attackData;
	protected Enemy e;
    private int beatTime;
    void OnEnable(){
        StateType = (int)EnemyState.AttackReadyState;
        beatTime = attackData.waitBeat;
        animName = "waitAttack";
    }
    
    public override void Enter()
    {
        SetAnim(animName);
     	e= Agent as Enemy;
        if(beatTime==0) e.PlayAttackActionAnim();
        //BeatManager.Instance.EnemyStart+=EnemyStart;
    }

    public override State Execute()
    {
        if(Agent.Health<=0){
            return stateMachine.Transition((int)EnemyState.Died);
        }
		if(beatTime==1){
			e.PlayAttackActionAnim();
		}
        if(beatTime==0)
        {
            return  stateMachine.Transition((int)EnemyState.AttackState);
        }
        if(!Agent.CanHitEnemy(attackData.attackRange)){
            SetAnim("idle",true);
            return stateMachine.Transition((int)EnemyState.IdleState);
        } 
        beatTime--;
        return this;
    }

    public override void Exit()
    {
        beatTime = attackData.waitBeat;
        //BeatManager.Instance.EnemyStart-=EnemyStart;
    }
    
    private void EnemyStart(){
        if(attackData.waitBeat>0&&beatTime>0){
            beatTime--;
        }
    }
}
