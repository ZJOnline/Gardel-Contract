using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public struct SelfBuildInfo
    {
        public int BuildId;
        public int CurWave;
        public List<BattlePetData> monsterbattlePets;
        public List<BattleRemainPet> monsterbattleRemainPets;
    }

    public struct BuildInfo
    {
        public int BuildId;
        public int remainWave;
        public int totalWave;
        public int lastwave;
    }

    public struct StatusTime
    {
        public DateTime StartTime;
        public DateTime EndTime;
    }
    public class ForeignInvasionManager : GameDocManagerBase
    {
        public delegate void OnForInvStatusHandle(NewForeignInvasionStatusEnum Status);
        public event OnForInvStatusHandle OnForInvStatus;

        public delegate void OnBuildInfoHandle();
        public event OnBuildInfoHandle OnBuildInfoChange;

        public delegate void OnRankingInfoHandle();
        public event OnRankingInfoHandle OnRankInfoChange;

        public delegate void OnRestoreHandle();
        public event OnRestoreHandle OnRestoreChange;
        private MultiKeyDictionary<NewForeignInvasionRankingReward> rankingRewardsConfig => GameDocument.Instance.ExcelLoader.GetExcelData<NewForeignInvasionRankingReward>();
        public List<NewForeignInvasionRankingReward> RankingRewardsConfig => rankingRewardsConfig.ToList();

        Dictionary<NewForeignInvasionStatusEnum, StatusTime> statusData = new Dictionary<NewForeignInvasionStatusEnum, StatusTime>();
        public Dictionary<NewForeignInvasionStatusEnum, StatusTime> StatusData { get => statusData; }
        public Dictionary<int, BuildInfo> BuildInfoDic { get => buildInfo; }
        Dictionary<int, BuildInfo> buildInfo = new Dictionary<int, BuildInfo>();
        public Dictionary<int, SelfBuildInfo> AttackBuildInfo { get => attackBuildInfo; }

        Dictionary<int, SelfBuildInfo> attackBuildInfo = new Dictionary<int, SelfBuildInfo>();
        public List<BattleRemainPet> BattlePets { get => battlePets; }
        public int SelfRank { get => selfRank; }
        private int selfRank;
        public int SelfScore { get => selfScore; }
        private int selfScore;

        public bool ShowEffect { get => showEffect && DayIsLook(); }
        private bool showEffect;

        /// <summary>
        /// 记录一下当前攻打的是哪个一个建筑Id
        /// </summary>
        public int CurAttckBuildId;
        public List<NewForeignInvasionPlayerRankingInfo> RankingInfo { get => rankingInfo; set => rankingInfo = value; }
        List<NewForeignInvasionPlayerRankingInfo> rankingInfo = new List<NewForeignInvasionPlayerRankingInfo>();
        List<BattleRemainPet> battlePets;

        public int RestoreTimes { get => RestoreTimes; }
        private int restoreTimes;

        public NewForeignInvasionStatusEnum CurStatusEnum { get => mCurStatusEnum; }
        private NewForeignInvasionStatusEnum mCurStatusEnum;
        /// <summary>
        /// 建筑配置表
        /// </summary>
        private MultiKeyDictionary<NewForeignInvasionBuildingsConfig> buildingsConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<NewForeignInvasionBuildingsConfig>();
        /// <summary>
        /// 
        /// </summary>
        private NewForeignInvasionConfig newForeignInvasionConfig;
        private MultiKeyDictionary<NewForeignInvasionWaveConfig> waveConfig => GameDocument.Instance.ExcelLoader.GetExcelData<NewForeignInvasionWaveConfig>();
        Dictionary<Vector2Int, NewForeignInvasionWaveConfig> waveDic = new Dictionary<Vector2Int, NewForeignInvasionWaveConfig>();

        Dictionary<int, NewForeignInvasionWaveConfig> waveMaxDic = new Dictionary<int, NewForeignInvasionWaveConfig>();


        public bool IsEnable =>
        CurStatusEnum == NewForeignInvasionStatusEnum.NfisePrepare ||
         CurStatusEnum == NewForeignInvasionStatusEnum.NfiseOpen ||
         CurStatusEnum == NewForeignInvasionStatusEnum.NfiseSettle;


        protected override void OnInit()
        {
            newForeignInvasionConfig = GameDocument.Instance.ExcelLoader.GetExcelData<NewForeignInvasionConfig>()["id"][1];
            battlePets = new List<BattleRemainPet>();
            if (waveConfig != null)
            {
                foreach (NewForeignInvasionWaveConfig item in waveConfig)
                {
                    Vector2Int key = new Vector2Int() { x = item.linkbuildingid, y = item.wave };
                    waveDic[key] = item;

                    if (!waveMaxDic.ContainsKey(item.linkbuildingid))
                    {
                        waveMaxDic[item.linkbuildingid] = item;
                    }
                    else
                    {
                        if (waveMaxDic[item.linkbuildingid].wave < item.wave)
                        {
                            waveMaxDic[item.linkbuildingid] = item;
                        }
                    }
                }
            }
            mCurStatusEnum = NewForeignInvasionStatusEnum.NfiseIdle;
        }

        public override void Reset()
        {
            showEffect = false;
            mCurStatusEnum = NewForeignInvasionStatusEnum.NfiseIdle;
            rankingInfo.Clear();
            restoreTimes = 0;
            battlePets.Clear();
            attackBuildInfo.Clear();
            buildInfo.Clear();
            statusData.Clear();
            selfRank = 0;
            selfScore = 0;
            CurAttckBuildId = 0;
            lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        }

        public NewForeignInvasionBuildingsConfig FindBuildConfigById(int buildId)
        {
            return buildingsConfigs["buildingId"][buildId];
        }

        public string GetWinConditionDes(int buildId)
        {
            var config = FindBuildConfigById(buildId);
            if (config != null)
            {
                return GameDoc.FightConfigManager.GetWinConditionDes(config.fightmake);
            }
            return string.Empty;
        }

        public async void RestoreHealth()
        {
            var response = await MessageSendHelper.CsNewforeigninvasionrestorehealth(new CS_NewForeignInvasionRestoreHealth());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                restoreTimes = response.RestoreTimes;
                battlePets = response.PetsRemainHp.ToList();
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[883]);
                OnRestoreChange?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        /// <summary>
        /// 恢复消耗
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public RewardView RestoreConsume()
        {
            var count = restoreTimes;
            if (newForeignInvasionConfig != null)
            {
                var consume = CommonTools.GetRewardView(newForeignInvasionConfig.restoreconsume);
                if (count < consume.Count)
                {
                    return consume[count];
                }
                else
                {
                    return consume[consume.Count - 1];
                }
            }
            return null;
        }

        /// <summary>
        /// 波次奖励
        /// </summary>
        /// <param name="buildId"></param>
        /// <param name="wave"></param>
        /// <returns></returns>
        public List<RewardView> FindWaveReward(int buildId, int wave)
        {
            var rewardList = new List<RewardView>();
            ///波数超过配置表配置的波数取最大值
            if (waveMaxDic.ContainsKey(buildId))
            {
                if (wave > waveMaxDic[buildId].wave)
                {
                    wave = waveMaxDic[buildId].wave;
                }
            }
            Vector2Int key = new Vector2Int() { x = buildId, y = wave };
            if (waveDic.ContainsKey(key))
            {
                var config = waveDic[key];
                var Nodeconfig = GameDoc.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineHookCheckNode);
                if (Nodeconfig != null)
                {
                    var refreashCount = config.battlerewards / GameDocument.Instance.GameConfig.mainlineonhookrefreash;///多少秒刷新一次
                    var reward = CommonTools.GetRewardView(Nodeconfig.onhookresourceoutput);
                    var rewardItem = reward.FirstOrDefault(s => s.Num > 0 && s.Type == RewardTypeEnum.RteGold);
                    foreach (var item in reward)
                    {
                        item.Num = item.Num * refreashCount;
                    }
                    rewardList.Add(rewardItem);
                }
            }
            return rewardList;
        }

        /// <summary>
        /// 状态
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreshNewForeignInvasionStatus)]
        private void scRefreshNewForeignInvasionStatus(SC_RefreshNewForeignInvasionStatus response)
        {
            if (response != null)
            {
                statusData[response.NewStatus] = new StatusTime
                {
                    StartTime = CommonTools.TimestampToDateTime(response.CurStatusStartTime),
                    EndTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime)
                };
                showEffect = mCurStatusEnum != response.NewStatus;
                mCurStatusEnum = response.NewStatus;
                if (response.NewStatus == NewForeignInvasionStatusEnum.NfiseIdle ||
                    response.NewStatus == NewForeignInvasionStatusEnum.NfiseSettle)
                {
                    attackBuildInfo.Clear();
                    buildInfo.Clear();
                }
            }
            OnForInvStatus?.Invoke(response.NewStatus);
        }

        public bool DayIsLook()
        {
            string str = PlayerPrefsUtils.GetString(PlayerPrefsUtils.ForeignInvasion);
            if (str != null)
            {
                var dayOfYear = 0; var year = 0;
                int.TryParse(str.Split('^')[1], out dayOfYear);
                int.TryParse(str.Split('^')[0], out year);
                if (year == CommonTools.ServerTime.Year && dayOfYear == CommonTools.ServerTime.DayOfYear)//不是当天则需要显示红点
                {
                    return false;
                }
            }
            return true;
        }

        public void SetDayLook()
        {
            string showEffectStr = PlayerPrefsUtils.GetString(PlayerPrefsUtils.ForeignInvasion);
            string acitivityStr = CommonTools.ServerTime.Year + "^" + CommonTools.ServerTime.DayOfYear;
            if (showEffectStr == null)
            {
                PlayerPrefsUtils.SetString(PlayerPrefsUtils.ForeignInvasion, acitivityStr);
            }
            else
            {
                string newStr = showEffectStr.Replace(showEffectStr, acitivityStr);
                PlayerPrefsUtils.SetString(PlayerPrefsUtils.ForeignInvasion, newStr);
            }
        }



        /// <summary>
        /// 玩家建筑数据
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreshNewForeignInvasionPlayerBuildingInfo)]
        private void scRefreshNewForeignInvasionPlayerBuildingInfo(SC_RefreshNewForeignInvasionPlayerBuildingInfo response)
        {
            if (response != null)
            {

                foreach (var item in response.PlayerBuildingInfo)
                {
                    attackBuildInfo[item.BuildingId] = new SelfBuildInfo
                    {
                        BuildId = item.BuildingId,
                        CurWave = item.CurWave,
                        monsterbattlePets = item.CurWaveMonsterInfo.ToList(),
                        monsterbattleRemainPets = item.MonsterRemainHp.ToList()
                    };
                }
                battlePets = response.PetsRemainHp.ToList();
                restoreTimes = response.RestoreTimes;
            }

        }


        [MessageHandler(MessageId.SC_RefreshNewForeignInvasionBuildingInfo)]
        private void scRefreshNewForeignInvasionBuildingInfo(SC_RefreshNewForeignInvasionBuildingInfo response)
        {
            if (response != null)
            {
                buildInfo.Clear();
                foreach (var item in response.BuildingInfo)
                {
                    var tempRemainWave = item.RemainWave;
                    if (buildInfo.ContainsKey(item.BuildingId))
                    {
                        tempRemainWave = buildInfo[item.BuildingId].remainWave;
                    }
                    buildInfo[item.BuildingId] = new BuildInfo
                    { BuildId = item.BuildingId, remainWave = item.RemainWave, totalWave = item.TotalWave, lastwave = tempRemainWave };
                }
                OnBuildInfoChange?.Invoke();
            }
        }

        //[MessageHandler(MessageId.SC_RefreshNewForeignInvasionRanking)]
        //private void scRefreshNewForeignInvasionRanking(SC_RefreshNewForeignInvasionRanking response)
        //{
        //    if (response != null)
        //    {
        //        selfRank = response.PlayerRanking;
        //        selfScore = response.PlayerScore;
        //        rankingInfo = response.RankingInfo.ToList();
        //    }
        //    OnRankInfoChange?.Invoke();
        //}

        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 1;
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        public async ETTask<List<NewForeignInvasionPlayerRankingInfo>> GetRankDataList()
        {
            if (Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response = await MessageSendHelper.CsRefreshnewforeigninvasionranking(new CS_RefreshNewForeignInvasionRanking());
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    lastUpdateTime = Time.time;
                    selfRank = response.PlayerRanking;
                    selfScore = response.PlayerScore;
                    rankingInfo = response.RankingInfo.ToList();
                }

            }
            return rankingInfo;
        }

        [MessageHandler(MessageId.SC_ClearNewForeignInvasionRanking)]
        private void scClearNewForeignInvasionRanking(SC_ClearNewForeignInvasionRanking response)
        {
            rankingInfo.Clear();
            OnRankInfoChange?.Invoke();
        }

        public void AddTestData()
        {
            buildInfo.Clear();
            buildInfo[1] = new BuildInfo { BuildId = 1, remainWave = 100, totalWave = 1000 };
            buildInfo[3] = new BuildInfo { BuildId = 3, remainWave = 100, totalWave = 1000 };
            buildInfo[6] = new BuildInfo { BuildId = 6, remainWave = 100, totalWave = 1000 };
            buildInfo[9] = new BuildInfo { BuildId = 9, remainWave = 100, totalWave = 1000 };
            buildInfo[13] = new BuildInfo { BuildId = 13, remainWave = 100, totalWave = 1000 };
        }
    }


}
