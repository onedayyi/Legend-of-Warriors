using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraCountrol : MonoBehaviour         //用于在场景切换时摄像头跟随
{
    private CinemachineConfiner2D confiner2D;
    public CinemachineImpulseSource impulseSource;      //摄像机震动
    public VoidEventSO cameraShakeEvent;

    private void Awake()
    {
        confiner2D = GetComponent<CinemachineConfiner2D>();
    }

    private void OnEnable()
    {
        cameraShakeEvent.OnEventRaised += OnCameraShakeEvent;       //订阅震动
    }

    private void OnDisable()
    {
        cameraShakeEvent.OnEventRaised -= OnCameraShakeEvent;

    }

    private void OnCameraShakeEvent()
    {
        impulseSource.GenerateImpulse();
    }

    //TOOO:场景切换后更改
    private void Start()
    {
        GetNewCameraBounds();
    }

    private void GetNewCameraBounds()
    {
        var obj = GameObject.FindGameObjectWithTag("Bounds");       //寻找tag为Bounds的物体
        if (obj == null)
            return;

        confiner2D.m_BoundingShape2D = obj.GetComponent<Collider2D>();      //赋值

        confiner2D.InvalidateCache();                       //清除缓存
    }
}
