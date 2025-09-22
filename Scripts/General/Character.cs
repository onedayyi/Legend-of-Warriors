using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;       //添加事件

public class Character : MonoBehaviour
{
    [Header("基本属性")]
    public float maxHealth;
    public float currentHealth;

    [Header("受伤无敌")]
    public float invulnerableDuration;        //无敌时间 最大持续时间
    public bool invulnerable;                 //无敌状态
    private float invulnerableCounter;        //无敌时间 计时器

    public UnityEvent<Character> OnHealthChange;        //血量变化
    public UnityEvent<Transform> OnTakeDamage;      //创建事件：受伤 触发时执行受伤事件中的代码 
    public UnityEvent Ondie;    
    private void Start()
    {
        currentHealth = maxHealth;               //游戏开始 血量回满
        OnHealthChange?.Invoke(this);
    }

    private void Update()
    {
        if (invulnerable)
        {
            invulnerableCounter -= Time.deltaTime;     //无敌持续时间缩短
            if (invulnerableCounter <= 0 )              //无敌持续时间结束
            {
                invulnerable = false;                   //无敌状态结束
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)      
    {
        if (other.CompareTag("Water"))                  //碰到水后触发
        {
            //死亡、更新血量、
            currentHealth = 0;
            OnHealthChange?.Invoke(this);
            Ondie?.Invoke();
        }
    }

    public void TakeDamage(Attack attacker)     //传入Attack类型的值，并命名为attacker(攻击者)
    {
        if (invulnerable)       //无敌 不进行伤害计算
            return;
        
        if (currentHealth - attacker.damage > 0)     
        {
            currentHealth -= attacker.damage;        //每次受击当前血量减去伤害 attacker提供了伤害(damage)的数据
            TriggerInvulnerable();
            //执行受伤
            OnTakeDamage?.Invoke(attacker.transform);             //启动   传入攻击者的位置 Invoke:触发
        }
        else
        {
            currentHealth = 0;           //防止血量为负值
            //触发死亡
            Ondie?.Invoke();
        }
        
        OnHealthChange?.Invoke(this);   //传递，血量变化
    }

    private void TriggerInvulnerable()          //触发无敌
    {
        if (!invulnerable)
        {
            invulnerable = true;
            invulnerableCounter = invulnerableDuration;     //无敌持续时间 = 无敌时间上限
        } 
    }
}
