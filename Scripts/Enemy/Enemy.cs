using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected Rigidbody2D rb;
    [HideInInspector]public Animator anim;          //protected: 保护内容只能被内部和子类访问 HideInInspector:在Unity中隐藏内容
    [HideInInspector] public PhysicsCheck physicsCheck;


    [Header("基本参数")]
    public float normalSpeed;       //行走速度
    public float chaseSpeed;        //追击速度
    [HideInInspector] public float currentSpeed;      //当前速度
    public Vector3 faceDir;
    public float hurtForce;
    public Transform attacker;

    [Header("检测")]
    public Vector2 centerOffset;        //中心点偏移
    public Vector2 checkSize;           //检测范围
    public float checkDistance;         //检测距离
    public LayerMask attackLayer;       //攻击者图层

    [Header("计时器")]
    public float waitTime;             //等待时间
    public float waitTimeCounter;      //等待时间计时器
    public bool wait;
    public float lostTime;
    public float lostTimeCounter;

    [Header("状态")]
    public bool isHurt;
    public bool isDead;

    protected BaseState currentState;       //当前状态
    protected BaseState patrolState;        //巡逻状态 从抽象类中获取
    protected BaseState chaseState;         //追击状态

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        physicsCheck = GetComponent<PhysicsCheck>();

        currentSpeed = normalSpeed;
        //waitTimeCounter = waitTime;
    }

    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);     //启动一次OnEnter并传出当前对象的代码             
    }

    private void Update()
    {

        WallCheck();        //墙壁碰撞 等待 翻转
        
    }

    private void FixedUpdate()          //固定频率更新
    {
        if(!isHurt && !isDead && !wait)
            Move();

        currentState.PhysicsUpdate();
    }

    private void OnDisable()        //人物消失时执行一次
    {
        currentState.OnExit();
    }

    public virtual void Move()          //virtual: 不固定，可通过字类修改
    {

        rb.velocity = new Vector2(currentSpeed * faceDir.x * Time.deltaTime, rb.velocity.y);    
    }

    

    public void WallCheck() 
    {
        faceDir = new Vector3(-transform.localScale.x, 0, 0);     //面朝的方向

        
        currentState.LogicUpdate();     //不断实现LogicUpdate中的逻辑
        TimeCounter();
    }

    ///<summary>
    ///计时器
    ///</summary>
    public void TimeCounter()       //计时器 撞墙后等待
    {
        if (wait)
        {
            rb.velocity = Vector3.zero;
            
            anim.SetBool("walk", false);     //设置动画布尔数值"walk"为false

            waitTimeCounter -= Time.deltaTime;
            if (waitTimeCounter <= 0)
            {
                wait = false;
                waitTimeCounter = waitTime;
                transform.localScale = new Vector3(faceDir.x, 1, 1);        //翻转
            }
        }

        if (!FoundPlayer() && lostTimeCounter > 0)
        {
            lostTimeCounter -= Time.deltaTime;
        }
        //else
        //{
        //    lostTime = lostTimeCounter;
        //}
    }

    public bool FoundPlayer()
    {
        
        return Physics2D.BoxCast(transform.position + (Vector3)centerOffset, checkSize, 0, faceDir, checkDistance, attackLayer);
        //返回盒子检测到的对象的结果   设置盒子的起点，大小，角度，方向，最大距离，图层
        
    }

    public void SwitchState(NPCState state)
    {
        var newState = state switch             //模式匹配(switch表达式): 根据 state 的值进行匹配
        {
            NPCState.Patrol => patrolState,     //如果 state 是 NPCState.Patrol，则返回 patrolState
            NPCState.Chase => chaseState,       //如果 state 是 NPCState.Chase，则返回 chaseState
            _ => null                           //返回空
        };

        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter(this);
    }

    #region 事件执行方法
    public void OnTakeDamage(Transform attackTrans)     //受伤  逻辑：受伤后被击退
    {
        attacker = attackTrans;
        //转身
        if (attackTrans.position.x - transform.position.x > 0 )     //攻击者位置在野猪面朝方向右侧
            transform.localScale = new Vector3(-1, 1, 1);           //调用transform组件的缩放功能(localScale)进行翻转
        if (attackTrans.position.x - transform.position.x < 0)
            transform.localScale = new Vector3(1, 1, 1);

        wait = false;               //防止等待时被攻击
        waitTimeCounter = 2;
        
        //受伤被击退
        isHurt = true;
        anim.SetTrigger("hurt");
        Vector2 dir = new Vector2(transform.position.x - attackTrans.position.x, 0).normalized;
        //normalized将这个向量归一化，使其长度为1，只保留方向信息。
        rb.velocity = new Vector2(0, rb.velocity.y);
        StartCoroutine(OnHurt(dir));    //启动携程 传递参数
        
    }

    private IEnumerator OnHurt(Vector2 dir)    //携程(IEnumerator):用于分帧执行或异步操作
    {
        rb.AddForce(dir * hurtForce, ForceMode2D.Impulse);
        //对刚体施加力(方向:dir 大小:hurtForce 类型:瞬时冲力，立即改变刚体的速度) 
        yield return new WaitForSeconds(0.45f);      //在当前帧暂停，在下一帧继续执行 可以等待固定秒数、帧数、某个函数等再执行下一步
        isHurt = false;
    }

    public void OnDie()
    {
        gameObject.layer = 2;       //改变图层 死亡时不会产生碰撞伤害
        anim.SetBool("dead",true);
        isDead = true;
    }

    public void DestroyAfterAnimation()     //动画结束后销毁
    {
        Destroy(this.gameObject);   //立即销毁当前物体
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)centerOffset + new Vector3(checkDistance*-transform.localScale.x,0), 0.2f);
    }
}
