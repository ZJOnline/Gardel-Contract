using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using GameCore.Utils;
using System.Collections.Generic;
using UnityEngine;

public class LiveUnitHudCtrl : LiveUnitCtrlBase
{
    public enum VisibleSwitch
    {
        OwnerVisible,
        BattleFinish,
        OnBorn,
        OnKill,
        DarkScreen,
        Newbee,
    }

    private FightCamera _fightCamera;
    private Camera _uiCamera;
    private GameObject _parent;
    private RectTransform _parentRt;
    private GameObject _hudItemRoot;
    private RectTransform _hudItemRootRt;
    private Dictionary<HudItemType, BaseHudItem> _hudItemDic;
    private float _totalOffset;
    private bool _isInit;
    private HashSet<VisibleSwitch> _visibleHash = new HashSet<VisibleSwitch>();

    private readonly Vector3 HudPosOffset = new Vector3(0, -0.25f, 0);

    public LiveUnitHudCtrl(UnitBase unit) : base(unit)
    {
        _uiCamera = FightViewer.UICamera;
        _fightCamera = FightViewer.FightCamera;
        _parent = HudItemUtil.GetHudRoot();
        _parentRt = _parent.GetComponent<RectTransform>();
        _hudItemDic = new Dictionary<HudItemType, BaseHudItem>();
    }

    public override void OnReset()
    {
        _totalOffset = 0;
        (UnitLive.LogicObject as LogicLiveObject).EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnOwnerKilled);
        EventManager.Regist(ETModel.EventId.BattleResult, OnBattleResult);
    }

    public override void OnDispose()
    {
        _isInit = false;
        (UnitLive.LogicObject as LogicLiveObject).EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnOwnerKilled);
        EventManager.UnRegist(ETModel.EventId.BattleResult, OnBattleResult);
        _visibleHash.Clear();
        foreach (var hudItem in _hudItemDic.Values)
        {
            hudItem.Dispose();
        }
        _hudItemDic.Clear();
        if (_hudItemRoot)
        {
            GameObject.Destroy(_hudItemRoot);
            _hudItemRoot = null;
            _hudItemRootRt = null;
        }
    }

    public override void OnUpdate(float deltaTime)
    {
        if (!_isInit)
            return;
        UpdateRootPos();
        foreach (var hudItem in _hudItemDic.Values)
        {
            hudItem.Update(deltaTime);
        }
    }

    private void CreateRoot()
    {
        if (_hudItemRoot == null)
        {
            _hudItemRoot = GameObjectUtil.AddChild(_parent);
            _hudItemRootRt = _hudItemRoot.AddComponent<RectTransform>();
#if UNITY_EDITOR
            _hudItemRoot.name = $"Hud_({UnitLive.Gid})";
#endif
        }

        if (Unit is UnitPet unitPet && !unitPet.LogicLiveObject.IsBorn
            || Unit is UnitSummon unitSummon && !unitSummon.LogicLiveObject.IsBorn)
        {
            SetVisible(VisibleSwitch.OnBorn, false);
        }
        else
        {
            SetVisible(VisibleSwitch.OnBorn, true);
        }
    }

    private void UpdateRootPos()
    {
        if (_hudItemRootRt != null)
        {
            var worldPos = UnitLive.GetHudPoint().position + HudPosOffset;
            var screenPos = _fightCamera.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRt, screenPos, _uiCamera, out Vector2 LocalPos);
            _hudItemRootRt.anchoredPosition = LocalPos;
        }
    }


    public void SetVisible(VisibleSwitch type, bool isVisible)
    {
        if (isVisible)
        {
            _visibleHash.Remove(type);
        }
        else
        {
            _visibleHash.Add(type);
        }
        UpdateVisible();
    }

    private void UpdateVisible()
    {
        _hudItemRoot?.SetActive(_visibleHash.Count == 0);
    }

    private BaseHudItem InitHudItem(HudItemType hudItemType)
    {
        BaseHudItem hudItem;
        if (!_hudItemDic.TryGetValue(hudItemType, out hudItem))
        {
            hudItem = HudItemUtil.CreateHudItem(hudItemType);
            _hudItemDic.Add(hudItemType, hudItem);
            hudItem.Init(this, _hudItemRoot, hudItemType, _totalOffset);
            _totalOffset += hudItem.GetHeight();
        }
        return hudItem;
    }


    public void InitHudCtrl()
    {
        _isInit = true;
        CreateRoot();
        InitFinalSkillCD();
        UpdateHp(true);
        ShowMark();

        UpdateRootPos();
    }


    private void RemoveHudItem(HudItemType type)
    {
        if (_hudItemDic.TryGetValue(type, out BaseHudItem value))
        {
            value.Dispose();
            _hudItemDic.Remove(type);
        }
    }

    public void UpdateHp(bool isInit = false)
    {
        var hudItem = InitHudItem(HudItemType.Hp) as HudItemHp;
        hudItem.Refresh();
    }

    private void InitFinalSkillCD()
    {
        if (UnitLive.UnitType != UnitType.Basement && UnitLive.LogicLiveObject.GetUltimateSkill() != null)
        {
            var hudItem = InitHudItem(HudItemType.FinalSkillCD) as HudItemFinalSkillCD;
        }
    }

    private async void ShowMark()
    {
        if (UnitLive.UnitType == UnitType.Pet)
        {
            var hudItem = InitHudItem(HudItemType.Mark);
            await 4f;
            hudItem.Dispose();
            _hudItemDic.Remove(HudItemType.Mark);
        }
    }

    private void OnOwnerKilled(LogicLiveObject logicLiveObject)
    {
        SetVisible(VisibleSwitch.OnKill, false);
    }

    private void OnBattleResult()
    {
        SetVisible(VisibleSwitch.OnKill, false);
    }
}
