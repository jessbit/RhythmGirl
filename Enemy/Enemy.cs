using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;

public enum EnemyState
{
    AttackState,
    AttackReadyState,
    IdleState,
    MoveState,
    Died,
}
public struct EnemyDeathEvent
{
    public Vector3 enemyPosition;
    public int enemyId;              // 敌人ID
    public int scoreValue;           // 分数值
    public bool isComboKill;         // 是否连击击杀
    public bool bounceDown;
    public EnemyDeathEvent(Vector3 pos,int id, int score, bool combo = false,bool bounceDown = false)
    {
        enemyPosition = pos;
        enemyId = id;
        scoreValue = score;
        isComboKill = combo;
        this.bounceDown = bounceDown;
    }
}
public enum EnemyType
{
    Pencil,
    Bear,
    PunchGun
}
public class Enemy : Agent
{
    private Vector2 dir;
    public bool isBeat;
    public bool canAttack;
    [SerializeField]private int bounceTimes;
    [SerializeField]private bool hasDefence;
    public Animator shield;
    [SerializeField]private int enemyId;
    public EnemyType EnemyType{ get; private set; }
    private int scoreVal;
    [SerializeField] private EnemyState state;
    [SerializeField] protected int lookRange;
    public System.Action OnEnemyDie;
    public Animator attackActionAnim;
	public float distanceDeadZone;
    public Enemy(){
    }
    private void Awake() {
        enemyId = ++EnemyFactory.EnemyID;
        stateMachine = new StateMachine(this);
		distanceDeadZone=0.01f;
    }
    protected override void Start(){
        base.Start();
        Init();
        //SystemManager.Instance.GetSystem<InputSystem>().OnBehaviourHandled += OnUpdate;
        SystemManager.Instance.GetSystem<RythmSystem>().beatManager.EnemyStart += OnUpdate;
        //GridPlayerController.instance.OnBehaviourHandled += OnUpdate;

    }
    public override void Init()
    {
        m_anim = GetComponent<SkeletonAnimation>();
        m_anim.Initialize(true);
        InitStates();
        stateMachine.SetDefaultState((int)EnemyState.IdleState);
        if (hasDefence)
        {
            if(bounceTimes<2)
            {
                shield.SetBool("Large",false);
            }
        }
    }
    public override void Attacked(AttackData attackData)
    {
        if (hasDefence)
        {
            if (!attackData.isBounced&&!attackData.isSkilled) return;
        }
        health -= attackData.damage;
        if(attackData.isBounced&&hasDefence){
            bounceTimes--;
            if(bounceTimes<=0)
            {
                Destroy(shield.gameObject);
                health = 0;
            }
            if(bounceTimes<2)
            {
                shield.SetBool("Large",false);
            }
        }
        if(health<=0){
            stateMachine.Update();
            var deathEvent = new EnemyDeathEvent(transform.position,enemyId,scoreVal,attackData.isBounced);
            QuickEvent.DispatchMessage(deathEvent);
        }
    }
 
    protected override void OnUpdate()
    {
        base.OnUpdate();
        stateMachine.Update();
        state = (EnemyState)stateMachine.StateType();
    }
    public override void Attack(AttackData attackData)
    {
        dir = CanHitEnemy(attackData.attackRange) ? Vector2.left : Vector2.right;
        RaycastToEnemy(attackData,dir);
    }
    public override void RaycastToEnemy(AttackData attackData,Vector2 dir){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x,transform.position.y+0.5f),dir, gridSize*attackData.attackRange, LayerMask.GetMask("Player"));
        if (hit.collider != null)
        {
            SystemManager.Instance.GetSystem<LevelManager>().m_player.Attacked(attackData);
        }
    }    
    public override bool CanHitEnemy(int attackRange){
        if(!canAttack) return false;
		float distance =(transform.localPosition.x - SystemManager.Instance.GetSystem<LevelManager>().m_player.transform.localPosition.x);
		return  distance<= attackRange*gridSize+distanceDeadZone;
    }

    public void PlayAttackActionAnim()
    {
        attackActionAnim.gameObject.SetActive(true);
		attackActionAnim.SetTrigger("Play");
    }

    public void StopActionAnim()
    {
        attackActionAnim.gameObject.SetActive(false);
    }
    public override int GetLookRange(){
        return lookRange;
    }
    public void InitState(int health,int score){
        this.health = health;
        scoreVal = score;
    }
    
    public override void OnOnDestroy()
    {
        base.OnOnDestroy();
        EnemyFactory.DestroyEnemy(gameObject);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SystemManager.Instance.GetSystem<RythmSystem>().beatManager.EnemyStart -= OnUpdate;
    }
}
