using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Unity.VisualScripting;
using UnityEngine;

public class SystemManager : MonoSingleton<SystemManager>
{
    [SerializeReference] private readonly SerializableDictionary<Type, IGameSystem> systems= new SerializableDictionary<Type, IGameSystem>();
    [SerializeReference]protected List<IGameSystem> priorityList = new();
    protected bool isPaused;
    private void Awake() {
        OnAwake();
    }
    private void Update() {
        if(isPaused) return;
        foreach(var system in priorityList){
            system.Update();
        }
    }
    public void RegistSystem<T>() where T:class,IGameSystem
    {
        var systemType = typeof(T);
        var system = Activator.CreateInstance<T>();
        if(systems.ContainsKey(systemType)){
            return;
        }
        systems.Add(systemType,system);
        //排序
        AddPriority(system);
    }

    protected void AddPriority(IGameSystem system)
    {
        if (priorityList.Count > 0)
        {
            int index = 0;
            while (index < priorityList.Count)
            {
                if (system.InitPriority >= priorityList[index].InitPriority)
                {
                    break;
                }
                index++;
            }
            priorityList.Insert(index, system);
            return;
        }
        priorityList.Add(system);
    }
    public void RegistSystem<T>(params object[] args) where T:class,IGameSystem
    {
        var systemType = typeof(T);
        var system = ActivatorUtil.CreateInstance<T>(systemType, args);
        if(systems.ContainsKey(systemType)){
            return;
        }
        systems.Add(systemType,system);
        AddPriority(system);
        //排序
    }
    public T GetSystem<T>() where T: class,IGameSystem
    {
        var systemType = typeof(T);

        if(systems.TryGetValue(systemType,out var system)){
            return system as T;
        }
        Debug.Log("missSystem");
        return null;
    }
    public void InitializeAllSystems(){
        foreach(var system in priorityList){
            system.OnInit();
        }
    }
    public void ResetAllSystems(){
        foreach(var system in priorityList){
            system.OnReset();
        }
    }
    public void PauseSystems()
    {
        int index = priorityList.Count - 1;
        while (index >= 0)
        {
            priorityList[index].OnPause();
            index--;
        }
    }
    public void ResumeSystems(){
        foreach(var system in priorityList){
            system.OnResume();
        }
    }
    public void DestroySystems(){
        int index = priorityList.Count - 1;
        while (index >= 0)
        {
            priorityList[index].OnDestroy();
            index--;
        }
    }

    private void OnDestroy()
    {
        DestroySystems();
    }
}
