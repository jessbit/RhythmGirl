using UnityEngine;
using System.Collections;
using Spine.Unity;
using System;
using Random = UnityEngine.Random;

/// <summary>
/// 格子移动角色控制器
/// 支持WASD键控制角色在网格中移动
/// </summary>

public struct BounceEvent
{
    public bool bounce;

    public BounceEvent(bool bounce)
    {
        this.bounce = bounce;
    }
}
public struct PlayerHPChangeEvent
{
    public int damage;

    public PlayerHPChangeEvent(int damage)
    {
        this.damage=damage;
    }
}
public class GridPlayerController : Agent
{
    public static GridPlayerController instance;
    [Header("移动设置")]
    [SerializeField] private float moveSpeed = 5f; // 移动速度
    [SerializeField] private bool canMove = true; // 是否允许移动
    
    [Header("网格限制")]
    [SerializeField] private int gridWidth = 100; // 网格宽度
    [SerializeField] private int gridHeight = 2; // 网格高度
    [SerializeField] private Vector2 startPosition = Vector2.zero; // 起始位置
    [SerializeField]protected bool isSkilled;
    public Animation m_effect;
    public int superTimeSkillScale;
    public Sprite[] effectsSprite;  
    // 当前网格位置
    private Vector2 currentGridPosition;
    private Vector3 targetWorldPosition;
    private bool isMoving = false;
    // 移动输入缓冲
    private float inputCooldown = 0.1f;
    private float lastInputTime;
    public Vector2 moveDirection;
    // 事件
    public System.Action<Vector2> OnPositionChanged;
    public System.Action<Vector2, Vector2> OnMoveAttempt; // 尝试移动事件（当前位置，目标位置）
    public Action OnBehaviourHandled;
    [SerializeField] private int combo;
    public bool canBounceAttack;
    [SerializeField]private float bounceAttackTime = 0.2f;
    [SerializeField]private float bounceTime = 0.36f;
    private SkeletonAnimation skeletonAnimation;
    public Animator BounceStar;
    private Coroutine bounceAttackCoroutine;
    private Coroutine bounceCoroutine;
    private Coroutine skillAnimPlayCoroutine;
    private bool isBounced;
    private bool canBounceDamage;
    public bool isSuperTime;

    public JudgeScore SkillOutJudge;
    private void Awake()
    {
        instance = this;
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        skeletonAnimation.Initialize(true); // 初始化骨骼动画
        health = GameManager.Instance.initialRetries;
        superTimeSkillScale = GameManager.Instance.initSuperTimeSkillScale;
    }
    private void Start()
    {
        base.Start();
        InitializePosition();
        bounceTime = 0.2f;
        QuickEvent.SubscribeListener<EnemyDeathEvent>(OnEnemyDeath);
        QuickEvent.SubscribeListener<BounceEvent>(BounceEvent);
        QuickEvent.SubscribeListener<PlayerHPChangeEvent>(RecoverEvent);
        SystemManager.Instance.GetSystem<ScoreSystem>().OnLevelChange += OpenSuperTime;
        /*SkillManager.AddSkillKeys("4445","sprint");
        AttackData attackData = new(){
            damage = 999,
            moveStep = 3,
            attackRange = 3
        };
        SkillManager.AddSkill("sprint",SkillType.overall,"4445",attackData,true);*/
    }

    public void OnDestroy()
    {
        QuickEvent.UnsubscribeListener<EnemyDeathEvent>(OnEnemyDeath);
        QuickEvent.UnsubscribeListener<BounceEvent>(BounceEvent);
        QuickEvent.UnsubscribeListener<PlayerHPChangeEvent>(RecoverEvent);
    }

    private void Update()
    {
        UpdateMovement();
        if(isSuperTime)SuperTime();
    }

    protected void OpenSuperTime(LevelMuti stage)
    {
        if (stage == LevelMuti.S)
        {
            isSuperTime = true;
        }
        else
        {
            isSuperTime = false; 
        }
    }

