using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheck : MonoBehaviour
{
    public CapsuleCollider2D coll;


    [Header("检测参数")]
    public bool manual;                 //手动调整  墙体检测
    public Vector2 bottomOffset;        //脚底的位移偏移
    public Vector2 leftOffset;          //左偏移
    public Vector2 rightOffset;           //右偏移
    public float checkRaduis;           //检测半径
    public LayerMask groundLayer;       //地面图层
    
    [Header("状态")]
    public bool isGround;
    public bool touchLeftWall;          //检测左边的墙壁
    public bool touchRightWall;         //检测右边的墙壁
    
    
    private void Awake()
    {
        coll = GetComponent<CapsuleCollider2D>();

        if(!manual)         //自动调整墙体检测
        {
            rightOffset = new Vector2((coll.bounds.size.x + coll.offset.x) / 2, coll.bounds.size.y / 2);
            leftOffset = new Vector2(-rightOffset.x, rightOffset.y);
        }
    }

    private void Update()
    {
        Check();
    }
    public void Check()
    {
        
        //检测地面
        isGround = Physics2D.OverlapCircle((Vector2)transform.position + new Vector2(bottomOffset.x * transform.localScale.x,bottomOffset.y), checkRaduis, groundLayer);   
        //以人物的移动点为中心,检测半径(checkRaduis)内的某个物体(groundLayer 地面图层)

        //墙体判断
        touchLeftWall = Physics2D.OverlapCircle((Vector2)transform.position + new Vector2(leftOffset.x ,leftOffset.y) , checkRaduis, groundLayer);        //左墙体
        touchRightWall = Physics2D.OverlapCircle((Vector2)transform.position + new Vector2(rightOffset.x, rightOffset.y), checkRaduis, groundLayer);      //右墙体
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(bottomOffset.x * transform.localScale.x,bottomOffset.y) , checkRaduis);     //画圈辅助理解地面检测
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(leftOffset.x,leftOffset.y), checkRaduis);
        Gizmos.DrawWireSphere((Vector2)transform.position + new Vector2(rightOffset.x,leftOffset.y), checkRaduis);
    }
}
