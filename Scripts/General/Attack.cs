using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public int damage;              //伤害
    public float attackRange;       //攻击范围
    public float attackRate;        //攻击频率

    private void OnTriggerStay2D(Collider2D other)  //碰撞时的被碰撞体
    {
        other.GetComponent<Character>()?.TakeDamage(this);   //从碰撞对象上获取组件(Character)并调用(TakeDamage)方法
        //传入Damage    问号(?):判断对方有没有Damage词条，有则执行，没有则忽略 (防止空引用报错)
    }

}
