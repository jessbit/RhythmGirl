using System.Collections;
using System.Collections.Generic;
using GamePlay.Rythm;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BeatmeterUIManager : MonoSingleton<BeatmeterUIManager>
{
    [Header("UI")]
    [SerializeField] private RectTransform BeatLine;
    [SerializeField] private List<NoteUI> LNodes;
    [SerializeField] private List<NoteUI> RNodes;
    private float speed;
    [SerializeField] private float noteWidth = 75f;
    [SerializeField] private float spacingMuti;
    private List<BeatUI> beats;
    private int beatCount;
    [SerializeField]private Animator m_anim;
    [SerializeField]private SerializableDictionary<JudgeState,Animation> judgeAnims=new();
    public float moveDistance;
    private void Awake()
    {
        //gridLayoutGroup = BeatsContainer.GetComponent<GridLayoutGroup>();
        base.OnAwake();
        beatCount = 4;
    }
    private void Start()
    {
        BeatManager.Instance.OnJudgmentResult+=OnJudgmentResult;
    }
    private void OnDestroy()
    {
        BeatManager.Instance.OnJudgmentResult-=OnJudgmentResult;
    }
    private void OnOnDestroy()
    {
        BeatManager.Instance.OnJudgmentResult-=OnJudgmentResult;
    }
    private void Update()
    {
        //UpdateBeatLine();
        //UpdateAudioDeltaTime(beatManager.GetAudioDeltaTime());
    }
    
    /// <summary>
    /// 初始化节拍UIummary>
    public void InitializeBeatUI(float beatInterval)
    {
        speed = 230 / (beatInterval);
        for (int i = 0; i < beatCount; i++){
            Vector3 LPos = new Vector3(-230*(i+1),0,0);
            Vector3 LResetPos = new Vector3(-230 * 4, 0, 0);
            LNodes[i].Initialize(LPos,speed,Vector3.right,moveDistance,LResetPos,beatInterval);
            Vector3 RPos = new Vector3(230*(i+1),0,0);
            Vector3 RResetPos = new Vector3(230 * 4, 0, 0);
            RNodes[i].Initialize(RPos,speed,Vector3.left,moveDistance,RResetPos,beatInterval);
        }
    }

    public void ResetNotesPosition()
    {
        for (int i = 0; i < beatCount; i++){
            Vector3 LPos = new Vector3(-230*(i+1),0,0);
            LNodes[i].ResetNotePosition(LPos);
            Vector3 RPos = new Vector3(230*(i+1),0,0);
            RNodes[i].ResetNotePosition(RPos);
        }
    }
    private void OnBPMChange(){
        speed = 230 / BeatManager.Instance.BeatInterval;
        for (int i = 0; i < beatCount; i++){
            LNodes[i].UpdateSpeed(speed);
            RNodes[i].UpdateSpeed(speed);
        }
    }
    void OnJudgmentResult(float time,bool isBeat,JudgeState state){
        if(isBeat){
            m_anim.Play("StarBeat");
            GameManager.Instance.PlayEffect(2);
        }
        judgeAnims.TryGetValue(state,out Animation anim);
        anim.Play();
    }

    public void OnPause()
    {
        for (int i = 0; i < beatCount; i++){
            LNodes[i].isPlaying=false;
            RNodes[i].isPlaying=false;
        }
    }
    public void OnResume()
    {
        for (int i = 0; i < beatCount; i++){
            LNodes[i].isPlaying=true;
            RNodes[i].isPlaying=true;
        }
    }
}