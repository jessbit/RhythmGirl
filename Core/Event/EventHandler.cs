using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEventHandler<T> where T:EventData
{
    public void HandleEvent(T eventData);
}

