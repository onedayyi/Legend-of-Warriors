using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sign : MonoBehaviour       //判断箱子能否打开
{
    private PlayerInputControl playerInput;
    private Animator anim;
    public Transform playerTrans;
    public GameObject signSprite;
    private bool canPress;
    private Ilnteractable targetItem;

    private void Awake()
    {
        //anim = GetComponentInChildren<Animator>();
        anim = signSprite.GetComponent<Animator>();           //获取signSprite上的子组件

        playerInput = new PlayerInputControl();
        playerInput.Enable();
    }

    private void OnEnable()
    {
        playerInput.GamePlay.Confim.started += OnConfirm;
    }

    

    private void Update()
    {
        signSprite.SetActive(canPress);             //控制互动标识显示
        signSprite.transform.localScale = playerTrans.localScale;       //跟随人物缩放 让标识保持不动
    }

    private void OnConfirm(InputAction.CallbackContext obj)
    {
        if(canPress)
        {
            targetItem.TriggerAction();
            GetComponent<AudioDefination>()?.PlayAudioClip();       //播放音效
        }
    }

    private void OnTriggerStay2D(Collider2D other)          //开始碰撞到触发器时
    {
        if (other.CompareTag("Interactable"))               
        {
            canPress = true;
            targetItem = other.GetComponent<Ilnteractable>();       //获取碰撞对象的Ilnteractable组件
        }
        else
        {
            canPress = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)          //离开触发器时
    {
            canPress = false;
    }
}
