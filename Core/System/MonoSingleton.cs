using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    protected static T m_instance;
    
    public static T Instance {
        get
        {
            if (m_instance == null)
            {
                m_instance = FindObjectOfType<T>();
            }
            return m_instance;
        }
    }
    protected virtual void OnAwake()
    {
        if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
}

