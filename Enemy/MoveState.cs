using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MoveState", menuName = "States/MoveState")]
public class MoveState : State
{
    public override void Enter()
    {
    }

    public override State Execute()
    {
        return this;
    }

    public override void Exit()
    {
    }
}
