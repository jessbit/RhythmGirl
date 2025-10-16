using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BeatShakeState", menuName = "States/BeatShakeState")]
public class BeatShakeState : State
{
    public override void Enter()
    {
    }

    public override State Execute()
    {
        if(Agent.Health<=0){
            return stateMachine.Transition((int)EnemyState.Died);
        }        
        return this;
    }

    public override void Exit()
    {
    }
}
