using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "DiedState", menuName = "States/DiedState")]
public class DiedState : State
{
    void OnEnable(){
        StateType =(int) EnemyState.Died;
        animName = "death";
    }
    public override void Enter()
    {
        BoxCollider2D boxCollider2D = Agent.GetComponent<BoxCollider2D>();
        if (boxCollider2D != null)
        {
            Destroy(boxCollider2D);
        }
        SetAnim(animName);
    }

    public override State Execute()
    {

        if(!Agent.AnimPlaying()){
            Agent.OnOnDestroy();
        }
        return this;
    }

    public override void Exit()
    {
    }
}
