using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using UnityEngine;
/// <summary>
/// 战斗新手引导相关接口
/// </summary>
namespace ETHotfix.GameManager
{
    public partial class FightManager
    {
        #region 摄像机控制
        public void SmoothMoveCamera(float targetPosX, Action callback = null)
        {
            FightViewer.FightCamera.SmoothSetPos(targetPosX, callback);
        }

        /// <summary>
        /// 启用或禁用本局摄像机自动控制
        /// </summary>
        public void EnableOrDisableCameraAutoControl(bool setEnable)
        {
            FightViewer.FightCamera.IsEnableAutoControl = setEnable;
        }

        /// <summary>
        /// 启用或禁用本局摄像机拖拽
        /// </summary>
        /// <param name="setEnable"></param>
        public void EnableOrDisableCameraDrag(bool setEnable)
        {
            FightViewer.FightCamera.IsEnableDrag = setEnable;
        }
        #endregion

        public bool IsNewbeeFight(int fightMakeId)
        {
            return GameDocument.Instance.GameConfig.newbeefightmakeid.Contains(fightMakeId);
        }

        //临时设置战线显示
        public void SetBattleLineTempShow(bool isShow)
        {
            FightViewer.BattleView?.SetBattleLineTempShow(isShow);
        }

        public Vector2 GetBattleLineCenterWorldPos()
        {
            return new Vector2((float)(BattleLogic.SelfBattleLineX2 + BattleLogic.SelfBattleLineX1) / 2, 0);
        }

        public Vector2 GetBattleLineFrontWorldPos()
        {
            return new Vector2((float)BattleLogic.SelfBattleLineX2, 0);
        }

        public void ShowBattleRegion(float relativeX, float width, Color color)
        {
            FightViewer.BattleView?.ShowBattleRegion(relativeX, width, color);
        }

        public void HideBattleRegion()
        {
            FightViewer.BattleView?.HideBattleRegion();
        }

        /// <summary>
        /// 获取最前方敌人世界坐标
        /// </summary>
        /// <returns></returns>
        public Vector3? GetFrontEnemyPos()
        {
            LogicLiveObject liveObject = BattleLogic.LogicObjectManager.GetFrontPet(BattleLogic.EnemyCamp);
            if (liveObject == null)
            {
                return null;
            }
            else
            {
                return liveObject.LogicPos.LogicPosToViewPos();
            }
        }

        /// <summary>
        /// 获取敌方基地坐标
        /// </summary>
        /// <returns></returns>
        public Vector3 GetEnemyBasementPos()
        {
            LogicBasement basement = BattleLogic.EnemyBasement;
            return basement.LogicPos.LogicPosToViewPos();
        }

        /// <summary>
        /// 敌方基地播放特效
        /// </summary>
        /// <param name="fightEffectCfgId"></param>
        /// <returns></returns>
        public long PlayEffectOnEnemeyBasement(int fightEffectCfgId)
        {
            long basementGid = BattleLogic.EnemyBasement.Gid;
            return EffectUtil.CreateIgnorPlayTimeSpaceEffect(basementGid, fightEffectCfgId).gid;
        }

        /// <summary>
        /// 删除特效
        /// </summary>
        /// <param name="effectGid"></param>
        public void RemoveEffect(long effectGid)
        {
            EffectManager.Instance.DisposeEffect(effectGid);
        }

        /// <summary>
        /// 聚焦宠物
        /// </summary>
        /// <param name="petIndex"></param>
        /// <param name="zoom"></param>
        /// <param name="interpolate"></param>
        public void SmoothFocusPet(string petIndex, float zoom, float interpolates)
        {
            UnitPet unitPet = GetPetByPetIndex(petIndex);
            if (unitPet != null)
            {
                FightViewer.FightCamera.SmoothFocus(unitPet.HitPos, zoom, interpolates);
            }
        }

        /// <summary>
        /// 聚焦坐标
        /// </summary>
        /// <param name="targetPos"></param>
        /// <param name="zoom"></param>
        /// <param name="interpolates"></param>
        public void SmoothFocusPos(Vector2 targetPos, float zoom, float interpolates)
        {
            FightViewer.FightCamera.SmoothFocus(targetPos, zoom, interpolates);
        }

        public void SmoothUnfocus(float zoom, float interpolates)
        {
            FightViewer.FightCamera.SmoothUnfocus(zoom, interpolates);
        }

        public void DarkAllExcept(string petIndex)
        {
            if (!FightViewer.IsInFightScene)
                return;
            FightViewer.FightCamera.ShowMask(true);
            var allObjects = BattleLogic.AllObjects;
            for (var i = 0; i < allObjects.Count; i++)
            {
                var logicObject = allObjects.GetValueByIndex(i);
                UnitBase unitBase = UnitManager.Instance.GetUpdateUnit(logicObject.Gid);
                if (unitBase == null)
                    continue;
                if (unitBase is UnitLive unitLive)
                {
                    bool isExceptPet = logicObject is LogicPet logicPet && logicPet.PetIndex == petIndex;
                    unitLive.SetDepthLayer(isExceptPet ? 0 : -1);
                    unitLive.SetHudVisible(LiveUnitHudCtrl.VisibleSwitch.DarkScreen, false);
                }
                else
                {
                    unitBase.SetDepthLayer(-1);
                }
            }
        }

