using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "IdleState", menuName = "States/IdleState")]
public class IdleState : State
{
	protected int beatTime;
    private void OnEnable(){
        StateType = (int)EnemyState.IdleState;
        animName = "idle";
    }
    public override void Enter()
    {
		beatTime=1;
    }

    public override State Execute()
    {
        SetAnim(animName,true);
        if(Agent.Health<=0){
            return stateMachine.Transition((int)EnemyState.Died);
        }
        if(Agent.CanHitEnemy(Agent.GetLookRange())){
            return stateMachine.Transition((int)EnemyState.AttackReadyState);
        }
		if(beatTime==0){
			beatTime=1;
			SetAnim("shake",false);
		}
		beatTime--;
        return this;
    }

    public override void Exit()
    {
    }
}
