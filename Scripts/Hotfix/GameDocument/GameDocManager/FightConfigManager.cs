using ETHotfix.PetUtils;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using Google.Protobuf.Collections;
using System.Collections.Generic;

namespace ETHotfix.GameManager
{
    public class FightConfigManager : GameDocManagerBase
    {
        public override void Reset()
        {
        }

        public FightMake GetFightMakeConfig(int fightMakeId)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<FightMake>()["id"][fightMakeId];
        }

        public FightMakeRes GetFightMakeResConfig(int fightMakeId)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<FightMakeRes>()["id"][fightMakeId];
        }

        public RewardConfig GetRewardConfig(int rewardId)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardId"][rewardId];
        }

        public string GetFightMakeName(int fightMakeId)
        {
            var config = GetFightMakeConfig(fightMakeId);
            if (config != null)
            {
                string format = GameDocument.Instance.StrLib[config.name];
                return string.Format(format, config.nameargs.ToArray());
            }
            return "";
        }

        /// <summary>
        /// 获取胜利条件描述
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <returns></returns>
        public string GetWinConditionDes(int fightMakeId)
        {
            FightMake fightMake = GetFightMakeConfig(fightMakeId);
            if (fightMake != null)
            {
                return GameDocument.Instance.StrLib[fightMake.winconditiondes];
            }
            return string.Empty;
        }

        /// <summary>
        /// 扩展之前的GetWinRewards方法，firstId是首通奖励
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <param name="firstId"></param>
        /// <returns></returns>
        public List<BossTowerReward> GetBossTowerRewards(int fightMakeId, int firstId = -1)
        {
            List<BossTowerReward> list = new List<BossTowerReward>();
            if(firstId != -1)
            {
                var firstConfig = GetRewardConfig(firstId);
                if (firstConfig != null)
                {
                    var firstList = firstConfig.showreward.GetRewardView();
                    foreach (var item in firstList)
                    {
                        list.Add(new BossTowerReward(item, true));
                    }
                }
            }
            var normalList = GetWinRewards(fightMakeId);
            foreach (var item in normalList)
            {
                list.Add(new BossTowerReward(item, false));
            }
            return list;
        }


        /// <summary>
        /// 获取胜利奖励
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <returns></returns>
        public List<RewardView> GetWinRewards(int fightMakeId)
        {
            FightMake fightMake = GetFightMakeConfig(fightMakeId);
            int rewardId = fightMake.rewardid;
            var rewardConfig = GetRewardConfig(rewardId);
            if (rewardConfig != null)
            {
                List<List<int>> rewards = rewardConfig.showreward;
                return CommonTools.GetRewardView(rewards);
            }
            else
            {
                return new List<RewardView>();
            }
        }

        public RepeatedField<Reward> GetWinRewards2(int fightMakeId)
        {
            var list = new RepeatedField<Reward>();
            FightMake fightMake = GetFightMakeConfig(fightMakeId);
            int rewardId = fightMake.rewardid;
            var rewardConfig = GetRewardConfig(rewardId);
            if (rewardConfig != null)
            {
                List<List<int>> rewards = rewardConfig.showreward;
                foreach (var subList in rewards)
                {
                    Reward reward = new Reward();
                    reward.RewardType = (RewardTypeEnum)subList[0];
                    reward.Id = subList[1];
                    reward.Count = subList[2];
                    list.Add(reward);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取界面展示敌方阵容
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <param name="dynamicLvl">动态等级</param>
        /// <returns></returns>
        public List<LogicPetData> GetFightMakeEnemyForUI(int fightMakeId, int dynamicLvl = 1)
        {
            List<MonsterStruct> enemyList = BattleDataConverter.GetFightMakeMonsters(fightMakeId, dynamicLvl);
            List<LogicPetData> list = new List<LogicPetData>();
            for (var i = 0; i < enemyList.Count; i++)
            {
                MonsterStruct data = enemyList[i];
                LogicPetData logicPetData = BattleDataConverter.GetLogicPetDataByMonsterStruct(data, i);
                list.Add(logicPetData);
            }
            return list;
        }
        /// <summary>
        /// 获取次关卡boss或第一个怪
        /// </summary>
        /// <param name="fightMakeId"></param>
        /// <returns></returns>
        public LogicPetData GetBossOrFirstEnemy(int fightMakeId)
        {
            List<MonsterStruct> enemyList = BattleDataConverter.GetFightMakeMonsters(fightMakeId);
            List<LogicPetData> list = new List<LogicPetData>();
            for (var i = 0; i < enemyList.Count; i++)
            {
                MonsterStruct data = enemyList[i];
                LogicPetData logicPetData = BattleDataConverter.GetLogicPetDataByMonsterStruct(data, i);
                if (logicPetData.isBoss)
                {
                    return logicPetData;
                }
                list.Add(logicPetData);
            }
            return list[0];
        }
    }
}