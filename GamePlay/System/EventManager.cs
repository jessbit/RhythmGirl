using System;
using System.Collections.Generic;
using UnityEngine;


public enum EventType
{
}

public class EventManager : BaseGameSystem
{
    private Dictionary<EventType, List<object>> curEvents = new Dictionary<EventType, List<object>>();

    public void EventRegister<T>(EventType type, object handler) where T : EventData
    {
        if (handler == null) throw new NullReferenceException();
        if (!(handler is IEventHandler<T>)) throw new TypeAccessException(handler.GetType().Name);
        if (!curEvents.ContainsKey(type))
        {
            List<object> handlers = new List<object>();
            curEvents.Add(type, handlers);
        }
        if (!curEvents[type].Contains(handler))
        {
            curEvents[type].Add(handler);
        }
    }
    public void EventTrigger<T>(EventType type, T data) where T : EventData
    {
        if (data == null) throw new ArgumentNullException();
        if (!curEvents.ContainsKey(type))
        {
            return;
        }
        List<object> handlers = curEvents[type];
        foreach (IEventHandler<T> handler in handlers)
        {
            if (handler != null) handler.HandleEvent(data);
        }
    }
    public void EventUnRegister(EventType type, object handler)
    {
        if (!curEvents.ContainsKey(type))
        {
            return;
        }
        if (!curEvents[type].Contains(handler)) { return; }
        else
        {
            curEvents[type].Remove(handler);
        }
    }
}
public static class QuickEvent {
    public delegate void EventHandle<in T>(T message) where T : struct;
  
    private static readonly Dictionary<Type, Delegate> DelegateDict = new();

    public static void SubscribeListener<T>(EventHandle<T> handle) where T : struct {
        if (handle == null) {
            Debug.LogError("QuickEvent>Error>新增监听器为Null");
            return;
        }
        var type = typeof(T);
        if (DelegateDict.TryGetValue(type, out var delegates)) {
            DelegateDict[type] = Delegate.Combine(delegates, handle);
        }
        else {
            DelegateDict[type] = handle;
        }
    }

    public static void UnsubscribeListener<T>(EventHandle<T> handle) where T : struct {
        var type = typeof(T);
        if (!DelegateDict.TryGetValue(type, out var delegates)) {
            Debug.LogError($"QuickEvent>Error>{type}事件未订阅监听器");
            return;
        }

        DelegateDict[type] = Delegate.Remove(delegates, handle);
        if (DelegateDict[type] == null) {
            DelegateDict.Remove(type);
        }
    }

    public static void DispatchMessage<T>(T message) where T : struct {
        if (!DelegateDict.TryGetValue(typeof(T), out var delegates)) {
            return;
        }

        var handle = delegates as EventHandle<T>;
        handle?.Invoke(message);
    }
}

