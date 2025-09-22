using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boar : Enemy
{
    protected override void Awake()         //重写Enemy中的Awake
    {
        base.Awake();
        patrolState = new BoarPatrolState();    //创建巡逻逻辑
        chaseState = new BoarChaseState();
    }
}
