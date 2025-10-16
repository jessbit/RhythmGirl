using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.Animations;

/// <summary>
/// 节拍管理器
/// 处理120BPM音乐的节拍计算和精准判定时间
/// </summary>
///
[RequireComponent(typeof(AudioSource))]
public class BeatManager : MonoSingleton<BeatManager>
{
    [Header("节拍设置")]
    [SerializeField] private float bpm = 151; // 每分钟节拍数
    public float BPM { get => bpm; set => SetBPM(value); }
    [SerializeField] private float songDuration = 65f; // 歌曲时长（秒）
    [SerializeField] private float perfectWindow = 0.14f; // 判定窗口（±0.14秒）
    [SerializeField] private float greatWindow = 0.16f; // 判定窗口（±0.16秒）
    [SerializeField] private float goodWindow = 0.18f; // 判定窗口（±0.18秒）
    public float JudgementWindow{ get => goodWindow; }

    [Header("音频设置")]
    [SerializeField] public AudioSource audioSource;
    [SerializeField] public AudioClip musicClip;

    public bool AudioComplete;
    // 节拍计算
    private float beatInterval; // 四分音符间隔（秒）
    public float BeatInterval { get=>beatInterval;}
    [SerializeField]private List<float> beatTimes; // 所有节拍时间点
    public int BeatCounts => beatTimes.Count;
    [SerializeField]private Dictionary<float, JudgeState> beats=new();
    [SerializeField]private int currentBeatIndex = 0;
    
    // 判定相关
    [SerializeField]private bool isPlaying = false;
    public bool gameStart;
    private double songStartTime;
    [SerializeField]private double currentSongTime;
    private int beatsPerCycle;
    private float time;
    protected float inputDuaration =0.05f;

    protected bool isRecord;
    protected int recordTimer;

    public int recordTimes=4;
    // 事件
    public System.Action<float> OnBeatHit; // 节拍命中事件（节拍时间）
    public System.Action<float, bool,JudgeState> OnJudgmentResult; // 判定结果事件（时间差，是否成功）
    public System.Action<int> OnBeatIndexChanged; // 当前节拍索引变化
    protected Coroutine missCoroutine;
    public System.Action OnSongStart;
    public System.Action OnSongEnd;
    public Action OnRecordTime;
    public Action<float> OnProgressMove;
    public Action<float> OnBPMChange;
    public Action EnemyStart;
    public Action OnAudioResume;
    private bool enemyStart;
    protected float elapsedTime;
    public Coroutine StartDelayCoroutine;
    public bool _coroutineToClear;
    private void Awake() {
        OnAwake();
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
            
        if (audioSource != null && musicClip != null)
            audioSource.clip = musicClip;
    }
    void Update()
    {
        
        if (!GameManager.Instance.isPlaying && StartDelayCoroutine != null&&_coroutineToClear)
        {
            StopCoroutine(StartDelayCoroutine);
            _coroutineToClear = false;
            HUD.Instance.StarDelayChange(0);
        }
        if (isPlaying)
        {
            UpdateSongTime();
            CheckBeatProgress();
            //UpdateAudioDeltaTime();
            GetSongProgress();
        }
    }



    /// <summary>
    /// 初始化节拍系统
    /// </summary>
    public void InitializeBeatSystem()
    {
        // 计算四分音符间隔：60秒 / BPM = 每拍秒数
        
        beatInterval = 60f / bpm;
        // 生成节拍时间点
        GenerateBeatTimes();
        beatsPerCycle = 4;
        // 设置音频源
        if(goodWindow >= beatInterval) {
            goodWindow = beatInterval / 3;
        }
        StartDelayCoroutine = StartCoroutine(StartDelay());
        SystemManager.Instance.GetSystem<InputSystem>().StartRecord+=()=>isRecord=true;
        SystemManager.Instance.GetSystem<InputSystem>().EndRecord+=()=>isRecord=false;
        UpdateAudioDeltaTime();
    }
    