    void SuperTime()
    {
        var data = new AttackData()
        {
            damage = 3,
            isSkilled = true,
            isBounced = true,
            attackRange = 1,
        };
        RaycastToEnemy(data);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isSuperTime)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                Enemy e = collision.gameObject.GetComponent<Enemy>();
                e.Attacked(new AttackData()
                {
                    damage = 3,
                    isSkilled = true,
                    isBounced = true,
                    attackRange = 1,
                });
            }
        }
    }
    /// <summary>
    /// 初始化角色位置
    /// </summary>
    private void InitializePosition()
    {
        currentGridPosition = startPosition;
        targetWorldPosition = GridToWorldPosition(currentGridPosition);
        transform.position = targetWorldPosition;
        OnPositionChanged?.Invoke(currentGridPosition);
    }
    
    /// <summary>
    /// 处理输入
    /// </summary>
    public void HandleInput(InputKey inputKey)
    {
        if (!canMove || isMoving || Time.time - lastInputTime < inputCooldown)
            return;
        moveDirection = Vector2.zero;
        // WASD输入检测
        if (inputKey == InputKey.w)
        {
            moveDirection = Vector2.up;
            combo=0;
        }
        else if (inputKey == InputKey.s)
            moveDirection = Vector2.down;
        else if (inputKey == InputKey.a){
            moveDirection = Vector2.left;
            skeletonAnimation.AnimationState.SetAnimation(0,"back",false);
            skeletonAnimation.AnimationState.AddAnimation(0, "idle", true,0.5f);
            combo=0;
        }
        else if (inputKey == InputKey.d)
        {
            moveDirection = Vector2.right;
            skeletonAnimation.AnimationState.SetAnimation(0,"move",false);
            skeletonAnimation.AnimationState.AddAnimation(0, "idle", true,0.5f);
            combo=0;
        }
        else if (inputKey == InputKey.left)
        {
            if(canBounceAttack){
                StopCoroutine(bounceAttackCoroutine);
                RaycastToEnemy(new AttackData{
                    damage = 0,
                    isBounced = true,
                    attackRange = 1
                });
                skeletonAnimation.AnimationState.SetAnimation(0,"bounceAttack",false);
                skeletonAnimation.AnimationState.AddAnimation(0, "idle",true,0.3f); 
                canBounceAttack = false;
                BounceStar.SetTrigger("StarEnd");
                GameManager.Instance.OnLevelChange(SystemManager.Instance.GetSystem<ScoreSystem>().curLevel);
                return;
            }
            RaycastToEnemy(new AttackData{
                damage = 1,
                attackRange =1
            });
            switch(combo){
                case 0:
                    skeletonAnimation.AnimationState.SetAnimation(0,"attack_1",false);
                    combo++;
                    break;
                case 1:
                    skeletonAnimation.AnimationState.SetAnimation(0,"attack_2",false);
                    combo++;
                    break;
                case 2:
                    skeletonAnimation.AnimationState.SetAnimation(0,"attack_3",false);
                    combo++;
                    break;
                case 3:
                    skeletonAnimation.AnimationState.SetAnimation(0,"attack_4",false);
                    combo = 0;
                    break;
            }
            skeletonAnimation.AnimationState.AddAnimation(0, "idle", true,0.5f);
        }
        else if (inputKey == InputKey.right){
            skeletonAnimation.AnimationState.SetAnimation(0,"bounce",false);
            if (canBounceDamage) StartCoroutine(OnBounceTime());
            skeletonAnimation.AnimationState.AddAnimation(0, "idle", true,bounceTime);
        }
        if (moveDirection != Vector2.zero)
        {
            TryMove(moveDirection);
            lastInputTime = Time.time;
            moveDirection = Vector2.zero;
        }
        OnBehaviourHandled?.Invoke();
    }
    IEnumerator BounceAttackTime(){
        canBounceAttack = true;
        BounceStar.SetTrigger("StarOn");
        GameManager.Instance.ChangeGameTimeScale(0.5f);
        yield return new WaitForSeconds(bounceAttackTime);
        skeletonAnimation.AnimationState.SetAnimation(0, "bounceBack",false);
        skeletonAnimation.AnimationState.AddAnimation(0, "idle",true,0.3f);
        canBounceAttack = false;
        GameManager.Instance.ChangeGameTimeScale();
        BounceStar.SetTrigger("StarEnd");
    }
    public void BounceEvent(BounceEvent e)
    {
        if(e.bounce)StartCoroutine(OnBounceEventTime());
    }

    public void RecoverEvent(PlayerHPChangeEvent e )
    {
        if (e.damage < 0&&health<GameManager.Instance.maxRetries)
        {
            health-=e.damage;
        }
    }
    protected IEnumerator OnBounceEventTime()
    {
        canBounceDamage = true;
        yield return new WaitForSeconds(bounceAttackTime);
        canBounceDamage = false;
    }
    public void SkillInput(string skillKeys){
        var skillName = SkillManager.GetSkillName(skillKeys);
        if(skillName==null){
            return;
        }
        SkillManager.m_overallSkills.TryGetValue(skillName, out var skill);
        if(SkillManager.skillActiveManager[skillName]){
            if(!isSkilled)
            {
                skillAnimPlayCoroutine= StartCoroutine(SkillAnimPlaying(skillName));
            }
            skeletonAnimation.AnimationState.SetAnimation(0,skillName,false);
            var moveStep = skill.attackData.moveStep;
            if (isSuperTime) moveStep *=superTimeSkillScale;
            TryMove(moveStep * Vector2.right);
            RaycastToEnemy(skill.attackData);
            QuickEvent.DispatchMessage<JudgeScore>(SkillOutJudge);
            skeletonAnimation.AnimationState.AddAnimation(0, "idle",true,0.5f);
        }
    }

    protected IEnumerator SkillAnimPlaying(string skillName)
    {
        isSkilled = true;
        var animTime = skeletonAnimation.Skeleton.Data.FindAnimation(skillName);
        yield return new WaitForSeconds(animTime.Duration/Time.timeScale);
        isSkilled = false;
    }
	protected void OnSkillTimeChange()
    {
        isSkilled=!isSkilled;
        if (isSkilled && skillAnimPlayCoroutine != null)
        {
            StopCoroutine(skillAnimPlayCoroutine);
        } 
    }
    /// <summary>
    /// 尝试移动到指定方向
    /// </summary>
    /// <param name="direction">移动方向</param>
    public void TryMove(Vector2 direction)
    {
		if(HasEnemy(direction,1)&&(!isSkilled&&!isSuperTime))return;
        Vector2 targetGridPosition = currentGridPosition + direction;
        
        // 触发移动尝试事件        
        // 检查边界
        if (IsValidGridPosition(targetGridPosition))
        {
            MoveToGridPosition(targetGridPosition);
        }
        else
        {
            Debug.Log($"无法移动到位置: {targetGridPosition} - 超出边界");
        }
    }
    
    /// <summary>
    /// 移动到指定网格位置
    /// </summary>
    /// <param name="gridPosition">目标网格位置</param>
    private void MoveToGridPosition(Vector2 gridPosition)
    {
        if (isMoving) return;
        
        currentGridPosition = gridPosition;
        targetWorldPosition = GridToWorldPosition(gridPosition);
        
        StartCoroutine(SmoothMove());
        OnPositionChanged?.Invoke(currentGridPosition);
    }
    
    /// <summary>
    /// 平滑移动协程
    /// </summary>
    private IEnumerator SmoothMove()
    {
        isMoving = true;
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;
        float moveDuration = 1f / moveSpeed;
        
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / moveDuration;
            
            // 使用平滑插值
            transform.position = Vector3.Lerp(startPosition, targetWorldPosition, t);
            yield return null;
        }
        
        transform.position = targetWorldPosition;
        isMoving = false;
    }
    
    /// <summary>
    /// 更新移动（如果不使用协程的话）
    /// </summary>
    private void UpdateMovement()
    {
        // 这里可以添加其他移动相关的更新逻辑
    }
    
    /// <summary>
    /// 检查网格位置是否有效
    /// </summary>
    /// <param name="gridPosition">要检查的网格位置</param>
    /// <returns>是否有效</returns>
    private bool IsValidGridPosition(Vector2 gridPosition)
    {
        return gridPosition.x >= 0 && gridPosition.x < gridWidth &&
               gridPosition.y >= 0 && gridPosition.y < gridHeight;
    }
    
    /// <summary>
    /// 将网格坐标转换为世界坐标
    /// </summary>
    /// <param name="gridPosition">网格坐标</param>
    /// <returns>世界坐标</returns>
    private Vector3 GridToWorldPosition(Vector2 gridPosition)
    {
        return new Vector3(gridPosition.x * gridSize, gridPosition.y * gridSize,0);
    }
    
    /// <summary>
    /// 将世界坐标转换为网格坐标
    /// </summary>
    /// <param name="worldPosition">世界坐标</param>
    /// <returns>网格坐标</returns>
    public Vector2 WorldToGridPosition(Vector3 worldPosition)
    {
        return new Vector2(
            Mathf.RoundToInt(worldPosition.x / gridSize),
            Mathf.RoundToInt(worldPosition.y / gridSize)
        );
    }
    
    // 公共接口
    public Vector2 GetCurrentGridPosition() => currentGridPosition;
    public Vector3 GetTargetWorldPosition() => targetWorldPosition;
    public bool IsCurrentlyMoving() => isMoving;
    
    /// <summary>
    /// 设置是否允许移动
    /// </summary>
    /// <param name="canMove">是否允许移动</param>
    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
    
    /// <summary>
    /// 设置网格参数
    /// </summary>
    /// <param name="width">网格宽度</param>
    /// <param name="height">网格高度</param>
    /// <param name="cellSize">格子大小</param>
    public void SetGridSettings(int width, int height, float cellSize)
    {
        gridWidth = width;
        gridHeight = height;
        gridSize = cellSize;
        
        // 确保当前位置仍然有效
        if (!IsValidGridPosition(currentGridPosition))
        {
            TeleportToGridPosition(Vector2.zero);
        }
    }
    
    /// <summary>
    /// 立即传送到指定网格位置
    /// </summary>
    /// <param name="gridPosition">目标网格位置</param>
    public void TeleportToGridPosition(Vector2 gridPosition)
    {
        if (!IsValidGridPosition(gridPosition)) return;
        
        StopAllCoroutines();
        isMoving = false;
        
        currentGridPosition = gridPosition;
        targetWorldPosition = GridToWorldPosition(gridPosition);
        transform.position = targetWorldPosition;
        
        OnPositionChanged?.Invoke(currentGridPosition);
    }
	protected bool HasEnemy(Vector2 dir,int Range){
        var hit = Physics2D.Raycast(new Vector2(transform.position.x,transform.position.y+0.6f),dir, gridSize*Range, LayerMask.GetMask("Enemy"));
		return hit.collider;
	}
    public void RaycastToEnemy(AttackData attackData){
        var hits = Physics2D.RaycastAll(new Vector2(transform.position.x,transform.position.y+0.6f), Vector2.right, gridSize*attackData.attackRange, LayerMask.GetMask("Enemy"));
        foreach (var hit in hits)
        {
            if (hit.collider)
            {
                Enemy enemy = hit.collider.GetComponent<Enemy>();
                if (enemy)
                {
                    var sprite = m_effect.GetComponent<SpriteRenderer>();
                    sprite.sprite =effectsSprite[Random.Range(0, effectsSprite.Length)];
                    m_effect.Play();
                    enemy.Attacked(attackData);
                }
            }
        }
    }
    private void OnEnemyDeath(EnemyDeathEvent enemyDeathEvent){
        if(isSkilled) return;
        var pos = (Vector2)enemyDeathEvent.enemyPosition/gridSize - currentGridPosition;
        TryMove(pos);
    }

    public IEnumerator OnBounceTime()
    {
        isBounced = true;
        bounceAttackCoroutine= StartCoroutine(BounceAttackTime());
        yield return new WaitForSeconds(bounceTime);
        isBounced = false;
    }
    public override void Attacked(AttackData attackData){
        if (isBounced)
        {
            return;
        }
        health -= attackData.damage;
        QuickEvent.DispatchMessage<PlayerHPChangeEvent>(new PlayerHPChangeEvent(attackData.damage));
        if (health <= 0)
        {
            canMove = false;
            skeletonAnimation.AnimationState.SetAnimation(0, "death", false);
        }else{
            skeletonAnimation.AnimationState.SetAnimation(0, "beAttacked", false);
            skeletonAnimation.AnimationState.AddAnimation(0, "idle",true,0.5f);
        }
        if(attackData.repelStep!=0){
            Vector2 pos = new Vector2(-attackData.repelStep,0);
            TryMove(pos);
        }
    }
    // 调试绘制
    private void OnDrawGizmos()
    {
        // 绘制网格
        Gizmos.color = Color.gray;
        for (int x = 0; x <= gridWidth; x++)
        {
            Vector3 start = new Vector3(x * gridSize, 0, 0);
            Vector3 end = new Vector3(x * gridSize, gridHeight * gridSize,0);
            Gizmos.DrawLine(start, end);
        }
        
        for (int y = 0; y <= gridHeight; y++)
        {
            Vector3 start = new Vector3(0, y * gridSize,0);
            Vector3 end = new Vector3(gridWidth * gridSize, y * gridSize,0);
            Gizmos.DrawLine(start, end);
        }
        
        // 绘制当前位置
        Gizmos.color = Color.red;
        Vector3 currentPos = GridToWorldPosition(currentGridPosition);
        Gizmos.DrawWireCube(currentPos + Vector3.up * 0.5f, Vector3.one * 0.8f);
        Gizmos.DrawLine(new Vector3(transform.position.x,transform.position.y+0.6f,0),new Vector3(transform.position.x+gridSize,transform.position.y+0.6f,0));
        // 绘制目标位置
        if (isMoving)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(targetWorldPosition + Vector3.up * 0.5f, Vector3.one * 0.6f);
        }
    }
}