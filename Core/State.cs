using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

[Serializable]
public abstract class State : ScriptableObject
{
    public int StateType{get; protected set;}
    public Agent Agent{ get;set; }
    protected StateMachine stateMachine;
    [SerializeField] protected string animName;
    public abstract void Enter();
    public abstract void Exit();
    public abstract State Execute();
    public void SetStateMachine(StateMachine s){
        stateMachine = s;
    }
    public void SetAnim(string anim,bool loop=false,int trackIndex = 0)
    {
        Agent.ChangeAnim(anim,trackIndex,loop);
    }
    public string GetAnim(){
        return animName;
    }
    
}
