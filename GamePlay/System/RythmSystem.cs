using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public enum JudgeState
{
    None=-1,
    Miss=0,
    Good=5,
    Great=10,
    Perfect=15,
}
[Serializable]
public class RythmSystem : BaseGameSystem {
    [NonSerialized]public BeatManager beatManager;
    [NonSerialized]public BeatmeterUIManager UIManager;
    public RythmSystem(BeatManager beatManager)
    {
        systemName = "RythmSystem";
        this.beatManager = beatManager;
    }

    public RythmSystem()
    {
        systemName = "RythmSystem";
        priority = 90;
    }
    public override void OnInit()
    {
        beatManager = BeatManager.Instance;
        UIManager = BeatmeterUIManager.Instance;
        beatManager.OnAudioResume += ResumeUI;
    }
    
    public override void OnPause()
    {
        base.OnPause();
        beatManager.TogglePause();
        UIManager.OnPause();
        GlobalTimer.PauseTimer();
    }

    public override void OnResume()
    {
        base.OnResume();
        beatManager.TogglePause();
    }

    public void ResumeUI()
    {
        UIManager.OnResume();
    }

    public override void OnReset()
    {
        UIManager = BeatmeterUIManager.Instance;
        GlobalTimer.ResetTimer();
        beatManager.Close();
        if(GameManager.Instance.isPlaying)beatManager.InitializeBeatSystem();
        
    }
    public override void OnDestroy()
    {
        beatManager.OnAudioResume -= ResumeUI;
        Object.Destroy(UIManager.gameObject);
        Object.Destroy(beatManager.gameObject);
    }
}