        public void CancelDarkAll()
        {
            if (!FightViewer.IsInFightScene)
                return;
            FightViewer.FightCamera.ShowMask(false);
            var allObjects = BattleLogic.AllObjects;
            for (var i = 0; i < allObjects.Count; i++)
            {
                var logicObject = allObjects.GetValueByIndex(i);
                UnitBase unitBase = UnitManager.Instance.GetUpdateUnit(logicObject.Gid);
                if (unitBase == null)
                    continue;
                unitBase.SetDepthLayer(0);
                if (unitBase is UnitLive unitLive)
                    unitLive.SetHudVisible(LiveUnitHudCtrl.VisibleSwitch.DarkScreen, true);
            }
        }


        /// <summary>
        /// 开关宠物AI
        /// </summary>
        /// <param name="petIndex"></param>
        /// <param name="isEnable"></param>
        public void EnablePetAI(string petIndex, bool isEnable)
        {
            LogicPet logicPet = BattleLogic.LogicObjectManager.GetPet(petIndex);
            logicPet?.EnableAI(isEnable);
        }

        public void EnableAllPetsAI(bool isEnable)
        {
            var list = BattleLogic.AllLiveObjects;
            int count = list.Count;
            for (var i = 0; i < count; i++)
            {
                var liveObject = list.GetValueByIndex(i);
                liveObject.EnableAI(isEnable);
            }
        }

        /// <summary>
        /// 宠物播放动作
        /// </summary>
        /// <param name="petIndex"></param>
        /// <param name="animationName"></param>
        public void PetPlayAnimation(string petIndex, string animationName)
        {
            UnitPet unitPet = GetPetByPetIndex(petIndex);
            unitPet?.SetAnimation(animationName);
        }

        public UnitPet GetPetByPetIndex(string petIndex)
        {
            if (BattleLogic == null)
                return null;
            LogicPet logicPet = BattleLogic.LogicObjectManager.GetPet(petIndex);
            if (logicPet != null)
            {
                var unitBase = UnitManager.Instance.GetUpdateUnit(logicPet.Gid);
                if (unitBase != null)
                {
                    UnitPet unitPet = unitBase as UnitPet;
                    return unitPet;
                }
            }
            return null;
        }

        /// <summary>
        /// 某个阵营的宠物全部消失
        /// </summary>
        /// <param name="camp"></param>
        public void PetsDisappearByCamp(CampEnum camp)
        {
            if (BattleLogic != null)
            {
                var list = BattleLogic.AllLiveObjects;
                int count = list.Count;
                for (var i = 0; i < count; i++)
                {
                    var liveObject = list.GetValueByIndex(i);
                    if (liveObject.Camp == camp)
                    {
                        var unitLive = UnitManager.Instance.GetUpdateUnit(liveObject.Gid) as UnitLive;
                        unitLive?.Disappear();
                    }
                }
            }
        }

        public void PetDisappear(string petIndex)
        {
            UnitPet unitPet = GetPetByPetIndex(petIndex);
            unitPet?.Disappear();
        }

        public void PlayEffectOnPet(string petIndex, int fightEffectId)
        {
            UnitPet unitPet = GetPetByPetIndex(petIndex);
            if (unitPet != null)
            {
                EffectUtil.CreateBodyEffect(unitPet.Gid, fightEffectId, 1, false);
            }
        }

        public void NewBeeFinishBattle(BattleResultEnum battleResult)
        {
            BattleLogic?.OnFinish(battleResult, false, true);
        }

        public void NewbeeShowPetHud(bool isShow)
        {
            var allLiveObjects = BattleLogic.AllLiveObjects;
            for (var i = 0; i < allLiveObjects.Count; i++)
            {
                var liveObject = allLiveObjects.GetValueByIndex(i);
                UnitLive unitLive = UnitManager.Instance.GetUpdateUnit(liveObject.Gid) as UnitLive;
                unitLive.SetHudVisible(LiveUnitHudCtrl.VisibleSwitch.Newbee, isShow);
            }
        }

        public async void NewbeePetMoveWithoutLogic(string petIndex, float speed, Vector2 targetPos)
        {
            UnitPet unitPet = GetPetByPetIndex(petIndex);
            if (unitPet != null)
            {
                unitPet.LogicPet.FaceTo((Fix64)targetPos.x >= unitPet.LogicPet.LogicPosX ? FaceDir.Right : FaceDir.Left);
                unitPet.LogicPet.SetLogicPosOnly(new FixVector3((Fix64)targetPos.x, Fix64.Zero, (Fix64)targetPos.y));
                unitPet.ChangePosSmooth((Fix64)speed);
                unitPet.SetAnimation(AnimationName.Walk);
                await Awaiters.Until(() => !unitPet.IsMoving());
                unitPet.SetAnimation(AnimationName.Idle);
            }
        }

        public void CreateMonstre(int camp, int monsterId, int index, int level, int rarity, int evolution, NewbeeVector2 pos)
        {
            MonsterStruct monster = new MonsterStruct();
            monster.monsterId = monsterId;
            monster.level = level;
            monster.rarity = rarity;
            monster.evolution = evolution;
            LogicPetData petData = BattleDataConverter.GetLogicPetDataByMonsterStruct(monster, index);
            petData.camp = (CampEnum)camp;
            petData.property = PropertyUtil.GetFinalAttribute(petData.initProValueDic, petData.initProPersentDic);
            petData.pos = new FixVector3((Fix64)pos.x, Fix64.Zero, (Fix64)pos.y * 2);
            petData.initCurHpRate = Fix64.One;
            petData.curHp = petData.property[AttributeEnum.Health];
            BattleLogic?.CreateLogicObject(petData);
        }
    }
}