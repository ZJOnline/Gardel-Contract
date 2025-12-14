using ETHotfix;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MistUnitHudMgr
{
    private GameObject m_hudTemplate;
    private Transform m_root;
    private GameObjectPool m_hudPool;
    private GameObjectPool m_hudItemPool;
    private Dictionary<long, MistUnitHud> m_hudDic = new Dictionary<long, MistUnitHud>();
    private Dictionary<Type, int> m_itemLoadCountDic = new Dictionary<Type, int>();
    private ResourcesComponent m_resCom;
    public MistUnitHudMgr(Transform root, GameObject hudTemplate)
    {
        m_root = root;
        m_hudPool = GameObjectPool.CreateSetActivePool("MistHudPool", root);
        m_hudItemPool = GameObjectPool.CreateSetActivePool("MistHudItemPool", root);
        m_hudTemplate = hudTemplate;
        m_resCom = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
    }

    public void Hide()
    {
        RemoveAllHuds();
    }

    public void Dispose()
    {
        foreach (var kv in m_itemLoadCountDic)
        {
            UnLoadItem(kv.Key, kv.Value);
        }
        m_itemLoadCountDic.Clear();
        m_hudPool = null;
        m_hudItemPool = null;
        m_root = null;
        m_hudTemplate = null;
        m_resCom = null;
    }

    #region Hud
    public void CreateHud(MistUnit unit)
    {
        if (unit.UseNamePlate)
        {
            MistUnitHud hud;
            if (m_hudDic.TryGetValue(unit.UnitId, out MistUnitHud value))
            {
                hud = value;
            }
            else
            {
                var go = m_hudPool.Get(m_hudTemplate, m_root);
                go.SetActive(true);
                hud = go.GetComponent<MistUnitHud>();
                hud.SetAction(OnCreateHudItem, OnRemoveHudItem);
                m_hudDic.Add(unit.UnitId, hud);
            }

            if (unit is PlayerUnit player)
            {
                hud.SetData(unit, GameDocument.Instance.MistBattleManager.GetPlayerInfo(player.PlayerId));
            }
            else
            {
                hud.SetData(unit, null);
            }


            //始终置顶玩家姓名板UI
            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                var localPlayer = GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer;
                if (localPlayer != null)
                {
                    if (m_hudDic.TryGetValue(localPlayer.UnitId, out MistUnitHud localPlayerHud))
                    {
                        localPlayerHud.gameObject.transform.SetAsLastSibling();
                    }
                }
            }
        }
    }
    public void RemoveHud(MistUnit removingUnit)
    {
        RemoveHud(removingUnit.UnitId);
    }

    private void RemoveHud(long unitId)
    {
        if (m_hudDic.TryGetValue(unitId, out MistUnitHud value))
        {
            value.Dispose();
            m_hudPool.Release(value.gameObject);
            m_hudDic.Remove(unitId);
        }
    }

    private void RemoveAllHuds()
    {
        var unitIdList = m_hudDic.Keys.ToList();
        foreach(var unitId in unitIdList)
        {
            RemoveHud(unitId);
        }
    }
    #endregion


    #region HudItem
    private MistUnitHudItem OnCreateHudItem(Type type, Transform parent)
    {
        var prefab = LoadItem(type);
        var item = m_hudItemPool.Get(prefab, parent).GetComponent<MistUnitHudItem>();
        return item;
    }

    private void OnRemoveHudItem(MistUnitHudItem hudItem)
    {
        m_hudItemPool.Release(hudItem.gameObject);
    }

    private GameObject LoadItem(Type type)
    {
        string abName = GetHudItemAbName(type);
        m_resCom.LoadBundle(abName);
        if (m_itemLoadCountDic.TryGetValue(type, out int count))
        {
            m_itemLoadCountDic[type] = count + 1;
        }
        else
        {
            m_itemLoadCountDic[type] = 1;
        }
        string path = GetHudItemAssetName(type);
        var prefab = m_resCom.GetAsset(abName, path) as GameObject;
        return prefab;
    }

    private void UnLoadItem(Type type, int count)
    {
        string abName = GetHudItemAbName(type);
        m_resCom.UnloadBundle(abName, count);
    }

    private string GetHudItemAssetName(Type type)
    {
        if (type.IsSubclassOf(typeof(MistUnitHudItem)))
        {
            return type.Name;
        }
        return string.Empty;
    }

    private string GetHudItemAbName(Type type)
    {
        return GetHudItemAssetName(type) + ProjectStringConfig.SUFFIX_UITEMPLATE;
    }
    #endregion
}
