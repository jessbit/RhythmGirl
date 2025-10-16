using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StateMachine
{
    private Agent m_Agent;
    private Dictionary<int, State> m_States = new Dictionary<int, State>();
    [SerializeField]private State m_CurrentState;
    private Animator m_anim;
    public StateMachine(Agent agent)
    {
        m_Agent = agent;
    }
    public void AddState(State s)
    {
        s.Agent = m_Agent;
        s.SetStateMachine(this);
        m_States[s.StateType] = s;
    }
    public State Transition(int t)
    {
        m_States.TryGetValue(t, out var s);
        return s;
    }
    public void SetDefaultState(int t)
    {
        if (m_States.TryGetValue(t, out m_CurrentState))
        {
            m_CurrentState.Enter();
        }
    }
    public void Update()
    {
        if (m_CurrentState == null)
        {
            return;
        }
        State nextState = m_CurrentState.Execute();
        if (nextState != m_CurrentState)
        {
            m_CurrentState.Exit();
            m_CurrentState = nextState;
            if (m_CurrentState != null)
            {
                m_CurrentState.Enter();
            }
        }
    }
    public int StateType(){
        return m_CurrentState.StateType;
    }
    
}
