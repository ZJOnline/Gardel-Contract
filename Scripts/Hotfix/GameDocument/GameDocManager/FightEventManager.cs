using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using Google.Protobuf.Collections;
using System.Collections.Generic;

namespace ETHotfix.GameManager
{
    public class FightEventManager : GameDocManagerBase
    {
        private FightManager _fightManager;
        protected override void OnInit()
        {
            base.OnInit();
            _fightManager = GameDocument.Instance.FightManager;

            EventManager.Regist(ETModel.EventId.PauseBattle, PauseFight);//暂停战斗
            EventManager.Regist(ETModel.EventId.ResumeBattle, ResumeFight);//恢复战斗
            EventManager.Regist(ETModel.EventId.PauseBattleLogic, PauseFightLogic);//暂停战斗逻辑
            EventManager.Regist(ETModel.EventId.ResumeBattleLogic, ResumeFightLogic);//恢复战斗逻辑

            EventManager.Regist(ETModel.EventId.BattleSpeed, OnSetFightPlaySpeed);//设置战斗速度
            EventManager.Regist(ETModel.EventId.ChangeAutoFight, OnChangeAutoFight);//自动战斗开关
            EventManager.Regist(ETModel.EventId.BattleResult, OnBattleResult);//客户端战斗结果
            EventManager.Regist(ETModel.EventId.PetCardsAdd, OnPetCardsAdd); //添加卡牌
            EventManager.Regist(ETModel.EventId.PetCardOnBattle, OnPetCardOnBattle); //卡牌上阵
            EventManager.Regist(ETModel.EventId.PetDead, OnPetDead); //宠物挂了
            EventManager.Regist(ETModel.EventId.PetCastSkill, OnPetCastSkill);//宠物使用技能
            EventManager.Regist(ETModel.EventId.PetSkillShowEnd, OnPetSkillShowEnd);//宠物技能插画播放结束
            EventManager.Regist(ETModel.EventId.PVPSyncCMDToServer, OnPVPSyncCMDToServer);
            EventManager.Regist(ETModel.EventId.PVESyncCMDToServer, OnPVESyncCMDToServer);
            EventManager.Regist(ETModel.EventId.PVEBatchSyncCMDToServer, OnPVEBatchSyncCMDToServer);
            EventManager.Regist(ETModel.EventId.PrintCheckParam, OnPrintCheckParam);

            EventManager.Regist(ETModel.EventId.DarkAllExcept, OnDarkAllExcept);
            EventManager.Regist(ETModel.EventId.CancelDarkAll, OnCancelDarkAll);
        }

        public override void Reset()
        {
        }

        private void PauseFight()
        {
            _fightManager.PauseFight();
        }

        private void ResumeFight()
        {
            _fightManager.ResumeFight();
        }

        private void PauseFightLogic()
        {
            _fightManager.PauseFightLogic();
        }

        private void ResumeFightLogic()
        {
            _fightManager.ResumeFightLogic();
        }


        private void OnSetFightPlaySpeed(object speedObj)
        {
            float speed = (float)speedObj;
            _fightManager.SetFightPlaySpeed(speed);
        }

        private void OnChangeAutoFight(object data)
        {
            _fightManager.AutoFight = (bool)data;
        }

        private void OnBattleResult(object winCampData, object isGmData)
        {
            WinCampEnum winCampEnum = (WinCampEnum)winCampData;
            bool isGm = (bool)isGmData;
            _fightManager.OnBattleResult(winCampEnum, isGm);
        }

        private void OnPetCardsAdd(object data)
        {
            List<LogicPetData> dataList = data as List<LogicPetData>;
            int count = dataList.Count;
            CardItemData[] cardDatas = new CardItemData[count];
            for (var i = 0; i < count; i++)
            {
                LogicPetData logicPetData = dataList[i];
                CardItemData cardData = new CardItemData(
                    logicPetData.petIndex,
                    logicPetData.petCfgId,
                    logicPetData.petLevel,
                    logicPetData.petRarity,
                    logicPetData.GemId,
                    logicPetData.petEvolutionLvl,
                    logicPetData.petType,
                    CardStateEnum.StandBy,
                    logicPetData.HasBornSkill());
                cardDatas[i] = cardData;
            }
            EventManager.Dispatch(ETModel.EventId.PetCardsAddForUI, cardDatas);
        }

        private void OnPetCardOnBattle(object data)
        {
            LogicPetData logicPetData = data as LogicPetData;
            EventManager.Dispatch(ETModel.EventId.PetCardChangeStateForUI, logicPetData.petIndex, CardStateEnum.Battle);
        }

        private void OnPetDead(object data)
        {
            LogicPet logicPet = data as LogicPet;
            if (logicPet.Camp == _fightManager.SelfCamp)
            {
                EventManager.Dispatch(ETModel.EventId.PetCardChangeStateForUI, logicPet.PetIndex, CardStateEnum.Dead);
            }
        }

        private void OnPetCastSkill(params object[] datas)
        {
            int skillId = (int)datas[0];
            bool isSelf = (bool)datas[1];
            PetWarcryEffectConfig config = GameDocument.Instance.ExcelLoader.GetExcelData<PetWarcryEffectConfig>()["skillid"][skillId];
            if (config != null)
            {
                GameDocument.Instance.FightManager.PauseFight();
                EventManager.Dispatch(ETModel.EventId.PetSkillShowTrigger, skillId, isSelf);
            }
        }

        private void OnPetSkillShowEnd()
        {
            GameDocument.Instance.FightManager.ResumeFight();
        }

        private void OnPVPSyncCMDToServer(object cmd)
        {
            IFightCMD fightCmd = cmd as IFightCMD;
            _fightManager.TosFrameData(fightCmd.ToOperation(), 0);
        }
        private void OnPVESyncCMDToServer(object data)
        {
            CS_FrameData frameData = data as CS_FrameData;
            _fightManager.TosFrameData(frameData);
        }

        private void OnPVEBatchSyncCMDToServer(object dataList)
        {
            CS_BattlePveRevertData data = (CS_BattlePveRevertData)ETHotfix.MessagePool.Instance.Fetch(typeof(CS_BattlePveRevertData));
            data.FrameData = (RepeatedField<CS_FrameData>)dataList;
            _fightManager.TosBattlePveRevertData(data);
            ETHotfix.MessagePool.Instance.Recycle(data);
        }

        private void OnPrintCheckParam()
        {
            GameDoc.FightCheckManager.PrintCheckParam();
        }

        private void OnDarkAllExcept(object data)
        {
            string petIndex = (string)data;
            GameDoc.FightManager.DarkAllExcept(petIndex);
        }

        private void OnCancelDarkAll()
        {
            GameDoc.FightManager.CancelDarkAll();
        }
    }
}