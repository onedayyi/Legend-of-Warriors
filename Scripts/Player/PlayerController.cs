using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    
    public PlayerInputControl inputControl;
    private Rigidbody2D rb;              //实体
    public Vector2 inputDirection;      //输入的方向
    public PhysicsCheck physicsCheck;
    private PlayerAnimation playerAnimation;
    private CapsuleCollider2D coll;

    [Header("基本参数")]
    public float speed;
    public float jumpForce;
    public float hurtForse;
    

    [Header("状态")]
    public bool isHurt;
    public bool isDead;
    public bool isAttack;

    [Header("物理材质")]
    public PhysicsMaterial2D nomel;
    public PhysicsMaterial2D wall;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();   //获取私有组件
        physicsCheck = GetComponent<PhysicsCheck>();    //获取其他代码中的变量
        coll = GetComponent<CapsuleCollider2D>();
        inputControl = new PlayerInputControl();
        playerAnimation = GetComponent<PlayerAnimation>();

        //跳跃
        inputControl.GamePlay.Jump.started += Jump;     //注册事件Jump

        //攻击
        inputControl.GamePlay.Attack.started += PlayerAttack;
    }

    

    private void OnEnable()
    {
        inputControl.Enable();
    }

    private void OnDisable()
    {
        inputControl.Disable();
    }
    private void Update()
    {
        inputDirection = inputControl.GamePlay.Move.ReadValue<Vector2>();       //用inputSystem控制人物的移动

        CheckState();
    }

    private void FixedUpdate()      //无论设备运行速度，以固定频率执行
    {
        if(!isHurt && !isAttack)
            Move();
            Flip();
        
    }

    //测试
    //private void OnTriggerStay2D(Collider2D other)      //当两个碰撞器接触时一直触发
    //{
    //    Debug.Log(other.name);
    //}

    private void Move()
    {
        //人物移动
        rb.velocity = new Vector2(inputDirection.x * speed * Time.deltaTime,rb.velocity.y); //速度=输入的方向*速度量*时间

        
    }

    private void Flip()
    {
        int faceDir = (int)transform.localScale.x;      //将小数类型(float)强制转换为整数(int)

        //翻转
        if (inputDirection.x > 0)       //输入的水平方向(D)大于0    
            faceDir = 1;                //玩家朝向为正方向(右),实现翻转
        if (inputDirection.x < 0)
            faceDir = -1;

        transform.localScale = new Vector3(faceDir, 1, 1);
    }

    private void Jump(InputAction.CallbackContext obj)
    {
        //Debug.Log("jump");
        if (physicsCheck.isGround)  //判断是否在地面
            rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);

    }

    private void PlayerAttack(InputAction.CallbackContext obj)
    {
        playerAnimation.PlayAttack();       //调用动画控制器中的PlayerAttack
        isAttack = true;
        

    }

    public void GetHurt(Transform attacker)
    {
        isHurt = true;
        rb.velocity = Vector2.zero;         //玩家速度变为0
        Vector2 dir = new Vector2((transform.position.x - attacker.position.x),0).normalized;   //判断敌人和玩家的相对位置

        rb.AddForce(dir * hurtForse, ForceMode2D.Impulse);              //给玩家一个力，方向与攻击者相反，大小与玩家相对位置有关
    }

    public void PlayerDead()
    {
        isDead = true;
        inputControl.GamePlay.Disable();        //关闭玩家行动
    }

    private void CheckState()
    {
        coll.sharedMaterial = physicsCheck.isGround ? nomel : wall;
    }
}
