using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public abstract class MissionLoader
    {
        public List<DailyMissionInfo> dailyMissionInfos;
        public abstract ETTask<RetCode> ClaimReward(int MissionId);
        public abstract void Sort();
        public abstract void DoUpdate(object obj);
        public abstract event Action OnDataUpdated;
    }

    public class DailyMissionInfo
    {
        public enum EnumMissionType
        {
            DailyMission,
            MistSeasonMission,
            MistMazeMisson,
            StoneRiftMission,
        }

        public EnumMissionType MissionType { get; private set; }
        public TargetTypeEnum MissionTargetType { get; private set; }
        public int MissionId { get; private set; }
        public int TargetCount { get; private set; }
        public int MissionDes { get; private set; }
        public int MissionDes2 { get; private set; }
        public List<List<int>> MissionFinishRewards { get; private set; }
        public RewardView FeatBonus { get; private set; }
        public int Progress;

        public MissionStatusEnum Status;
        public bool isLock { get { return GameDocument.Instance.MissionManager.MissionUnLock(MissionTargetType); } }

        public int GetWeight()
        {
            int weight = 0;
            switch (Status)
            {
                case Proto.MissionStatusEnum.MseUnFinished:
                    weight = 900; break;
                case Proto.MissionStatusEnum.MseFinished:
                    weight = 800; break;
                case Proto.MissionStatusEnum.MseFinishedAndClaim:
                    weight = 10000000; break;
            }
            weight += isLock ? 100 * MissionId : MissionId;
            return weight;
        }

        public void RestInfo()
        {
            Status = MissionStatusEnum.MseUnFinished;
            Progress = 0;
        }

        public void UpdateTargetMission(TargetMission mission)
        {
            if (mission != null)
            {
                Status = mission.Status;
                Progress = mission.Progress;
            }
            else
            {
                Status = MissionStatusEnum.MseUnFinished;
                Progress = 0;
            }
        }

        public DailyMissionInfo(TargetMission mission,
            EnumMissionType missionType,
            int targetCount,
            int missionDes,
            int missionDes2,
            List<List<int>> missionFinishRewards,
            TargetTypeEnum missionTargetType,
            int missionId
            )
        {
            MissionType = missionType;
            TargetCount = targetCount;
            MissionDes = missionDes;
            MissionDes2 = missionDes2;
            MissionFinishRewards = missionFinishRewards;
            MissionTargetType = missionTargetType;

            foreach (var rewarddata in MissionFinishRewards)
            {
                if (rewarddata[1] == 1115)
                {
                    FeatBonus = new RewardView(rewarddata);
                    break;
                }
            }
            MissionId = missionId;
            UpdateTargetMission(mission);
        }

        public DailyMissionInfo(EnumMissionType missionType, Mission config, TargetMission mission)
            : this(mission,
                 missionType,
                 config.targetcount,
                 config.missiondesc,
                 0,
                 config.finishreward,
                 (TargetTypeEnum)config.missiontype,
                 config.id
                 )
        {
        }
        public DailyMissionInfo(DailyMission config, TargetMission mission)
            : this(mission,
                 EnumMissionType.DailyMission,
                 config.targetcount,
                 config.missiondesc,
                 config.desc2,
                 config.finishreward,
                 (TargetTypeEnum)config.missiontype,
                 config.id
                 )
        {
        }
        public DailyMissionInfo(MistSeasonMission config, TargetMission mission)
            : this(mission,
                 EnumMissionType.MistSeasonMission,
                 config.targetcount,
                 config.missiondesc,
                 0,
                 config.finishreward,
                 TargetTypeEnum.TteFinishedDailyMission,
                 config.id
                 )
        {
        }

        /// <summary>
        /// 矿区成就，服务器需要传StoneRiftAchievement的id，所以吧missionid存成StoneRiftAchievement的id
        /// </summary>
        public DailyMissionInfo(StoneRiftAchievement stoneconfig, Mission config, TargetMission mission)
            : this(mission,
                 EnumMissionType.StoneRiftMission,
                 config.targetcount,
                 config.missiondesc,
                 0,
                 stoneconfig.reward,
                 (TargetTypeEnum)config.missiontype,
                 stoneconfig.id
                 )
        {
        }
    }

    public class AchievementInfo
    {
        public Achievement achievementConfig;

        public int Progress;

        //public int TypeLv;

        public int Type;

        public int Count;

        public int RewardId;

        public MissionStatusEnum Status;

        private AchievmentPro m_AchievmentPro;
        private int m_CurIndex;

        public bool isLock;
        public int CurIndex { get => m_CurIndex; set => m_CurIndex = value; }

        public AchievementInfo(Achievement config, AchievmentPro mission, int CurIndex)
        {
            achievementConfig = config;
            //TypeLv = config.typelv;
            Type = config.type;
            m_AchievmentPro = mission;
            this.CurIndex = CurIndex;
            Setdata();
            isLock = GameDocument.Instance.MissionManager.MissionUnLock((TargetTypeEnum)achievementConfig.type);
        }
        private void Setdata()
        {
            if (m_AchievmentPro != null)
            {
                Progress = m_AchievmentPro.CurPro;
                if (CurIndex < achievementConfig.targetcount.Count)
                {
                    Count = achievementConfig.targetcount[CurIndex][0];
                    RewardId = achievementConfig.targetcount[CurIndex][1];
                }
                if (m_AchievmentPro.CurPro >= Count)
                {
                    Status = MissionStatusEnum.MseFinished;
                }
                else if (m_AchievmentPro.CurPro < Count)
                {
                    Status = MissionStatusEnum.MseUnFinished;
                }
            }
            else
            {
                Status = MissionStatusEnum.MseUnFinished;
                Progress = 0;
                Count = 0;
                RewardId = 0;
            }
        }
        public void Updata(AchievmentPro mission)
        {
            m_AchievmentPro = mission;
            for (int i = 0; i < achievementConfig.targetcount.Count; i++)
            {
                if (!m_AchievmentPro.ClaimedIndex.Contains(i))
                {
                    CurIndex = i;
                    break;
                }
            }
            Setdata();
        }
    }
    public class MissionManager : GameDocManagerBase
    {
        public MultiKeyDictionary<DailyMission> DailyMissionConfig => GameDoc.ExcelLoader.GetExcelData<DailyMission>();
        private MultiKeyDictionary<MistSeasonMission> MistSeasonMissionConfig;
        private MultiKeyDictionary<Achievement> AchievementConfig;
        private MultiKeyDictionary<Mission> MissionConfig => GameDocument.Instance.ExcelLoader.GetExcelData<Mission>();

        public List<DailyMissionInfo> DailyMissionInfos { get => dailyMissionInfos; }
        public List<DailyMissionInfo> MistSeasonMissionInfos { get => mistSeasonMissionInfos; }
        public List<AchievementInfo> TargetMissions { get => targetMissions; }

        public Dictionary<int, TargetMission> growthMissionInfos;
        public List<Mission> funcMissions;
        public List<Mission> levelMissions;
        public List<GrowthItemData> lvlData;
        public List<GrowthItemData> funcData;

        private List<DailyMissionInfo> dailyMissionInfos;
        private List<DailyMissionInfo> mistSeasonMissionInfos;
        private List<AchievementInfo> targetMissions;


        public delegate void OnDailyMissionUpdateHandle();
        public event OnDailyMissionUpdateHandle OnDailyMissionUpdate;
        public event Action OnMistSeasonMissionUpdate;

        public delegate void OnAchievementUpdateHandle();
        public event OnAchievementUpdateHandle OnAchievementUpdate;

        //成长数据更新
        public Action OnGrowthMissionUpdate;
        //领取成长任务奖励
        public Action OnMissionRewardGet;

        public Action GrowthStatusUpdate;


        protected override void OnInit()
        {
            dailyMissionInfos = new List<DailyMissionInfo>();
            targetMissions = new List<AchievementInfo>();
            AchievementConfig = GameDoc.ExcelLoader.GetExcelData<Achievement>();
            mistSeasonMissionInfos = new List<DailyMissionInfo>();
            MistSeasonMissionConfig = GameDoc.ExcelLoader.GetExcelData<MistSeasonMission>();
            funcData = new List<GrowthItemData>();
            lvlData = new List<GrowthItemData>();
            var grow = GameDocument.Instance.PlayerManager.GrowthTrackConfig["id"][1];
            funcMissions = new List<Mission>();
            foreach (var id in grow.missionlist)
            {
                var mission = GetMissionByID(id);
                funcMissions.Add(mission);
                funcData.Add(new GrowthItemData()
                {
                    missionID = mission.id,
                    missionCfg = mission
                });
            }
            grow = GameDocument.Instance.PlayerManager.GrowthTrackConfig["id"][2];
            levelMissions = new List<Mission>();
            foreach (var id in grow.missionlist)
            {
                var mission = GetMissionByID(id);
                levelMissions.Add(mission);
                lvlData.Add(new GrowthItemData()
                {
                    missionID = mission.id,
                    missionCfg = mission
                });
            }

            growthMissionInfos = new Dictionary<int, TargetMission>();
        }
        public override void Reset()
        {
            dailyMissionInfos.Clear();
            targetMissions.Clear();
            MistSeasonMissionInfos.Clear();
            growthMissionInfos.Clear();
            //funcData.Clear();
            //lvlData.Clear();
        }
        public void MissionGo(TargetTypeEnum dailyMissionTypeEnum, Action action)
        {
            switch (dailyMissionTypeEnum)
            {
                case TargetTypeEnum.TeeFeatsCumuGain:
                case TargetTypeEnum.TteFinishedDailyMission:
                    TargetManager.GoToView(TargetView.Dailymission, action);
                    break;
                case TargetTypeEnum.TteCumuSettleOnHookReward:
                    TargetManager.GoToView(TargetView.MainLine, action);
                    break;
                case TargetTypeEnum.TteCumuMineFightOrOccpy:
                    TargetManager.GoToView(TargetView.MiningArea, action);
                    break;
                case TargetTypeEnum.TteCumuLevelUpPet:
                    TargetManager.GoToView(TargetView.PetPackage, action);
                    break;
                case TargetTypeEnum.TteCumuAwakePet:
                    TargetManager.GoToView(TargetView.PetAwakUp, action);
                    break;
                case TargetTypeEnum.TeeArtifactUnlock:
                case TargetTypeEnum.TeeArtifactLvReach:
                case TargetTypeEnum.TeeArtifactStarReach:
                    TargetManager.GoToView(TargetView.Artifact, action);
                    break;
                case TargetTypeEnum.TteMistLevel:
                case TargetTypeEnum.TteCumuOpenMistBox:
                case TargetTypeEnum.TteCumuMistKillPlayer:
                case TargetTypeEnum.TteMistContinuousKillPlayer:
                case TargetTypeEnum.TteCumuMistKillBoss:
                case TargetTypeEnum.TteCumuMistBattleVictory:
                case TargetTypeEnum.TteMistSeasonTaskOpenBoxCount:
                case TargetTypeEnum.TteMistSeasonTaskUseItemCount:
                case TargetTypeEnum.TteMistSeasonTaskKillBossCount:
                    //case TargetTypeEnum.TteMistSeasonTaskReachIntegral:
                    TargetManager.GoToView(TargetView.MistForest, action);
                    break;
                case TargetTypeEnum.TteCumuFinishedPetEntrust:
                    TargetManager.GoToView(TargetView.PetDelegate, action);
                    break;
                case TargetTypeEnum.TteCumuJoinPatrol:
                case TargetTypeEnum.TeePatrolOpenBox:
                case TargetTypeEnum.TeePatrolSpecialGreedFinish:
                    TargetManager.GoToView(TargetView.Patrol, action);
                    break;
                case TargetTypeEnum.TteCumuJoinCourageBattle:
                    TargetManager.GoToView(TargetView.CourageTrial, action);
                    break;
                case TargetTypeEnum.TeeMainLineQuickOnHook:
                case TargetTypeEnum.TtePlayerLvReach:
                    TargetManager.GoToView(TargetView.MainLine, action);
                    break;
                case TargetTypeEnum.TteCumuPetLevelReach:
                    TargetManager.GoToView(TargetView.PetPackage, action);
                    break;
                case TargetTypeEnum.TteRuneIntensifyLv:
                    TargetManager.GoToView(TargetView.PetRune, action);
                    break;
                case TargetTypeEnum.TteCumuGainPet:
                    TargetManager.GoToView(TargetView.PetPackage, action);
                    break;
                case TargetTypeEnum.TteCumuGainRune:
                    TargetManager.GoToView(TargetView.PetRune, action);
                    break;
                case TargetTypeEnum.TtePassMianLineChapter:
                    TargetManager.GoToView(TargetView.MainLine, action);
                    break;
                case TargetTypeEnum.TtePassSpireLv:
                    TargetManager.GoToView(TargetView.EndlessSpire);
                    break;
                case TargetTypeEnum.TteCumuPassGoldResCopy:
                case TargetTypeEnum.TteCumuPassCrystalResCopy:
                case TargetTypeEnum.TteCumuPassSoulResCopy:
                case TargetTypeEnum.TteCumuPassRuneResCopy:
                case TargetTypeEnum.TteCumuJoinResCopy:
                case TargetTypeEnum.TteCumuPassAwakeResCopy:
                    TargetManager.GoToView(TargetView.ResourceBattle);
                    break;
                case TargetTypeEnum.TteCumuCommonDrawCard:
                case TargetTypeEnum.TteCumuHighDrwaCard:
                    TargetManager.GoToView(TargetView.DrawCard);
                    break;
                case TargetTypeEnum.TteCumuCallAncient:
                    TargetManager.GoToView(TargetView.AncientCall);
                    break;
                case TargetTypeEnum.TteCumuPetTransfer:
                    TargetManager.GoToView(TargetView.AncientCall);
                    break;
                case TargetTypeEnum.TteCumuUpPetStar:
                    TargetManager.GoToView(TargetView.PetPackage);
                    break;
                case TargetTypeEnum.TteCumuCompoundPet:
                    TargetManager.GoToView(TargetView.PetPackageDebris);
                    break;
                case TargetTypeEnum.TteCumuManualRefreshBlack:
                case TargetTypeEnum.TteCumuConsumeCoupon:
                    TargetManager.GoToView(TargetView.ShopBlackMarket);
                    break;
                case TargetTypeEnum.TteCumuPassCouragePoint:
                    TargetManager.GoToView(TargetView.CourageTrial);
                    break;
                case TargetTypeEnum.TteCumuOccupyMine:
                case TargetTypeEnum.TeeMineFinishedFriendHelp:
                case TargetTypeEnum.TteFarmOfferPrice:
                case TargetTypeEnum.TteFarmSteal:
                case TargetTypeEnum.TteFarmOccupy:
                case TargetTypeEnum.TteStoneRiftAdvancedFactory:
                case TargetTypeEnum.TteStoneRiftClaimRes:
                case TargetTypeEnum.TteStoneRiftFactoryLevelReach:
                case TargetTypeEnum.TteStoneRiftMineLv:
                case TargetTypeEnum.TteStoneRiftStealRes:
                case TargetTypeEnum.TteStoneRiftUnlockFactory:
                case TargetTypeEnum.TteStoneRiftUnlockMoreGoods:
                case TargetTypeEnum.TteStoneRiftUseOverLoad:
                    TargetManager.GoToView(TargetView.MiningArea, action);
                    break;
                case TargetTypeEnum.TteCumuKillPatrolBoss:
                case TargetTypeEnum.TtePatrolFightAboveGreed:
                case TargetTypeEnum.TtePatrolBuySaleManGoods:
                    TargetManager.GoToView(TargetView.Patrol);
                    break;
                case TargetTypeEnum.TteCumuKillForInvMonster:
                case TargetTypeEnum.TteCumuKillForInvBoss:
                    TargetManager.GoToView(TargetView.EnemyIntrusion);
                    break;
                case TargetTypeEnum.TteCumuConsumeDiamond:
                    break;
                case TargetTypeEnum.TteCumuExchangeGold:
                    TargetManager.GoToView(TargetView.ExchangeGold);
                    break;
                case TargetTypeEnum.TteCumuRuneIntensify:
                    TargetManager.GoToView(TargetView.PetRune);
                    break;
                case TargetTypeEnum.TteCumuBuyGoods:
                    TargetManager.GoToView(TargetView.ShopPet);
                    break;
                case TargetTypeEnum.TteCumuPetAwakeRech:
                    TargetManager.GoToView(TargetView.PetPackage);
                    break;
                case TargetTypeEnum.TteCumuLogin:
                    break;
                case TargetTypeEnum.TtePetDischarge:
                    TargetManager.GoToView(TargetView.FreeCaptiveAnimals);
                    break;
                case TargetTypeEnum.TtePlayerFriendReach:
                    TargetManager.GoToView(TargetView.FriendView);
                    break;
                case TargetTypeEnum.TeePlayerCumuRechargeCoupon:
                case TargetTypeEnum.TeePlayerRechargeCoupon:
                    TargetManager.GoToView(TargetView.Recharge);
                    break;
                case TargetTypeEnum.TeeArenaCumuBattle:
                case TargetTypeEnum.TeeArenaCumuGainScore:
                case TargetTypeEnum.TeeArenaDanReach:
                    TargetManager.GoToView(TargetView.Arena);
                    break;
                case TargetTypeEnum.TeeGrowthFundLvl:
                    TargetManager.GoToView(TargetView.BuyGrowthFund);
                    break;
                case TargetTypeEnum.TteCumuSignIn:
                    TargetManager.GoToView(TargetView.SignIn);
                    break;
                case TargetTypeEnum.TtePetRestore:
                    TargetManager.GoToView(TargetView.PetRestore);
                    break;
                case TargetTypeEnum.TeeBossTowerDefeatBoss:
                case TargetTypeEnum.TeeBossTowerUnlockLvReach:
                case TargetTypeEnum.TeeBossTowerCumuJoin:
                    TargetManager.GoToView(TargetView.BossTower);
                    break;
                case TargetTypeEnum.TteMatchArenaRankJion:
                case TargetTypeEnum.TteMatchArenaRankWin:
                case TargetTypeEnum.TteMatchArenaRank3Win:
                case TargetTypeEnum.TteMatchArenaLtJion:
                case TargetTypeEnum.TteMatchArenaLtWin:
                case TargetTypeEnum.TteMatchArenaLt3Win:
                case TargetTypeEnum.TteMatchArenaLtGuess:
                case TargetTypeEnum.TteMatchArenaLtGuessWin:
                    TargetManager.GoToView(TargetView.Qualifying);
                    break;
                case TargetTypeEnum.TteCrossArenaHonor1001:
                case TargetTypeEnum.TteCrossArenaHonor1002:
                case TargetTypeEnum.TteCrossArenaHonor1003:
                case TargetTypeEnum.TteCrossArenaHonor1004:
                case TargetTypeEnum.TteCrossArenaHonor1005:
                case TargetTypeEnum.TteCrossArenaHonor1006:
                case TargetTypeEnum.TteCrossArenaHonor1007:
                case TargetTypeEnum.TteCrossArenaHonor1008:
                case TargetTypeEnum.TteCrossArenaHonor1101:
                case TargetTypeEnum.TteCrossArenaHonor1102:
                case TargetTypeEnum.TteCrossArenaHonor1103:
                case TargetTypeEnum.TteCrossArenaHonor1104:
                case TargetTypeEnum.TteCrossArenaHonor1105:
                case TargetTypeEnum.TteCrossArenaHonor1106:
                case TargetTypeEnum.TteCrossArenaHonor1107:
                case TargetTypeEnum.TteCrossArenaHonor1108:
                case TargetTypeEnum.TteCrossArenaHonor1109:
                case TargetTypeEnum.TteCrossArenaHonor1110:
                case TargetTypeEnum.TteCrossArenaHonor1201:
                case TargetTypeEnum.TteCrossArenaHonor1202:
                case TargetTypeEnum.TteCrossArenaHonor1203:
                case TargetTypeEnum.TteCrossArenaHonor1204:
                case TargetTypeEnum.TteCrossArenaHonor1205:
                case TargetTypeEnum.TteCrossArenaHonor1206:
                case TargetTypeEnum.TteCrossArenaHonor1207:
                case TargetTypeEnum.TteCrossArenaHonor1208:
                case TargetTypeEnum.TteCrossArenaHonor1301:
                case TargetTypeEnum.TteCrossArenaHonor1302:
                case TargetTypeEnum.TteCrossArenaHonor1303:
                case TargetTypeEnum.TteCrossArenaHonor1304:
                case TargetTypeEnum.TteCrossArenaHonor1305:
                case TargetTypeEnum.TteCrossArenaHonor1306:
                case TargetTypeEnum.TteCrossArenaHonor1307:
                case TargetTypeEnum.TteCrossArenaHonor1308:
                    TargetManager.GoToView(TargetView.CrossArena);
                    break;
                case TargetTypeEnum.TteCrossArenaPvp:
                    TargetManager.GoToView(TargetView.CompareFight, action);
                    break;
                case TargetTypeEnum.TteCrossArenaXsfb:
                    TargetManager.GoToView(TargetView.OfferReward, action);
                    break;
                case TargetTypeEnum.TteCrossArenaJion:
                case TargetTypeEnum.TteCrossArenaTeam:
                case TargetTypeEnum.TteCrossArenaGuess:
                case TargetTypeEnum.TteCrossArenaQfs:
                case TargetTypeEnum.TteCrossArenaCotwin:
                case TargetTypeEnum.TteCrossArenaGradelvReach:
                case TargetTypeEnum.TteCrossArenaSceneidreach:
                case TargetTypeEnum.TteCrazyDuelCompleteBattle:
                case TargetTypeEnum.TteCrossArenaYserialWinXtime:
                    TargetManager.GoToView(TargetView.CrossArena, action);
                    break;
                case TargetTypeEnum.TeeGemCumuGain:
                case TargetTypeEnum.TeeGemLvReach:
                    TargetManager.GoToView(TargetView.PetGem);
                    break;
                case TargetTypeEnum.TtePetCumuPetStarReach:
                    TargetManager.GoToView(TargetView.PetAdvance);
                    break;
                case TargetTypeEnum.TteTrainScore:
                    TargetManager.GoToView(TargetView.MainLine);
                    break;
                case TargetTypeEnum.TteStoneRiftScienceLvMax:
                case TargetTypeEnum.TteStoneRiftUnlockAllScience:
                case TargetTypeEnum.TteStoneRiftUnlockScience:
                case TargetTypeEnum.TteStoneRiftUpScienceLv:
                    TargetManager.GoToView(TargetView.StoneRiftSkill, action);
                    break;
                case TargetTypeEnum.TtePetDischargeOrRestore:
                    TargetManager.GoToView(TargetView.PetRestore, action);
                    break;
                default:
                    break;
            }



        }

        public string MissionTips(TargetTypeEnum dailyMissionTypeEnum)
        {
            switch (dailyMissionTypeEnum)
            {
                case TargetTypeEnum.TeeFeatsCumuGain:
                case TargetTypeEnum.TteFinishedDailyMission:
                    return string.Empty;
                case TargetTypeEnum.TteCumuSettleOnHookReward:
                    return TargetManager.GetLockTip(TargetView.MainLine);
                case TargetTypeEnum.TteCumuMineFightOrOccpy:
                    return TargetManager.GetLockTip(TargetView.MiningArea);
                case TargetTypeEnum.TteCumuLevelUpPet:
                    return TargetManager.GetLockTip(TargetView.PetPackage);
                case TargetTypeEnum.TteCumuAwakePet:
                    return TargetManager.GetLockTip(TargetView.PetAwakUp);
                case TargetTypeEnum.TteMistLevel:
                case TargetTypeEnum.TteCumuOpenMistBox:
                case TargetTypeEnum.TteCumuMistKillPlayer:
                case TargetTypeEnum.TteMistContinuousKillPlayer:
                case TargetTypeEnum.TteCumuMistKillBoss:
                case TargetTypeEnum.TteCumuMistBattleVictory:
                case TargetTypeEnum.TteMistSeasonTaskOpenBoxCount:
                case TargetTypeEnum.TteMistSeasonTaskUseItemCount:
                case TargetTypeEnum.TteMistSeasonTaskKillBossCount:
                    return TargetManager.GetLockTip(TargetView.MistForest);
                case TargetTypeEnum.TteCumuFinishedPetEntrust:
                    return TargetManager.GetLockTip(TargetView.PetDelegate);
                case TargetTypeEnum.TteCumuJoinPatrol:
                    return TargetManager.GetLockTip(TargetView.Patrol);
                case TargetTypeEnum.TteCumuJoinCourageBattle:
                    return TargetManager.GetLockTip(TargetView.CourageTrial);
                case TargetTypeEnum.TeeMainLineQuickOnHook:
                    return TargetManager.GetLockTip(TargetView.MainLineQuickHook);
                case TargetTypeEnum.TtePlayerLvReach:
                    return TargetManager.GetLockTip(TargetView.MainLine);
                case TargetTypeEnum.TteCumuPetLevelReach:
                    return TargetManager.GetLockTip(TargetView.PetPackage);
                case TargetTypeEnum.TteRuneIntensifyLv:
                    return TargetManager.GetLockTip(TargetView.PetRune);
                case TargetTypeEnum.TteCumuGainPet:
                    return TargetManager.GetLockTip(TargetView.PetPackage);
                case TargetTypeEnum.TteCumuGainRune:
                    return TargetManager.GetLockTip(TargetView.PetRune);
                case TargetTypeEnum.TtePassMianLineChapter:
                    return TargetManager.GetLockTip(TargetView.MainLine);
                case TargetTypeEnum.TtePassSpireLv:
                    return TargetManager.GetLockTip(TargetView.EndlessSpire);
                case TargetTypeEnum.TteCumuPassGoldResCopy:
                case TargetTypeEnum.TteCumuPassCrystalResCopy:
                case TargetTypeEnum.TteCumuPassSoulResCopy:
                case TargetTypeEnum.TteCumuPassRuneResCopy:
                case TargetTypeEnum.TteCumuJoinResCopy:
                case TargetTypeEnum.TteCumuPassAwakeResCopy:
                    return TargetManager.GetLockTip(TargetView.ResourceBattle);
                case TargetTypeEnum.TteCumuCommonDrawCard:
                case TargetTypeEnum.TteCumuHighDrwaCard:
                    return TargetManager.GetLockTip(TargetView.DrawCard);
                case TargetTypeEnum.TteCumuCallAncient:
                    return TargetManager.GetLockTip(TargetView.AncientCall);
                case TargetTypeEnum.TteCumuPetTransfer:
                    return TargetManager.GetLockTip(TargetView.AncientCall);
                case TargetTypeEnum.TteCumuUpPetStar:
                    return TargetManager.GetLockTip(TargetView.PetPackage);
                case TargetTypeEnum.TteCumuCompoundPet:
                    return TargetManager.GetLockTip(TargetView.PetPackageDebris);
                case TargetTypeEnum.TteCumuManualRefreshBlack:
                    return TargetManager.GetLockTip(TargetView.ShopBlackMarket);
                case TargetTypeEnum.TteCumuPassCouragePoint:
                    return TargetManager.GetLockTip(TargetView.CourageTrial);
                case TargetTypeEnum.TteCumuOccupyMine:
                case TargetTypeEnum.TeeMineFinishedFriendHelp:
                    return TargetManager.GetLockTip(TargetView.MiningArea);
                case TargetTypeEnum.TteCumuKillPatrolBoss:
                case TargetTypeEnum.TeePatrolOpenBox:
                case TargetTypeEnum.TeePatrolSpecialGreedFinish:
                    return TargetManager.GetLockTip(TargetView.Patrol);
                case TargetTypeEnum.TteCumuKillForInvMonster:
                    return string.Empty;
                case TargetTypeEnum.TteCumuKillForInvBoss:
                    return string.Empty;
                case TargetTypeEnum.TteCumuConsumeDiamond:
                    return string.Empty;
                case TargetTypeEnum.TteCumuExchangeGold:
                    return TargetManager.GetLockTip(TargetView.ExchangeGold);
                case TargetTypeEnum.TteCumuRuneIntensify:
                    return TargetManager.GetLockTip(TargetView.PetRune);
                case TargetTypeEnum.TteCumuBuyGoods:
                    return TargetManager.GetLockTip(TargetView.ShopPet);
                case TargetTypeEnum.TteCumuPetAwakeRech:
                    return TargetManager.GetLockTip(TargetView.PetPackage);
                case TargetTypeEnum.TteCumuLogin:
                    return string.Empty;
                case TargetTypeEnum.TtePetDischarge:
                    return TargetManager.GetLockTip(TargetView.FreeCaptiveAnimals);
                case TargetTypeEnum.TeeArenaCumuBattle:
                case TargetTypeEnum.TeeArenaCumuGainScore:
                case TargetTypeEnum.TeeArenaDanReach:
                    return TargetManager.GetLockTip(TargetView.Arena);
                case TargetTypeEnum.TeeBossTowerDefeatBoss:
                case TargetTypeEnum.TeeBossTowerUnlockLvReach:
                case TargetTypeEnum.TeeBossTowerCumuJoin:
                    return TargetManager.GetLockTip(TargetView.BossTower);
                case TargetTypeEnum.TeeGemCumuGain:
                case TargetTypeEnum.TeeGemLvReach:
                    return TargetManager.GetLockTip(TargetView.PetGem);
                case TargetTypeEnum.TtePetCumuPetStarReach:
                    return TargetManager.GetLockTip(TargetView.PetAdvance);
                case TargetTypeEnum.TteCrossArenaHonor1001:
                case TargetTypeEnum.TteCrossArenaHonor1002:
                case TargetTypeEnum.TteCrossArenaHonor1003:
                case TargetTypeEnum.TteCrossArenaHonor1004:
                case TargetTypeEnum.TteCrossArenaHonor1005:
                case TargetTypeEnum.TteCrossArenaHonor1006:
                case TargetTypeEnum.TteCrossArenaHonor1007:
                case TargetTypeEnum.TteCrossArenaHonor1008:
                case TargetTypeEnum.TteCrossArenaHonor1101:
                case TargetTypeEnum.TteCrossArenaHonor1102:
                case TargetTypeEnum.TteCrossArenaHonor1103:
                case TargetTypeEnum.TteCrossArenaHonor1104:
                case TargetTypeEnum.TteCrossArenaHonor1105:
                case TargetTypeEnum.TteCrossArenaHonor1106:
                case TargetTypeEnum.TteCrossArenaHonor1107:
                case TargetTypeEnum.TteCrossArenaHonor1108:
                case TargetTypeEnum.TteCrossArenaHonor1109:
                case TargetTypeEnum.TteCrossArenaHonor1110:
                case TargetTypeEnum.TteCrossArenaHonor1201:
                case TargetTypeEnum.TteCrossArenaHonor1202:
                case TargetTypeEnum.TteCrossArenaHonor1203:
                case TargetTypeEnum.TteCrossArenaHonor1204:
                case TargetTypeEnum.TteCrossArenaHonor1205:
                case TargetTypeEnum.TteCrossArenaHonor1206:
                case TargetTypeEnum.TteCrossArenaHonor1207:
                case TargetTypeEnum.TteCrossArenaHonor1208:
                case TargetTypeEnum.TteCrossArenaHonor1301:
                case TargetTypeEnum.TteCrossArenaHonor1302:
                case TargetTypeEnum.TteCrossArenaHonor1303:
                case TargetTypeEnum.TteCrossArenaHonor1304:
                case TargetTypeEnum.TteCrossArenaHonor1305:
                case TargetTypeEnum.TteCrossArenaHonor1306:
                case TargetTypeEnum.TteCrossArenaHonor1307:
                case TargetTypeEnum.TteCrossArenaHonor1308:
                    return TargetManager.GetLockTip(TargetView.CrossArena);
                case TargetTypeEnum.TteTrainScore:
                    return TargetManager.GetLockTip(TargetView.MainLine);
                case TargetTypeEnum.TtePetDischargeOrRestore:
                    return TargetManager.GetLockTip(TargetView.PetRestore);
                case TargetTypeEnum.TteCrossArenaPvp:
                case TargetTypeEnum.TteCrossArenaXsfb:
                case TargetTypeEnum.TteCrossArenaJion:
                case TargetTypeEnum.TteCrossArenaTeam:
                case TargetTypeEnum.TteCrossArenaGuess:
                case TargetTypeEnum.TteCrossArenaQfs:
                case TargetTypeEnum.TteCrossArenaCotwin:
                case TargetTypeEnum.TteCrossArenaGradelvReach:
                case TargetTypeEnum.TteCrossArenaSceneidreach:
                case TargetTypeEnum.TteCrazyDuelCompleteBattle:
                case TargetTypeEnum.TteCrossArenaYserialWinXtime:
                    return TargetManager.GetLockTip(TargetView.CrossArena);
                default:
                    return string.Empty;
            }
        }
        /// <summary>
        /// 任务是否可以前往
        /// </summary>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public bool CanMissionGo(TargetTypeEnum targetType)
        {
            switch (targetType)
            {
                case TargetTypeEnum.TteCumuLogin:
                    return false;
                default:
                    return true;
            }
        }

        public bool MissionUnLock(TargetTypeEnum dailyMissionTypeEnum)
        {
            switch (dailyMissionTypeEnum)
            {
                case TargetTypeEnum.TteNull: return false;
                case TargetTypeEnum.TeeArenaCumuBattle:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Arena);
                case TargetTypeEnum.TeeFeatsCumuGain:
                case TargetTypeEnum.TteFinishedDailyMission:
                    return false;
                case TargetTypeEnum.TteCumuSettleOnHookReward:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainLine);
                case TargetTypeEnum.TteCumuMineFightOrOccpy:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MiningArea);
                case TargetTypeEnum.TteCumuLevelUpPet:
                case TargetTypeEnum.TteCumuAwakePet:
                    return false;
                case TargetTypeEnum.TteMistLevel:
                case TargetTypeEnum.TteCumuOpenMistBox:
                case TargetTypeEnum.TteCumuMistKillPlayer:
                case TargetTypeEnum.TteMistContinuousKillPlayer:
                case TargetTypeEnum.TteCumuMistKillBoss:
                case TargetTypeEnum.TteCumuMistBattleVictory:
                case TargetTypeEnum.TteMistSeasonTaskOpenBoxCount:
                case TargetTypeEnum.TteMistSeasonTaskUseItemCount:
                case TargetTypeEnum.TteMistSeasonTaskKillBossCount:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MistForest);
                case TargetTypeEnum.TteCumuFinishedPetEntrust:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDelegate);
                case TargetTypeEnum.TteCumuJoinPatrol:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Patrol);
                case TargetTypeEnum.TteCumuJoinCourageBattle:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CourageTrial);
                case TargetTypeEnum.TeeMainLineQuickOnHook:
                case TargetTypeEnum.TtePlayerLvReach:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainLine);
                case TargetTypeEnum.TteCumuPetLevelReach:
                    return false;
                case TargetTypeEnum.TteCumuGainRune:
                    return false;
                case TargetTypeEnum.TteRuneIntensifyLv:
                case TargetTypeEnum.TteCumuRuneIntensify:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment);
                case TargetTypeEnum.TteCumuGainPet:
                    return false;
                case TargetTypeEnum.TtePassMianLineChapter:
                    return false;
                case TargetTypeEnum.TtePassSpireLv:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Endless);
                case TargetTypeEnum.TteCumuPassGoldResCopy:
                case TargetTypeEnum.TteCumuPassCrystalResCopy:
                case TargetTypeEnum.TteCumuPassSoulResCopy:
                case TargetTypeEnum.TteCumuPassRuneResCopy:
                case TargetTypeEnum.TteCumuJoinResCopy:
                case TargetTypeEnum.TteCumuPassAwakeResCopy:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy);
                case TargetTypeEnum.TteCumuCommonDrawCard:
                case TargetTypeEnum.TteCumuHighDrwaCard:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard);
                case TargetTypeEnum.TteCumuCallAncient:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.AncientCall);
                case TargetTypeEnum.TteCumuPetTransfer:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.AncientCall);
                case TargetTypeEnum.TteCumuUpPetStar:
                    return false;
                case TargetTypeEnum.TteCumuCompoundPet:
                    return false;
                case TargetTypeEnum.TteCumuManualRefreshBlack:
                    return false;
                case TargetTypeEnum.TteCumuPassCouragePoint:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CourageTrial);
                case TargetTypeEnum.TteCumuOccupyMine:
                case TargetTypeEnum.TeeMineFinishedFriendHelp:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MiningArea);
                case TargetTypeEnum.TteCumuKillPatrolBoss:
                case TargetTypeEnum.TeePatrolOpenBox:
                case TargetTypeEnum.TeePatrolSpecialGreedFinish:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Patrol);
                case TargetTypeEnum.TteCumuKillForInvMonster:
                    return false;
                case TargetTypeEnum.TteCumuKillForInvBoss:
                    return false;
                case TargetTypeEnum.TteCumuConsumeDiamond:
                    return false;
                case TargetTypeEnum.TteCumuExchangeGold:
                    return false;
                case TargetTypeEnum.TteCumuBuyGoods:
                    return false;
                case TargetTypeEnum.TteCumuPetAwakeRech:
                    return false;
                case TargetTypeEnum.TteCumuLogin:
                    return false;
                case TargetTypeEnum.TtePetDischarge:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge);
                case TargetTypeEnum.TeeBossTowerDefeatBoss:
                case TargetTypeEnum.TeeBossTowerUnlockLvReach:
                case TargetTypeEnum.TeeBossTowerCumuJoin:
                    return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.BossTower);
                case TargetTypeEnum.TeeGemCumuGain:
                case TargetTypeEnum.TeeGemLvReach:
                    return TargetManager.GetUnLock(TargetView.PetGem);
                default:
                    return false;
            }
        }
        public Achievement FindAchievementConfigById(int id)
        {
            var config = AchievementConfig["Id"][id];
            return config;
        }
        public List<Achievement> GetAchievementConfigAll()
        {
            var config = AchievementConfig.ToList();
            return config;
        }

        public Mission GetMissionByID(int id)
        {
            var mission = MissionConfig["id"][id];
            return mission;
        }

        public string GetMissionDesc(int id, int progress)
        {
            var mission = GetMissionByID(id);
            if (mission != null)
            {
                string numText = string.Empty;
                if (progress == mission.targetcount)
                {
                    numText = $"<color=#0cff25>({progress}/{mission.targetcount})</color>";
                }
                else
                {
                    numText = $"<color=#ffffff>(<color=#e60202>{progress}</color>/{mission.targetcount})</color>";
                }
                return string.Format(GameDocument.Instance.StrLib[mission.missiondesc] + numText, mission.targetcount);
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取任务 成就信息
        /// </summary>
        /// <returns></returns>
        public async ETTask GetMissionAchievementInfo()
        {
            var response = await MessageSendHelper.CsClaimtargetinfo(new CS_ClaimTargetInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                dailyMissionInfos.Clear();
                targetMissions.Clear();
                MistSeasonMissionInfos.Clear();

                foreach (DailyMission item in DailyMissionConfig)
                {
                    var info = response.MissionPro.FirstOrDefault(s => s.CfgId == item.id);
                    dailyMissionInfos.Add(new DailyMissionInfo(item, info));
                }
                OnDailyMissionUpdate?.Invoke();

                foreach (var configItem in GetAchievementConfigAll())
                {
                    var pro = response.Achievement.FirstOrDefault(s => s.CfgId == configItem.id);
                    if (pro != null)
                    {
                        for (int i = 0; i < configItem.targetcount.Count; i++)
                        {
                            if (!pro.ClaimedIndex.Contains(i))
                            {
                                targetMissions.Add(new AchievementInfo(configItem, pro, i));
                                break;
                            }
                        }
                    }
                    else
                    {
                        targetMissions.Add(new AchievementInfo(configItem, new AchievmentPro() { CfgId = configItem.id, ClaimedIndex = new Google.Protobuf.Collections.RepeatedField<int>(), CurPro = 0 }, 0));
                    }
                }

                OnAchievementUpdate?.Invoke();

                foreach (MistSeasonMission item in MistSeasonMissionConfig)
                {
                    var info = response.MistSeasonTask.FirstOrDefault(s => s.CfgId == item.id);
                    mistSeasonMissionInfos.Add(new DailyMissionInfo(item, info));
                }
                OnMistSeasonMissionUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public void RestMissInfo()
        {
            foreach (var item in dailyMissionInfos)
            {
                item.RestInfo();
            }
            foreach (var item in mistSeasonMissionInfos)
            {
                item.RestInfo();
            }
            OnDailyMissionUpdate?.Invoke();
            OnMistSeasonMissionUpdate?.Invoke();
        }

        /// <summary>
        /// 领取任务奖励
        /// </summary>
        /// <param name="MissionId"></param>
        public async void ClaimDailyMissionReward(int MissionId)
        {
            var response = await MessageSendHelper.CsClaimdailymissionreward(new CS_ClaimDailyMissionReward() { CfgId = MissionId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        /// <summary>
        /// 领取迷雾森林赛季任务奖励
        /// </summary>
        /// <param name="MissionId"></param>
        public async void ClaimMistSeasonMissionReward(int MissionId)
        {
            var response = await MessageSendHelper.CsClaimmistseasonmissionreward(new CS_ClaimMistSeasonMissionReward() { CfgId = MissionId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        /// <summary>
        /// 领取成就奖励
        /// </summary>
        /// <param name="AchievementId"></param>
        public async void ClaimAchievementReward(int AchievementId, int index)
        {
            var response = await MessageSendHelper.CsClaimachievementreward(new CS_ClaimAchievementReward() { CfgId = AchievementId, Index = index });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var achievement = targetMissions.FirstOrDefault(s => s.achievementConfig.id == AchievementId);
                if (achievement != null)
                {
                    if (response.ClaimedIndex.count < achievement.achievementConfig.targetcount.Count)
                    {
                        achievement.Updata(new AchievmentPro() { CfgId = AchievementId, ClaimedIndex = response.ClaimedIndex, CurPro = achievement.Progress });
                    }
                    else
                    {
                        targetMissions.Remove(achievement);
                    }
                }
                OnAchievementUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        /// <summary>
        /// 刷新任务
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreashDailyMissionPro)]
        private void scRefreashDailyMissionPro(SC_RefreashDailyMissionPro response)
        {
            foreach (var item in response.MissionPro)
            {
                var info = dailyMissionInfos.FirstOrDefault(s => s.MissionId == item.CfgId);
                if (info != null)
                {
                    info.Progress = item.Progress;
                    info.Status = item.Status;
                }
            }
            OnDailyMissionUpdate?.Invoke();
            //GameDoc.MistBattleManager.RuleLoader.MazeRule.mazeMissionListLoader.DoUpdate(response);
        }

        [MessageHandler(MessageId.SC_RefreashMistSeasonMissionPro)]
        private void scRefeashMistSeasonMissionPro(SC_RefreashMistSeasonMissionPro msg)
        {
            foreach (var item in msg.MistSeasonTask)
            {
                var info = mistSeasonMissionInfos.FirstOrDefault(s => s.MissionId == item.CfgId);
                if (info != null)
                {
                    info.Progress = item.Progress;
                    info.Status = item.Status;
                }
            }
            OnMistSeasonMissionUpdate?.Invoke();
        }

        /// <summary>
        /// 刷新成就
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreshAchievement)]
        private void scRefreshAchievement(SC_RefreshAchievement response)
        {
            foreach (var item in response.MissionPro)
            {
                var achievement = targetMissions.FirstOrDefault(s => s.achievementConfig.id == item.CfgId);
                if (achievement != null)
                {
                    if (item.ClaimedIndex.count < achievement.achievementConfig.targetcount.Count)
                    {
                        achievement.Updata(item);
                    }
                    else
                    {
                        targetMissions.Remove(achievement);
                    }
                }
                else
                {
                    Debug.Log($"客户端初始化的所有的配置表，服务器传下来的配置表ID:{item.CfgId}");
                    //var config = FindAchievementConfigById(item.CfgId);
                    //if (config != null)
                    //{
                    //    for (int i = 0; i < config.targetcount.Count; i++)
                    //    {
                    //        if (!item.ClaimedIndex.Contains(i))
                    //        {
                    //            targetMissions.Add(new AchievementInfo(config, item, i));
                    //            break;
                    //        }
                    //    }
                    //}
                }
            }
            OnAchievementUpdate?.Invoke();
        }

        /// <summary>
        /// 获取所有成长任务信息
        /// </summary>
        public async void ClaimGrowthTrackInfo()
        {
            growthMissionInfos.Clear();
            var response = await MessageSendHelper.CsClaimgrowthtrack(new CS_ClaimGrowthTrack());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var mission in response.Missions)
                {
                    growthMissionInfos[mission.CfgId] = mission;
                }
                UpdateAllGrowthItemData();
                OnGrowthMissionUpdate?.Invoke();
                GrowthStatusUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void ClaimGrowthTrackReward(int missionID)
        {
            var msg = new CS_ClaimGrowTrackReward();
            msg.MissionCfgId = missionID;
            var response = await MessageSendHelper.CsClaimgrowtrackreward(msg);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (growthMissionInfos.ContainsKey(missionID))
                {
                    growthMissionInfos[missionID].Status = MissionStatusEnum.MseFinishedAndClaim;
                    UpdateSingleItemData(growthMissionInfos[missionID]);
                }
                OnMissionRewardGet?.Invoke();
                GrowthStatusUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_RefreshGrowTrackProgress)]
        private void scRefreshGrowTrackProgress(SC_RefreshGrowTrackProgress response)
        {
            foreach (var mission in response.Missions)
            {
                if (growthMissionInfos.ContainsKey(mission.CfgId))
                    growthMissionInfos[mission.CfgId] = mission;
                else
                    growthMissionInfos.Add(mission.CfgId, mission);
                UpdateSingleItemData(mission);
            }
            OnGrowthMissionUpdate?.Invoke();
            GrowthStatusUpdate?.Invoke();
        }

        /// <summary>
        /// 更新界面数据列表
        /// </summary>
        private void UpdateAllGrowthItemData()
        {
            foreach (var data in funcData)
            {
                if (growthMissionInfos.ContainsKey(data.missionID))
                    data.missionSt = growthMissionInfos[data.missionID];
            }
            foreach (var data in lvlData)
            {
                if (growthMissionInfos.ContainsKey(data.missionID))
                    data.missionSt = growthMissionInfos[data.missionID];
            }
        }

        private void UpdateSingleItemData(TargetMission mission)
        {
            for (int i = 0, count = funcData.Count; i < count; i++)
            {
                var data = funcData[i];
                if (data.missionID == mission.CfgId)
                {
                    data.missionSt = mission;
                    return;
                }
            }

            for (int i = 0, count = lvlData.Count; i < count; i++)
            {
                var data = lvlData[i];
                if (data.missionID == mission.CfgId)
                {
                    data.missionSt = mission;
                    return;
                }
            }
        }
    }
}
