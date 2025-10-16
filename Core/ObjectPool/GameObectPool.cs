using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IObjectPool<T> where T : IPoolObject
{
    T Get();
    void Release(T obj);
}
public class GameObectPool 
{
    
}
