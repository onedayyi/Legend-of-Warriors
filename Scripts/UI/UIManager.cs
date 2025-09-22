using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("事件监听")]
    public CharacterEventSO healthEvent;
    public PlayerStatBar playerStatBar;

    private void OnEnable()
    {
        healthEvent.OnEventRaised += OnHealthEvent;         //OnHealthEvent函数订阅(监听)事件OnEventRaised
    }

    private void OnDisable()
    {
        healthEvent.OnEventRaised -= OnHealthEvent;         //取消订阅
    }

    private void OnHealthEvent(Character character)
    {
        var persentage = character.currentHealth / character.maxHealth;  //当前生命值与最大生命的百分比
        playerStatBar.OnHealthChange(persentage);           //将persentage传入OnHealthChange
    }

}
