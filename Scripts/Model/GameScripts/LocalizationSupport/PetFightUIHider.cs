using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GPCommon;

public class PetFightUIHider : MonoBehaviour
{
    public List<int> HideBattleSubType;
    private HashSet<int> m_hideBattleSubType = new HashSet<int>();

    public List<int> HideBattlePlayMode;
    private HashSet<int> m_hideBattlePlayMode = new HashSet<int>();


    private void Awake()
    {
        InitHash();
        EventManager.Regist(EventId.PetFightViewShowEx, OnPetFightViewShow);
    }

    private void OnDestroy()
    {
        EventManager.UnRegist(EventId.PetFightViewShowEx, OnPetFightViewShow);
    }

    public void OnPetFightViewShow(object battleSubType_obj, object battlePlayType_obj)
    {
        if (battleSubType_obj is int battleSubType && battlePlayType_obj is int battlePlayType)
        {
            gameObject.SetActiveEx(!m_hideBattleSubType.Contains(battleSubType) && !m_hideBattlePlayMode.Contains(battlePlayType));
        }
    }

    public void InitHash()
    {
        foreach (var enumId in HideBattleSubType)
            m_hideBattleSubType.Add(enumId);
        foreach (var playMode in HideBattlePlayMode)
        {
            m_hideBattlePlayMode.Add(playMode);
        }
    }
#if UNITY_EDITOR
    [ContextMenu("测试")]
    public void Test()
    {
        int battleSubType = HideBattleSubType.Count > 0 ? HideBattleSubType[0] : int.MaxValue;
        int battlePlayMode = HideBattlePlayMode.Count > 0 ? HideBattlePlayMode[0] : int.MaxValue;
        Debug.LogError("battleSubType:" + battleSubType + "     battlePlayMode:" + battlePlayMode);
        foreach (var com in transform.root.GetComponentsInChildren<PetFightUIHider>(true))
        {
            com.InitHash();        
            com.OnPetFightViewShow(battleSubType, battlePlayMode);
        }
    }
#endif
}
