using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
[Serializable]
public class InputSystem : BaseGameSystem
{
    public InputData inputData;
    public Queue<int> inputQueue = new();
    private MonoBehaviour CoroutineRunner;
    public int recordNum=4;
    public bool startReadKeys;
    protected bool canRecord;
    //public PlayerController m_player;
    [NonSerialized]public GridPlayerController m_player;
    [NonSerialized]public BeatManager beatManager;
    public System.Action OnBehaviourHandled;
    public Action StartRecord;
    public Action EndRecord;
    public StringBuilder skillInput;
    public int baseInputScore;
    public InputSystem()
    {
        systemName = "InputSystem";
        priority = 70;
    }
    public InputSystem(BeatManager beatManager,GridPlayerController player,MonoBehaviour mono){
        systemName = "InputSystem";
        this.beatManager = beatManager;
        m_player = player;
        CoroutineRunner = mono;
    }
    public override void OnInit()
    {
        base.OnInit();
        beatManager = BeatManager.Instance;
        CoroutineRunner = GameManager.Instance;
        RegisterEvent();
        skillInput = new StringBuilder();
        baseInputScore = GameManager.Instance.m_baseInputScore;
    }
    
    public override void OnReset()
    {
        base.OnReset();
        m_player = SystemManager.Instance.GetSystem<LevelManager>().m_player;
    }
    override public void OnDestroy()
    {
        base.OnDestroy();
        UnRegisterEvent();
    }
    public void RegisterEvent(){
        beatManager.OnJudgmentResult += OnJudgmentResult;
        beatManager.OnRecordTime += RecordTime;
    }
    public void UnRegisterEvent(){
        beatManager.OnJudgmentResult -= OnJudgmentResult;
        beatManager.OnRecordTime -= RecordTime;
    }
    protected override void OnUpdate()
    {
        Pause();
        //if(!isPlaying) return;
        base.OnUpdate();
        if (!BeatManager.Instance.gameStart) return;
        inputData = InputDevice.PlayerInput();
        ReadInput();
    }

    protected void RecordTime()
    {
        if (inputData.InputKey == (int)InputKey.space)
        {
            StartRecord?.Invoke();
            //GameManager.Instance.ChangeGameTimeScale(0.7f);
            CoroutineRunner.StartCoroutine(StartRecordingMode());
        }
    }
    private void ReadInput(){
        if (inputData.request)
        {
            if(m_player.canBounceAttack&&inputData.InputKey==(int)InputKey.left){
                m_player.HandleInput((InputKey)inputData.InputKey);
            }
            if (beatManager.CheckJudgment()){
                if(!startReadKeys){
                    m_player.HandleInput((InputKey)inputData.InputKey);
                }
            }
        }
    }
    private void RecordInput(int inputKey){
        if(!startReadKeys) return;
        if(inputQueue.Count<recordNum){
            inputQueue.Enqueue(inputKey);
        }
        if(inputQueue.Count==recordNum){    
            foreach(var i in inputQueue){
                skillInput.Append(i);
            } 
            m_player.SkillInput(skillInput.ToString());
            skillInput.Clear();
            EndRecord?.Invoke();
            //GameManager.Instance.ChangeGameTimeScale();
            CoroutineRunner.StartCoroutine(NextBeatTimeToClear());
        }
    }
    private void OnJudgmentResult(float timeDifference, bool isSuccessful,JudgeState judgeState)
    {
        if(isSuccessful){
            if(startReadKeys)RecordInput(inputData.InputKey);
            QuickEvent.DispatchMessage<JudgeScore>(new JudgeScore(judgeState,baseInputScore));
        }
        else{
            SystemManager.Instance.GetSystem<ScoreSystem>().AddScore(new JudgeScore(judgeState));
            if(startReadKeys)RecordInput((int)InputKey.none);
        } 
        if(!startReadKeys) OnBehaviourHandled?.Invoke();
    }
    IEnumerator StartRecordingMode(){
        yield return new WaitForSeconds(beatManager.WaitForNextBeat());
        startReadKeys = true;
    }
    IEnumerator NextBeatTimeToClear(){
        yield return new WaitForSeconds(beatManager.WaitForNextBeat());
        startReadKeys = false;
        inputQueue.Clear();
    }

    protected void Pause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.Instance.PauseGame();
            
        }
    }
    public override void OnPause()
    {
        
    }

    /*public void OnGUI()
    {        
        GUILayout.BeginArea(new Rect(100, 100, 300, 200));
        GUILayout.Label($"按键缓存");
        foreach(var i in inputQueue){
            GUILayout.Label($"按键{(InputKey)i}");
        }
        GUILayout.EndArea();
    }*/
}