    protected void ResetBeat()
    {
        if (beatTimes != null)
        {
            beatTimes.Clear();
        }

        if (beats != null)
        {
            beats.Clear();
        }
    }
    /// <summary>
    /// 生成所有节拍时间点
    /// </summary>
    private void GenerateBeatTimes()
    {
        ResetBeat();
        float currentTime = 0f;
        while (currentTime < songDuration)
        {
            currentTime += beatInterval;
            beatTimes.Add(currentTime);
            beats.Add(currentTime, JudgeState.None);
        }
        
    }

    public IEnumerator StartDelay()
    {
        _coroutineToClear = true;
        int timer= 3;
        while (timer >= 0)
        {
            
            yield return new WaitForSeconds(1f);
            if (!GameManager.Instance.isPlaying) yield return null; 
            HUD.Instance.StarDelayChange(timer);
            timer--;
        }
        if (!GameManager.Instance.isPlaying) yield return null; 
        if(!gameStart)StartMusic();
        else
        {
            Debug.Log(("UnPause"));
            audioSource.UnPause();
            GlobalTimer.ResumeTimer();
            isPlaying = true;
            OnAudioResume?.Invoke();
        }
    }
    /// <summary>
    /// 开始播放音乐
    /// </summary>
    public void StartMusic()
    {
        if (audioSource != null && musicClip != null)
        {
            audioSource.Play();
            GlobalTimer.StartTimer();
            //GlobalTimer.StartTimer();
            //songStartTime = GlobalTimer.GetNowTimer();
            //songStartTime = GlobalTimer.startTime;
            //songStartTime = Time.time;
            songStartTime = GlobalTimer.dspTime;
            isPlaying = true;
            gameStart = true;
            currentBeatIndex = 0;
            OnSongStart?.Invoke();
            BeatmeterUIManager.Instance.InitializeBeatUI(beatInterval);
        }
        else
        {
            Debug.LogError("音频源或音频剪辑未设置！");
        }
    }
    
    /// <summary>
    /// 停止播放音乐
    /// </summary>
    public void StopMusic()
    {
        if (audioSource)
        {
            audioSource.Stop();
        }

        isPlaying = false;
    }
    
