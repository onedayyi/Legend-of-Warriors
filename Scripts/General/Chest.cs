using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, Ilnteractable
{
    private SpriteRenderer spriteRenderer;          //精灵的显示
    public Sprite openSprite;       //打开宝箱
    public Sprite closeSprite;      //关闭宝箱
    public bool isDone;             //互动

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        spriteRenderer.sprite = isDone? openSprite : closeSprite;
    }
    public void TriggerAction()
    {
        Debug.Log("Open Chest");
        if (!isDone)
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        spriteRenderer.sprite = openSprite;
        isDone = true;
        this.gameObject.tag = "Untagged";           //改变宝箱的tag 隐藏可互动标识
    }
}
