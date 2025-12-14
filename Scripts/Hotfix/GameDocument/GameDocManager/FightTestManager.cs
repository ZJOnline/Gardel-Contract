using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace ETHotfix.GameManager
{
    public class FightTestManager : GameDocManagerBase
    {
        private FightManager _fightManager;
        private FightConfigManager _fightConfigManager;
        protected override void OnInit()
        {
            base.OnInit();
            _fightManager = GameDocument.Instance.FightManager;
            _fightConfigManager = GameDocument.Instance.FightConfigManager;
            EventManager.Regist(ETModel.EventId.TestBattleResult, OnBattleResultByGM);
        }

        public override void Reset()
        {

        }


        private void OnBattleResultByGM(object resultData)
        {
            BattleResultEnum result = (BattleResultEnum)resultData;
            WinCampEnum winCamp = _fightManager.ResultToWinCamp(result);
            EventManager.Dispatch(EventId.BattleResultCMD, winCamp, true);
        }

        public void OnTestEnterFight(int fightMakeId)
        {
            GameDoc.ClientFightManager.EnterFight(fightMakeId, BattleSubTypeEnum.BsteEndlessSpire);
        }

        private FightStartData GetTestFightStartData(int fightMakeId)
        {
            FightStartData fightStartData = new FightStartData();
            //fightStartData.playMode = BattlePlayMode.PureLogic;
            fightStartData.camp = CampEnum.Blue;
            fightStartData.battleType = C_BattleTypeEnum.PVE;
            fightStartData.fightMakeId = fightMakeId;
            fightStartData.randSeed = UnityEngine.Random.Range(0, 10000000);

            //player
            var playerManager = GameDocument.Instance.PlayerManager;
            List<C_BattlePlayerInfo> playerInfoList = new List<C_BattlePlayerInfo>();
            C_BattlePlayerInfo playerInfo = new C_BattlePlayerInfo();
            playerInfoList.Add(playerInfo);
            //player base info
            C_PlayerBaseInfo playerBaseInfo = new C_PlayerBaseInfo();
            playerInfo.playerBaseInfo = playerBaseInfo;
            playerBaseInfo.playerId = "1111";
            playerBaseInfo.playerName = "环游者大佬";
            playerBaseInfo.level = 10;
            playerBaseInfo.avatar = 1000;
            playerBaseInfo.avatarBorder = 1;

            //camp
            playerInfo.camp = CampEnum.Blue;
            //player skill
            playerInfo.playerSkillList = new List<FightLogic_Hotfix.Scripts.Skill.PetSkillData>();
            PetSkillData skillData = new PetSkillData
            {
                skillId = 1,
                skillLevel = 1,
            };
            playerInfo.playerSkillList.Add(skillData);
            //pet
            List<LogicPetData> petList = new List<LogicPetData>();
            int index = 0;
            for (var petId = 1000; petId <= 1017; petId++)
            {
                index++;
                AddCard(petId, index, ref petList);
            }
            //for (var petId = 2000; petId <= 2019; petId++)
            //{
            //    index++;
            //    AddCard(petId, index, ref petList);
            //}
            //for (var petId = 3000; petId <= 3020; petId++)
            //{
            //    index++;
            //    AddCard(petId, index, ref petList);
            //}
            //for (var petId = 4000; petId <= 4040; petId++)
            //{
            //    index++;
            //    AddCard(petId, index, ref petList);
            //}
            playerInfo.petList = petList;
            fightStartData.playerInfoList = playerInfoList;
            return fightStartData;
        }

        private void AddCard(int petId, int petIndex, ref List<LogicPetData> petList)
        {
            LogicPetData petData = new LogicPetData();
            petData.petIndex = (10000 + petIndex).ToString();
            petData.petCfgId = petId;
            petData.petLevel = 10;
            petData.petRarity = 6;
            var proDic = PropertyUtil.GetMonsterProperty(petId, petData.petLevel, petData.petRarity);
            PropertyUtil.AddPetProperty(petData.initProValueDic, petData.initProPersentDic, proDic);
            petData.initCurHpRate = Fix64.One;
            petList.Add(petData);
        }


        public void OnTestEnterEditVirtualFight()
        {
            GameDocument.Instance.ClientFightManager.EnterEditVirtualFight(1);
        }
        public void OnTestEnterVirtualFight()
        {
            GameDocument.Instance.ClientFightManager.EnterVirtualFight(1);
        }

    }
}