    /// <summary>
    /// 暂停/恢复音乐
    /// </summary>
    public void TogglePause()
    {
        if (audioSource != null)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
                isPlaying = false;
            }
            else
            {
                if(StartDelayCoroutine!=null)StopCoroutine(StartDelayCoroutine);
                StartDelayCoroutine = StartCoroutine(StartDelay());
            }
        }
    }
    /// <summary>
    /// 更新歌曲时间
    /// </summary>
    private void UpdateSongTime()
    {
        //currentSongTime = AudioSettings.dspTime-songStartTime;
        //currentSongTime = GlobalTimer.GetNowTimer()- songStartTime;
        //currentSongTime = GlobalTimer.curTime-songStartTime;
        //currentSongTime = GlobalTimer.GetTime();
        currentSongTime = GlobalTimer.GetGameTime();
        // 检查歌曲是否结束
        if (currentSongTime >= songDuration)
        {
            StopMusic();
        }
    }

    public void ChangeAudioSpeed(float speed)
    {
        audioSource.pitch = speed;
    }
    /// <summary>
    /// 检查节拍进度
    /// </summary>
    private void CheckBeatProgress()
    {
        if (currentBeatIndex < beatTimes.Count)
        {
            float nextBeatTime = GetNextBeatTime();
            // 如果当前时间超过了下一个节拍时间
            if(currentSongTime>=nextBeatTime-goodWindow&&!enemyStart&&!isRecord){
                EnemyStart?.Invoke();
                enemyStart = true;
            }
            if (currentSongTime >= nextBeatTime)
            {
                OnBeatHit?.Invoke((float)currentSongTime);
                missCoroutine = StartCoroutine(Miss(currentBeatIndex));
                currentBeatIndex++;
                OnBeatIndexChanged?.Invoke(currentBeatIndex);
                enemyStart = false;
            }
        }

    }

    protected IEnumerator Miss(int Index)
    {
        if(beats[beatTimes[Index]]<=JudgeState.None)
        {
            yield return new WaitForSeconds(goodWindow);
            OnJudgmentResult?.Invoke((float)currentSongTime, false,JudgeState.Miss); 
            beats[beatTimes[Index]] = JudgeState.Miss;
        } 
    }
    /// <summary>
    /// 处理输入判定
    /// </summary>
    
    /// <summary>
    /// 检查判定结果
    /// </summary>
    public bool CheckJudgment()
    {
        float closestBeatTime = GetClosestBeatTime(currentSongTime);
        if(beats[closestBeatTime]>JudgeState.None) return false;
        float timeDifference = Mathf.Abs((float)currentSongTime - closestBeatTime);
        
        bool isSuccessfulJudgment = timeDifference <= goodWindow;
        if (isSuccessfulJudgment)
        {
            if ((currentBeatIndex + 1) % beatsPerCycle == 0)
            {
                OnRecordTime?.Invoke();
                //Time.timeScale = 0.5f;
            }
            if (missCoroutine != null)
            {
                StopCoroutine(missCoroutine);
            }
            if(timeDifference<=perfectWindow){
                beats[closestBeatTime] = JudgeState.Perfect; 
                OnJudgmentResult?.Invoke(timeDifference, isSuccessfulJudgment,JudgeState.Perfect);
            }
            else if(timeDifference<=greatWindow){
                beats[closestBeatTime] = JudgeState.Great; 
                OnJudgmentResult?.Invoke(timeDifference, isSuccessfulJudgment,JudgeState.Great);
            }
            else if(timeDifference<=goodWindow){
                beats[closestBeatTime] = JudgeState.Great; 
                OnJudgmentResult?.Invoke(timeDifference, isSuccessfulJudgment,JudgeState.Good);
            }
            return true;
        }
        else
        {
            beats[closestBeatTime] = JudgeState.Miss;
            Debug.Log($"判定失败！时间差: {timeDifference:F3}秒 (超出 ±{goodWindow}秒)");
            OnJudgmentResult?.Invoke(timeDifference, isSuccessfulJudgment,JudgeState.Miss);
            return false;
        }
    }
    /// <summary>
    /// 获取最接近当前时间的节拍时间
    /// </summary>
    /// <param name="currentTime">当前时间</param>
    /// <returns>最接近的节拍时间</returns>
    public float GetClosestBeatTime(double currentTime)
    {
        if (beatTimes.Count == 0) return 0;
        
        float closestTime = beatTimes[0];
        float minDifference = Mathf.Abs((float)currentTime - closestTime);
        
        foreach (var beatTime in beatTimes)
        {
            float difference = Mathf.Abs((float)currentTime - beatTime);
            if (difference < minDifference)
            {
                minDifference = difference;
                closestTime = beatTime;
            }
        }
        
        return closestTime;
    }
    
    /// <summary>
    /// 获取指定时间范围内的节拍
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>时间范围内的节拍列表</returns>
    public List<float> GetBeatsInRange(float startTime, float endTime)
    {
        List<float> beatsInRange = new List<float>();
        
        foreach (float beatTime in beatTimes)
        {
            if (beatTime >= startTime && beatTime <= endTime)
            {
                beatsInRange.Add(beatTime);
            }
        }
        
        return beatsInRange;
    }
    
    /// <summary>
    /// 获取下一个节拍时间
    /// </summary>
    /// <returns>下一个节拍时间，如果没有则返回-1</returns>
    public float GetNextBeatTime()
    {
        if (currentBeatIndex < beatTimes.Count)
        {
            return beatTimes[currentBeatIndex];
        }
        return -1f;
    }
    
    /// <summary>
    /// 获取当前节拍索引
    /// </summary>
    /// <returns>当前节拍索引</returns>
    public int GetCurrentBeatIndex()
    {
        return currentBeatIndex;
    }
    
    /// <summary>
    /// 获取总节拍数
    /// </summary>
    /// <returns>总节拍数</returns>
    public int GetTotalBeats()
    {
        return beatTimes.Count;
    }
    
    /// <summary>
    /// 获取当前歌曲时间
    /// </summary>
    /// <returns>当前歌曲时间</returns>
    public double GetCurrentSongTime()
    {
        return currentSongTime;
    }
    
    /// <summary>
    /// 获取歌曲进度（0-1）
    /// </summary>
    /// <returns>歌曲进度</returns>
    public double GetSongProgress()
    {
        var progress= Mathf.Clamp01((float)currentSongTime / songDuration);
        OnProgressMove?.Invoke(progress);
        if(progress>=1) OnSongEnd?.Invoke();
        return progress;
    }
    
    /// <summary>
    /// 是否正在播放
    /// </summary>
    /// <returns>是否正在播放</returns>
    public bool IsPlaying()
    {
        return isPlaying;
    }

    public void Close()
    {
        isPlaying = false;
        gameStart = false;
        audioSource.Stop();
        audioSource.time = 0f;
    }
    /// <summary>
    /// 设置BPM（运行时修改）
    /// </summary>
    /// <param name="newBpm">新的BPM值</param>
    public void SetBPM(float newBpm)
    {
        bpm = newBpm;
        beatInterval = 60f / bpm;
        GenerateBeatTimes();
        currentBeatIndex = 0;
        OnBPMChange?.Invoke(bpm);
    }
    
    /// <summary>
    /// 设置判定窗口
    /// </summary>
    /// <param name="newWindow">新的判定窗口（秒）</param>
    public void SetGoodWindow(float newWindow)
    {
        goodWindow = newWindow;
        Debug.Log($"判定窗口已更改为: ±{goodWindow}秒");
    }
    
    /// <summary>
    /// 设置歌曲时长（运行时修改）
    /// </summary>
    /// <param name="newDuration">新的歌曲时长（秒）</param>
    public void SetSongDuration(float newDuration)
    {
        songDuration = newDuration;
        GenerateBeatTimes();
        currentBeatIndex = 0;
        
        Debug.Log($"歌曲时长已更改为: {songDuration}秒, 重新生成了 {beatTimes.Count} 个节拍时间点");
    }
    
    // 调试信息

    public float WaitForNextBeat(){
        return Math.Abs(GetNextBeatTime()-(float)currentSongTime-inputDuaration);
    }
    private double _lastAudioTime = -1.0; // 初始化为非法值
    private float audioDeltaTime = 0; 
    public void UpdateAudioDeltaTime() {
        double currentTime = AudioSettings.dspTime;
    
        // 首次调用初始化
        if (_lastAudioTime < 0) {
            _lastAudioTime = currentTime;
            audioDeltaTime= Time.deltaTime; // 首次返回0增量
        }
    
        double delta = currentTime - _lastAudioTime;
        _lastAudioTime = currentTime;
        audioDeltaTime = Mathf.Max((float)delta, Time.deltaTime); 
    }
    public float GetAudioDeltaTime()
    {
        return audioDeltaTime;
    }
    /*void OnGUI()
    {
        if (!isPlaying) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label($"当前时间: {currentSongTime:F2}s");
        GUILayout.Label($"当前节拍: {currentBeatIndex}/{beatTimes.Count}");
        GUILayout.Label($"下一节拍: {(GetNextBeatTime() >= 0 ? GetNextBeatTime().ToString("F2") : "无")}s");
        GUILayout.Label($"歌曲进度: {GetSongProgress():P1}");
        GUILayout.Label($"BPM: {bpm}");
        GUILayout.Label($"判定窗口: ±{goodWindow}s");
        GUILayout.EndArea();
    }*/
}