using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GPCommon;

public class PetFightUIShower : MonoBehaviour
{
    public List<int> ShowBattleSubType;
    private HashSet<int> m_hideBattleSubType = new HashSet<int>();

    public List<int> ShowBattlePlayMode;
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
            gameObject.SetActiveEx((m_hideBattleSubType.Count > 0 ? m_hideBattleSubType.Contains(battleSubType) : true) &&
                (m_hideBattlePlayMode.Count > 0 ? m_hideBattlePlayMode.Contains(battlePlayType) : true));
        }
    }

    public void InitHash()
    {
        foreach (var enumId in ShowBattleSubType)
            m_hideBattleSubType.Add(enumId);
        foreach (var playMode in ShowBattlePlayMode)
        {
            m_hideBattlePlayMode.Add(playMode);
        }
    }
#if UNITY_EDITOR
    [ContextMenu("测试")]
    public void Test()
    {
        int battleSubType = ShowBattleSubType.Count > 0 ? ShowBattleSubType[0] : int.MaxValue;
        int battlePlayMode = ShowBattlePlayMode.Count > 0 ? ShowBattlePlayMode[0] : int.MaxValue;
        Debug.LogError("battleSubType:" + battleSubType + "     battlePlayMode:" + battlePlayMode);
        foreach (var com in transform.root.GetComponentsInChildren<PetFightUIHider>(true))
        {
            com.InitHash();
            com.OnPetFightViewShow(battleSubType, battlePlayMode);
        }
    }
#endif
}
