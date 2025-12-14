using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using GameCore.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHud : MonoBehaviour
{
    private Transform _trans;

    private Func<Type, Transform, MistUnitHudItem> _onCreate;
    private Action<MistUnitHudItem> _onRemove;

    private Dictionary<Type, MistUnitHudItem> _itemDic = new Dictionary<Type, MistUnitHudItem>();
    private Dictionary<MistUnitHudItemAnchor, CinemaCameraUITracker> _anchorDic = new Dictionary<MistUnitHudItemAnchor, CinemaCameraUITracker>();

    BattlePlayerInfo m_playerInfo;
    MistUnit m_unit;

    private bool _isDispose = true;

    private void Awake()
    {
        _trans = transform;
    }

    private void OnDisable()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (!_isDispose)
        {
            _isDispose = true;
            RemoveAllHudItems();
            m_unit = null;
            m_playerInfo = null;
        }
    }

    public void SetAction(Func<Type, Transform, MistUnitHudItem> onCreate, Action<MistUnitHudItem> onRemove)
    {
        _onCreate = onCreate;
        _onRemove = onRemove;
    }


    public void SetData(MistUnit unit, BattlePlayerInfo playerInfo)
    {
        _isDispose = false;
        m_unit = unit;
        if (m_unit is PlayerUnit)
        {
            m_playerInfo = playerInfo;
        }
        RefreshAllAnchors();
        InitAllHudItems();
    }


    #region Layout
    private void RefreshAllAnchors()
    {
        foreach (var kv in _anchorDic)
        {
            RefreshTracker(kv.Key, kv.Value);
        }
    }

    private Transform GetAnchor(MistUnitHudItemAnchor anchorEnum)
    {
        if (!_anchorDic.TryGetValue(anchorEnum, out CinemaCameraUITracker tracker))
        {
            var go = GameObjectUtil.AddChild(gameObject);
            tracker = go.AddComponent<CinemaCameraUITracker>();
            _anchorDic[anchorEnum] = tracker;
            RefreshTracker(anchorEnum, tracker);
            if (anchorEnum != MistUnitHudItemAnchor.Center)
            {
                var layout = go.AddComponent<VerticalLayoutGroup>();
                var rectTrans = go.GetComponent<RectTransform>();
                layout.spacing = 1;
                layout.childControlHeight = false;
                layout.childControlWidth = false;
                layout.childForceExpandHeight = false;
                layout.childForceExpandWidth = false;
                if (anchorEnum == MistUnitHudItemAnchor.Top)
                {
                    layout.childAlignment = TextAnchor.LowerCenter;
                    rectTrans.pivot = new Vector2(0.5f, 0);
                    rectTrans.sizeDelta = new Vector2(100, 300);
                }
                else if (anchorEnum == MistUnitHudItemAnchor.Bottom)
                {
                    layout.childAlignment = TextAnchor.UpperCenter;
                    rectTrans.pivot = new Vector2(0.5f, 1);
                    rectTrans.sizeDelta = new Vector2(100, 300);
                }
            }
#if UNITY_EDITOR
            go.name = anchorEnum.ToString();
#endif
        }
        return tracker.transform;
    }

    private void RefreshTracker(MistUnitHudItemAnchor anchorEnum, CinemaCameraUITracker tracker)
    {
        var viewer = MistBattleEnvironment.Instance.GetViewerByUnit(m_unit);
        if (viewer != null)
        {
            tracker.trackTarget = viewer.transform;
            tracker.UICamera = MistBattleEnvironment.UICamera;
            tracker.worldCamera = MistBattleEnvironment.MistCamera;
            tracker.Offset = GetAnchorOffset(anchorEnum);
        }
    }

    private Vector2 GetAnchorOffset(MistUnitHudItemAnchor anchorEnum)
    {
        float height = m_unit.Height;
        float halfHeight = m_unit.Height * 0.5f;
        float offsetY = 0;
        if (m_unit.Pivot == MistUnit.MistUnitPivotEnum.Bottom)
        {
            switch (anchorEnum)
            {
                case MistUnitHudItemAnchor.Top:
                    offsetY = height;
                    break;
                case MistUnitHudItemAnchor.Bottom:
                    offsetY = 0;
                    break;
                case MistUnitHudItemAnchor.Center:
                    offsetY = halfHeight;
                    break;
            }
        }
        else
        {
            switch (anchorEnum)
            {
                case MistUnitHudItemAnchor.Top:
                    offsetY = halfHeight;
                    break;
                case MistUnitHudItemAnchor.Bottom:
                    offsetY = -halfHeight;
                    break;
                case MistUnitHudItemAnchor.Center:
                    offsetY = 0;
                    break;
            }
        }
        return new Vector2(0, offsetY);
    }


    private void UpdateLayout(MistUnitHudItemAnchor anchorEnum)
    {
        List<MistUnitHudItem> list = _itemDic.Values.Where(item1 => item1.AnchorType == anchorEnum).OrderByDescending(item2 => item2.Priority).ToList();
        MistUnitHudItem item = null;
        for (var i = 0; i < list.Count; i++)
        {
            item = list[i];
            item.SetSiblingIndex(i);
        }
    }
    #endregion


    private T GetHudItem<T>(bool isLayout = true) where T : MistUnitHudItem
    {
        Type type = typeof(T);
        T hudItem = null;
        if (_itemDic.TryGetValue(type, out MistUnitHudItem item))
        {
            hudItem = (T)item;
        }
        else
        {
            hudItem = CreateHudItem<T>(isLayout);
        }
        hudItem.Reactive(m_unit);
        return hudItem;
    }

    private T CreateHudItem<T>(bool isLayout = true) where T : MistUnitHudItem
    {
        Type type = typeof(T);
        var item = _onCreate(type, _trans);
        item.transform.SetParent(GetAnchor(item.AnchorType));
        _itemDic.Add(type, item);
        if (isLayout)
        {
            UpdateLayout(item.AnchorType);
        }
        return (T)item;
    }

    private void RemoveHudItem(Type type, bool isLayout = true)
    {
        if (_itemDic.TryGetValue(type, out MistUnitHudItem item))
        {
            _itemDic.Remove(type);
            _onRemove(item);
            if (isLayout)
            {
                UpdateLayout(item.AnchorType);
            }
            item.Dispose();
        }
    }

    private void RemoveHudItem<T>() where T : MistUnitHudItem
    {
        RemoveHudItem(typeof(T));
    }

    private void RemoveHudItem(MistUnitHudItem item)
    {
        RemoveHudItem(item.GetType());
    }
    private void RemoveAllHudItems()
    {
        UnRegistEvent();
        var types = _itemDic.Keys.ToList();
        foreach (var type in types)
        {
            RemoveHudItem(type, false);
        }
    }


    private void InitAllHudItems()
    {
        RegistEvent();

        switch (m_unit.UnitType)
        {
            case MistUnitTypeEnum.MutPlayer:
                InitPlayerName(m_playerInfo);
                InitNewTitle(m_playerInfo.NewTitleId);
                UpdateBossRemainUI(false);
                UpdateCastBuff(false);
                UpdateBeWanted(false);
                UpdateLavaBadge(false);
                break;
            case MistUnitTypeEnum.MutBuilding:
                BuildingUnit build = m_unit as BuildingUnit;
                InitBuildingPower(build);
                break;
            case MistUnitTypeEnum.MutSelfChooseBox:
                UpdateLeftChooseTimes(false);
                break;
            case MistUnitTypeEnum.MutWolf:
            case MistUnitTypeEnum.MutDeer:
                UpdateEnmityState(false);
                break;
            case MistUnitTypeEnum.MutNpc:
                UpdateTaskState(false);
                break;
            case MistUnitTypeEnum.MutSealColumn:
                UpdateSealColumnState(false);
                break;
            case MistUnitTypeEnum.MutClientUnit:
                MistClientUnit clientUnit = m_unit as MistClientUnit;
                MistClientUnitTypeEnum clientType = clientUnit.ClientType;
                if (clientType == MistClientUnitTypeEnum.McutNewbieTaskNpc)
                {
                    RefreshNewbieTaskState(false);
                }
                break;
        }


        InitName();
        InitTaskUnitFlag();
        UpdateHpBar(false);
        UpdateLifeTimeBar(false);
        UpdateRebornCountDown(false);
        InitStamina();
        UpdateLayout(MistUnitHudItemAnchor.Top);
        UpdateLayout(MistUnitHudItemAnchor.Bottom);
    }

    private void RegistEvent()
    {
        if (m_unit is PlayerUnit playerUnit)
        {
            playerUnit.BuffSlot.OnBuffAdded += BuffSlot_OnBuffAdded;
            playerUnit.BuffSlot.OnBuffRemove += BuffSlot_OnBuffRemove;
            playerUnit.OnItemUsed += PlayerUnit_OnItemUsed;
            playerUnit.InCobWebStateChanged += UpdateCobWebTip;
            EventManager.Regist(EventId.OnMistLavaBadgeCombine, OnMistLavaBadgeCombine);
        }
        else if (m_unit is NewbieTaskNpcUnit npcUnit)
        {
            npcUnit.OnTaskStateChange += OnNewbieTaskStateChange;
        }
        m_unit.OnShowText += ShowEmoji;
        m_unit.OnPropertyChangedEvent += OnPropertyChange;
    }

    private void UnRegistEvent()
    {
        if (m_unit is PlayerUnit playerUnit)
        {
            playerUnit.BuffSlot.OnBuffAdded -= BuffSlot_OnBuffAdded;
            playerUnit.BuffSlot.OnBuffRemove -= BuffSlot_OnBuffRemove;
            playerUnit.OnItemUsed -= PlayerUnit_OnItemUsed;
            playerUnit.InCobWebStateChanged -= UpdateCobWebTip;
            EventManager.UnRegist(EventId.OnMistLavaBadgeCombine, OnMistLavaBadgeCombine);
        }
        else if (m_unit is NewbieTaskNpcUnit npcUnit)
        {
            npcUnit.OnTaskStateChange -= OnNewbieTaskStateChange;
        }
        m_unit.OnShowText -= ShowEmoji;
        m_unit.OnPropertyChangedEvent -= OnPropertyChange;
    }

    private void OnPropertyChange(MistUnitPropTypeEnum propType, long oldValue, long newValue)
    {
        switch (propType)
        {
            case MistUnitPropTypeEnum.MuptLifeTime:
            case MistUnitPropTypeEnum.MuptDeadTimeStamp:
            case MistUnitPropTypeEnum.MuptLifeState:
                UpdateLifeTimeBar(true);
                UpdateHpBar(true);
                UpdateRebornCountDown(true);
                UpdateSealColumnState(true);
                break;
            case MistUnitPropTypeEnum.MuptEnmityState:
                UpdateEnmityState(true);
                break;
            case MistUnitPropTypeEnum.MuptCanAcceptNpcTask:
                UpdateTaskState(true);
                break;
            case MistUnitPropTypeEnum.MuptSealColumnState:
                UpdateSealColumnState(true);
                break;
            case MistUnitPropTypeEnum.MuptSelfChooseBoxChooseTimes:
                UpdateLeftChooseTimes(true);
                break;
            case MistUnitPropTypeEnum.MuptLavaBadgeCount:
                UpdateLavaBadge(true);
                break;
        }
    }

    private void InitPlayerName(BattlePlayerInfo playerInfo)
    {
        GetHudItem<MistUnitHudItem_PlayerName>(false).SetData(playerInfo);
    }

    private void InitNewTitle(int newTitleId)
    {
        if (newTitleId > 0)
        {
            GetHudItem<MistUnitHudItem_NewTitle>(false).SetTitle(newTitleId);
        }
    }

    private void InitBuildingPower(BuildingUnit build)
    {
        var conf = MistBattleEnvironment.ExcelGetter.GetExcelData<MistWorldMapConfig>()["mapid"][build.EnteringMap];
        if (conf != null)
        {
            GetHudItem<MistUnitHudItem_BuildingPower>(false).SetPower(conf.battlepower.ToKMStringMono());
        }
    }


    private void InitName()
    {
        string colorName = m_unit.ColorName;
        if (!string.IsNullOrEmpty(colorName))
        {
            GetHudItem<MistUnitHudItem_Name>(false).SetName(colorName);
        }
    }

    private void InitTaskUnitFlag()
    {
        if (m_unit.IsGuideTaskUnit)
        {
            GetHudItem<MistUnitHudItem_Effect>(false).SetEffect("ui_xinshouyindao_new_02");
        }
    }

    private void ShowEmoji(int emojiId, float hideTime)
    {
        GetHudItem<MistUnitHudItem_EmojiBord>().ShowEmoji(emojiId, hideTime);
    }


    private void PopFloatText(string text)
    {
        GetHudItem<MistUnitHudItem_FloatText>().SetFloatContent(text);
    }

    private void BuffSlot_OnBuffAdded(Buff newBuff)
    {
        if (newBuff.ShowText)
        {
            var buffName = MistBattleEnvironment.LocalStringGetter(newBuff.BuffNameId);
            PopFloatText(buffName);
        }
        switch (newBuff.BuffId)
        {
            case MistBuffId.BOSS_KEY:
                UpdateBossRemainUI(true);
                break;
            case MistBuffId.BE_WANTED:
                UpdateBeWanted(true);
                break;
        }
        UpdateCastBuff(true);
    }

    private void BuffSlot_OnBuffRemove(Buff removeBuff)
    {
        switch (removeBuff.BuffId)
        {
            case MistBuffId.BOSS_KEY:
                UpdateBossRemainUI(true);
                break;
            case MistBuffId.BE_WANTED:
                UpdateBeWanted(true);
                break;
        }
        UpdateCastBuff(true);
    }

    private void PlayerUnit_OnItemUsed(int usedItemId)
    {
        var itemConfig = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistItem>()["itemid"][usedItemId];
        if (itemConfig != null)
        {
            var itemName = MistBattleEnvironment.LocalStringGetter(itemConfig.itemname);
            PopFloatText(itemName);
            if (m_unit.IsLocalUnit)
            {
                AudioPlayer.PlaySFX(itemConfig.usingsound, false);
            }
        }
    }

    private void UpdateCobWebTip()
    {
        if (m_unit.IsLocalUnit && m_unit is PlayerUnit player)
        {
            if (player.InCobWeb)
            {
                PopFloatText(MistBattleEnvironment.LocalStringGetter(2490));
            }
        }
    }

    private void OnMistLavaBadgeCombine(object data)
    {
        if (m_unit.IsLocalUnit)
        {
            int rewardId = (int)data;
            GetHudItem<MistUnitHudItem_BadgeCombine>().Show(rewardId, RemoveBadgeCombine);
        }
    }

    private void RemoveBadgeCombine()
    {
        RemoveHudItem<MistUnitHudItem_BadgeCombine>();
    }

    private void OnNewbieTaskStateChange()
    {
        RefreshNewbieTaskState(true);
    }

    private void RefreshNewbieTaskState(bool isLayout)
    {
        bool isShow = MistBattleEnvironment.Instance.CanShowNbNpcDynamicBtn();
        if (isShow)
        {
            GetHudItem<MistUnitHudItem_Effect>(isLayout).SetEffect("ui_xinshouyindao_new_02");
        }
        else
        {
            RemoveHudItem<MistUnitHudItem_Effect>();
        }
    }

    private void UpdateBossRemainUI(bool isLayout)
    {
        if (m_unit is PlayerUnit player)
        {
            if (player.IsBossWaiting)
            {
                GetHudItem<MistUnitHudItem_KeyCountDown>(isLayout);
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_KeyCountDown>();
            }
        }
    }

    private void UpdateBeWanted(bool isLayout)
    {
        if (m_unit is PlayerUnit player)
        {
            if (player.BeWanted)
            {
                GetHudItem<MistUnitHudItem_BeWanted>(isLayout);
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_BeWanted>();
            }
        }
    }

    private void UpdateLavaBadge(bool isLayout)
    {
        if (m_unit is PlayerUnit player)
        {
            int count = player.LavaBadgeCount;
            if (player.LavaBadgeCount > 0)
            {
                GetHudItem<MistUnitHudItem_LavaBadge>(isLayout).SetCount(count);
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_LavaBadge>();
            }
        }
    }

    private void UpdateCastBuff(bool isLayout)
    {
        if (m_unit is PlayerUnit player)
        {
            if (player.BuffSlot.ProgressBuff == null)
            {
                RemoveHudItem<MistUnitHudItem_CasterBar>();
            }
            else
            {
                GetHudItem<MistUnitHudItem_CasterBar>(isLayout);
            }
        }
    }

    private void UpdateHpBar(bool isLayout)
    {
        if (MistBattleEnvironment.Instance.MapRule != ETModel.Proto.EnumMistRuleKind.EmrkCommon
                  && MistBattleEnvironment.Instance.MapRule != EnumMistRuleKind.EmrkNewbee)
            return;
        if (m_unit.MaxHp > 0 && m_unit.LifeState == LifeStateEnum.LseSurvival)
        {
            GetHudItem<MistUnitHudItem_HpBar>(isLayout);
        }
        else
        {
            RemoveHudItem<MistUnitHudItem_HpBar>();
        }
    }

    private void UpdateRebornCountDown(bool isLayout)
    {
        if (m_unit.LifeState == LifeStateEnum.LseDead && m_unit.DeadTimeStamp > 0 && m_unit.RebornTime > 0)
        {
            GetHudItem<MistUnitHudItem_RebornCountDown>(isLayout);
        }
        else
        {
            RemoveHudItem<MistUnitHudItem_RebornCountDown>();
        }
    }

    private void UpdateLifeTimeBar(bool isLayout)
    {
        if (m_unit.IsShowLifeTimerBar && m_unit.LifeState != LifeStateEnum.LseDead && m_unit.LifeTime > 0 && m_unit.DeadTimeStamp > 0)
        {
            GetHudItem<MistUnitHudItem_LifeTimeBar>(isLayout);
        }
        else
        {
            RemoveHudItem<MistUnitHudItem_LifeTimeBar>();
        }
    }

    private void InitStamina()
    {
        int needStamina = m_unit.NeedStamina;
        if (needStamina > 0 && m_unit.UnitTypeConfig.isshowstamina)
        {
            GetHudItem<MistUnitHudItem_Stamina>(false).SetStamina(needStamina);
        }
    }

    private void UpdateEnmityState(bool isLayout)
    {
        EnumMistWolfState state = m_unit.EnmityState;
        if (state >= EnumMistWolfState.EmwsFury)
        {
            GetHudItem<MistUnitHudItem_Effect>(isLayout).SetEffect("mist_new_gantanhao_2");
        }
        else if (state == EnumMistWolfState.EmwsWarning)
        {
            GetHudItem<MistUnitHudItem_Effect>(isLayout).SetEffect("mist_new_gantanhao_1");
        }
        else
        {
            RemoveHudItem<MistUnitHudItem_Effect>();
        }
    }

    private void UpdateTaskState(bool isLayout)
    {
        if (m_unit is NPCUnit npc)
        {
            if (npc.CanAcceptNpcTask)
            {
                GetHudItem<MistUnitHudItem_Effect>(isLayout).SetEffect("mist_new_duihua_01");
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_Effect>();
            }
        }
    }

    private void UpdateSealColumnState(bool isLayout)
    {
        if (m_unit is SealColumnUnit sealColumnUnit)
        {
            if (sealColumnUnit.LifeState == LifeStateEnum.LseSurvival && !sealColumnUnit.IsLight)
            {
                GetHudItem<MistUnitHudItem_Effect>(isLayout).SetEffect("mist_new_gantanhao_1");
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_Effect>();
            }
        }
    }

    private void UpdateLeftChooseTimes(bool isLayout)
    {
        if (m_unit is SelfChooseBoxUnit chooseBoxUnit)
        {
            if (chooseBoxUnit.LeftTimes > 0)
            {
                GetHudItem<MistUnitHudItem_LeftTimes>(isLayout).SetLeftTimes(chooseBoxUnit.LeftTimes);
            }
            else
            {
                RemoveHudItem<MistUnitHudItem_LeftTimes>();
            }
        }
    }


}
