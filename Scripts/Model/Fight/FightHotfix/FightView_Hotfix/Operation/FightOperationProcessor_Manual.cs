using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FightOperationProcessor_Manual : FightOperationProcessor
{
    private bool _canManual;
    private PetRange _petRange;
    private PlayerSkillRange _playerSkillRange;
    private List<LogicLiveObject> _skillSelectList = new List<LogicLiveObject>();

    public FightOperationProcessor_Manual(BattleLogic battleLogic, CampEnum camp) : base(battleLogic, camp)
    {
        _canManual = _battleLogic.CanManual(_camp);
        if (_canManual)
        {
            EventManager.Regist(EventId.FightBeginDragCard, OnBeginDragPet);
            EventManager.Regist(EventId.FightEndDragCard, OnEndDragPet);
            EventManager.Regist(EventId.FightDragCard, OnDragPet);
            EventManager.Regist(EventId.FightCancelDragCard, OnCancelDragPet);
            EventManager.Regist(EventId.FightClickCard, OnClickDropPet);

            EventManager.Regist(EventId.FightBeginDragPlayerSkill, OnBeginDragPlayerSkill);
            EventManager.Regist(EventId.FightEndDragPlayerSkill, OnEndDragPlayerSkill);
            EventManager.Regist(EventId.FightDragPlayerSkill, OnDragPlayerSkill);
            EventManager.Regist(EventId.FightCancelDragPlayerSkill, OnCancelDragPlayerSkill);

            EventManager.Regist(EventId.RequestUseAssistance, OnUseAssistance);
            EventManager.Regist(EventId.ManualUsePetUltimateSkill, OnUsePetUltimateSkill);
        }

        EventManager.Regist(EventId.BattleResultCMD, OnBattleResultCMD);
    }

    public override void Dispose()
    {
        DisposePetRange();
        DisposeSkillRange();

        if (_canManual)
        {
            EventManager.UnRegist(EventId.FightBeginDragCard, OnBeginDragPet);
            EventManager.UnRegist(EventId.FightEndDragCard, OnEndDragPet);
            EventManager.UnRegist(EventId.FightDragCard, OnDragPet);
            EventManager.UnRegist(EventId.FightCancelDragCard, OnCancelDragPet);
            EventManager.UnRegist(EventId.FightClickCard, OnClickDropPet);

            EventManager.UnRegist(EventId.FightBeginDragPlayerSkill, OnBeginDragPlayerSkill);
            EventManager.UnRegist(EventId.FightEndDragPlayerSkill, OnEndDragPlayerSkill);
            EventManager.UnRegist(EventId.FightDragPlayerSkill, OnDragPlayerSkill);
            EventManager.UnRegist(EventId.FightCancelDragPlayerSkill, OnCancelDragPlayerSkill);

            EventManager.UnRegist(EventId.RequestUseAssistance, OnUseAssistance);
            EventManager.UnRegist(EventId.ManualUsePetUltimateSkill, OnUsePetUltimateSkill);
        }
        EventManager.UnRegist(EventId.BattleResultCMD, OnBattleResultCMD);


        base.Dispose();
    }


    private void OnBeginDragPet(object data)
    {
        string id = data.ToString();
        ShowPetRange(id);
    }

    private void OnEndDragPet(object data)
    {
        HidePetRange();

        string id = data.ToString();
        Vector3 dropPos = GetDropPos();
        DropPet(id, dropPos.ViewPosToLogicPos());
    }

    private void OnCancelDragPet()
    {
        HidePetRange();
    }

    private void OnDragPet(object data)
    {
        string id = data.ToString();
        LogicPetData petData = _battleLogic.GetRemainCard(_camp, id);
        if (petData == null)
        {
            HidePetRange();
            return;
        }

        if (_petRange != null)
        {
            var clickPos = GetClickPos();
            Vector3 pos = FightViewer.FightCamera.ScreenToWorldPoint(clickPos);
            var logicPos = pos.ViewPosToLogicPos();
            bool isAvaiable = IsCanDropPet(id, ref logicPos, false, false);
            _petRange?.Move(pos, isAvaiable);
            UpdateSkillSelect(_petRange.BornSkillId, _petRange.BornSkillLvl, logicPos);
        }
    }

    private void OnClickDropPet(object data)
    {
        string id = data.ToString();
        Vector3 dropPos = GetDropPos();
        DropPet(id, dropPos.ViewPosToLogicPos());
    }

    private void OnBeginDragPlayerSkill(object data)
    {
        int skillId = (int)data;
        ShowSkillRange(skillId);
    }

    private void OnEndDragPlayerSkill(object data)
    {
        HideSkillRange();

        int skillId = (int)data;
        Vector3 dropPos = GetDropPos();
        FixVector3 logicPos = dropPos.ViewPosToLogicPos();
        if (IsCanDropPlayerSkill(logicPos))
        {
            SendCMD(BattleFrameTypeEnum.BfteUsePlayerSkill, skillId, dropPos.ViewPosToLogicPos());
            _battleLogic.EventComponent.Dispatch(ETModel.EventId.SendUsePlayerSkillCMD);
        }
    }

    private void OnCancelDragPlayerSkill(object data)
    {
        HideSkillRange();
    }


    private void OnDragPlayerSkill(object id, object lvl)
    {
        int skillId = (int)id;
        int skillLvl = (int)lvl;
        var clickPos = GetClickPos();
        Vector3 pos = FightViewer.FightCamera.ScreenToWorldPoint(clickPos);
        var logicPos = pos.ViewPosToLogicPos();
        bool isAvaiable = IsCanDropPlayerSkill(logicPos);
        _playerSkillRange?.Move(pos, isAvaiable);
        UpdateSkillSelect(skillId, skillLvl, logicPos);
    }


    private void CreatePetRange()
    {
        if (_petRange == null)
        {
            _petRange = new PetRange();
        }
    }

    private void DisposePetRange()
    {
        if (_petRange != null)
        {
            _petRange.Dispose();
            _petRange = null;
        }
    }

    private void ShowPetRange(string petIndex)
    {
        CreatePetRange();
        LogicPetData petData = _battleLogic.GetRemainCard(_camp, petIndex);
        _petRange.Show(petData);
    }

    private void HidePetRange()
    {
        _petRange?.Hide();
        ClearSkillSelect();
    }

    private void CreateSkillRange()
    {
        if (_playerSkillRange == null)
        {
            _playerSkillRange = new PlayerSkillRange();
        }
    }

    private void DisposeSkillRange()
    {
        if (_playerSkillRange != null)
        {
            _playerSkillRange.Dispose();
            _playerSkillRange = null;
        }
    }

    private void ShowSkillRange(int skillId)
    {
        CreateSkillRange();
        _playerSkillRange.Show(skillId);
    }

    private void HideSkillRange()
    {
        _playerSkillRange?.Hide();
        ClearSkillSelect();
    }

    private void UpdateSkillSelect(int skillId, int skillLevel, FixVector3 logicPos)
    {
        if (skillId <= 0)
            return;
        SkillInfo skillInfo = PetConfigUtil.GetPetSkillInfo(skillId);
        PetSkillLevelConfig levelConfig = PetConfigUtil.GetSkillLevelConfig(skillId, skillLevel);
        var list = _battleLogic.LogicObjectManager.SeekSkillTargets(skillInfo, logicPos, _camp, (TARGET_CAMP_TYPE)levelConfig.targetcamptype);
        foreach (var liveObject in list)
        {
            if (!_skillSelectList.Contains(liveObject))
            {
                SetMatFlash(liveObject);
            }
            else
            {
                _skillSelectList.Remove(liveObject);
            }
        }
        foreach (var liveObject in _skillSelectList)
        {
            StopMatFlash(liveObject);
        }
        _skillSelectList = list.ToList();
    }

    private void ClearSkillSelect()
    {
        if (_skillSelectList.Count > 0)
        {
            foreach (var liveObject in _skillSelectList)
            {
                StopMatFlash(liveObject);
            }
            _skillSelectList.Clear();
        }
    }

    private void SetMatFlash(LogicLiveObject liveObject)
    {
        var unit = UnitManager.Instance.GetUpdateUnit(liveObject.Gid);
        if (unit == null) return;
        var unitLive = unit as UnitLive;
        if (unitLive == null) return;
        int flashType = liveObject.Camp == _camp ? AvatarFlashType.SkillSelectSelf : AvatarFlashType.SkillSelectEnemy;
        unitLive.SetMatFlash(AvatarMainFlashType.SkillSelect, flashType, float.MaxValue, false);
    }

    private void StopMatFlash(LogicLiveObject liveObject)
    {
        var unit = UnitManager.Instance.GetUpdateUnit(liveObject.Gid);
        if (unit == null) return;
        var unitLive = unit as UnitLive;
        if (unitLive == null) return;
        int flashType = liveObject.Camp == _camp ? AvatarFlashType.SkillSelectSelf : AvatarFlashType.SkillSelectEnemy;
        unitLive.StopMatFlash(AvatarMainFlashType.SkillSelect, flashType);
    }

    private bool IsCanDropPlayerSkill(FixVector3 logicPos)
    {
        if (!_battleLogic.IsReady)
            return false;
        IntVector2 tilePos = _battleLogic.PathContext.GetTilePosByLogicPos(logicPos);
        return _battleLogic.PathContext.IsInMap(tilePos, 1);
    }



    private Vector3 GetDropPos()
    {
        var clickPos = GetClickPos();
        return FightViewer.FightCamera.ScreenToWorldPoint(clickPos);
    }


    protected void DropPet(string petIndex, FixVector3 dropLogicPos)
    {
        if (_battleLogic.IsAutoFight())
        {
            if (IsCanDropPet(petIndex, ref dropLogicPos, true, false))
            {
                if (IsInCDing())
                {
                    _battleLogic.EventComponent.Dispatch(EventId.FightRecordManualDropPet, petIndex, dropLogicPos);
                }
                else
                {
                    DoDropPet(petIndex, dropLogicPos);
                    _battleLogic.EventComponent.Dispatch(EventId.ChangeAutoFight, false);
                }
            }
        }
        else
        {
            if (IsCanDropPet(petIndex, ref dropLogicPos, true, true))
            {
                DoDropPet(petIndex, dropLogicPos);
            }
        }
    }

    protected override void DoDropPet(string petIndex, FixVector3 dropLogicPos)
    {
        base.DoDropPet(petIndex, dropLogicPos);
        _battleLogic.EventComponent.Dispatch(ETModel.EventId.SendDropPetCMD);
    }

    protected bool IsCanDropPet(string petIndex, ref FixVector3 logicPos, bool canDropNear, bool checkCd)
    {
        if (!_isEnable)
            return false;
        if (!_battleLogic.IsReady)
            return false;
        if (checkCd && IsInCDing())
            return false;
        if (_battleLogic.IsOnBattlePetLimit(_camp))
            return false;

        PetSpineConfig spineConfig = GetSpineConfigByIndex(petIndex);
        if (spineConfig == null)
            return false;
        int petTileSize = FightMapSetting.ViewSizeToTileSize((Fix64)spineConfig.rangeradias);
        return IsCanDrop(ref logicPos, petTileSize, canDropNear);
    }

    protected bool IsCanDrop(ref FixVector3 logicPos, int petTileSize, bool canDropNear)
    {
        IntVector2 tilePos = _battleLogic.PathContext.GetTilePosByLogicPos(logicPos);
        if (!IsInBattleLineRange(logicPos.x))
        {
            return false;
        }
        if (!_battleLogic.PathContext.IsInMap(tilePos, petTileSize))
        {
            return false;
        }
        if (!_battleLogic.PathContext.IsTileWalkableExclude(tilePos, petTileSize, null))
        {
            if (canDropNear)
            {
                return _battleLogic.PathContext.GetNearWalkablePos(logicPos, petTileSize, out logicPos);
            }
            else
            {
                return false;
            }
        }
        return true;
    }


    private bool IsInBattleLineRange(Fix64 x)
    {
        return _battleLogic.MirrorComponent.IsGreaterByCamp(_camp, x, _battleLogic.GetBattleLineX1(_camp))
            && _battleLogic.MirrorComponent.IsGreaterByCamp(_camp, _battleLogic.GetBattleLineX2(_camp), x);
    }

    private Vector3 GetClickPos()
    {
#if UNITY_EDITOR
        return Input.mousePosition;
#else
        return Input.GetTouch(0).position;
#endif
    }



    private void OnUseAssistance()
    {
        SendCMD(BattleFrameTypeEnum.BfteUseAssistance);
    }

    private void OnUsePetUltimateSkill(object data)
    {
        SendCMD(BattleFrameTypeEnum.BfteUsePetUltimateSkill, data);
    }

    private void OnBattleResultCMD(object winCamp, object isGm)
    {
        SendCMD(BattleFrameTypeEnum.BfteFinish, winCamp, isGm);
    }
}
