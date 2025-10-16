using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IGameSystem 
{
    public string SystemName { get; }
    public bool IsInitialized { get;}
    public int InitPriority { get;}
    void OnInit();
    void Update();
    void FixedUpdate();
    void OnReset();
    void OnDestroy();
    void OnPause();
    void OnResume();
}
[Serializable]
public abstract class BaseGameSystem : IGameSystem
{
    [SerializeField]protected string systemName;
    private bool isInitialized;
    [SerializeField]protected int priority;
    public string SystemName{ get => systemName;}
    public bool IsInitialized{ get =>isInitialized;}
    public int InitPriority{ get =>priority;}


    public virtual void OnInit(){
        isInitialized = true;
    }
    public virtual void OnReset(){}
    protected virtual void OnEarlyUpdate(){}
    protected virtual void OnUpdate(){
        //Debug.Log($"{systemName}+ onupdate");
    }
    protected virtual void OnLateUpdate(){}
    protected virtual  void OnFixedUpdate(){}
    protected virtual void OnEarlyFixedUpdate(){}
    protected virtual  void OnFixedLateUpdate(){}
    public virtual void OnPause(){}

    public virtual void OnResume(){}
    public virtual void OnDestroy(){}

    public void Update()
    {
        if (!IsInitialized) return;
        OnEarlyUpdate();
        //Debug.Log($"{systemName}+ onupdate");
        OnUpdate();
        OnLateUpdate();
    }

    public void FixedUpdate()
    {
        if (!IsInitialized) return;
        OnEarlyFixedUpdate();
        OnFixedUpdate();
        OnFixedLateUpdate();
    }

}