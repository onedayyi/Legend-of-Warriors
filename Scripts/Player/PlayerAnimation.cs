using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private PhysicsCheck physicsCheck;
    private PlayerController playerController;
    

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        SetAnimation();
    }

    private void SetAnimation()             //动画控制
    {
        anim.SetFloat("velocityX", Mathf.Abs(rb.velocity.x));       //获取rb中的参数返回给动画器  取x方向速度的绝对值
        anim.SetFloat("velocityY", rb.velocity.y);
        anim.SetBool("isGround", physicsCheck.isGround);            //将物理模型的参数返回给动画器
        anim.SetBool("isDead", playerController.isDead);
        anim.SetBool("isAttack",playerController.isAttack);
        
    }

    public void PlayHurt()
    {
        anim.SetTrigger("hurt");        //触发PlayerAnimation中的hurt
    }

    public void PlayAttack()
    {
        anim.SetTrigger("attack");      //触发PlayerAnimation中的attack
    }

    
}
