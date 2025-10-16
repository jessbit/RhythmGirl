using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEventData
{
    Object EventSource { get; set; }
}

public class EventData :ScriptableObject,IEventData
{
    public Object EventSource { get; set; }
}
