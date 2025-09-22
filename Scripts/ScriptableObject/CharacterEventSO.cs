using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event/CharacterEventSO")]
//用于在Unity编辑器的Assets菜单中创建一个新的菜单项，快速生成特定类型的 ScriptableObject 资源,特别适合用于事件系统、配置数据等场景
public class CharacterEventSO : ScriptableObject
{
    public UnityAction<Character> OnEventRaised;        //能被任何事件订阅

    public void RaiseEvent(Character character)         //触发事件并向所有订阅的事件广播
    {
        OnEventRaised?.Invoke(character);               //传出character
    }
}
