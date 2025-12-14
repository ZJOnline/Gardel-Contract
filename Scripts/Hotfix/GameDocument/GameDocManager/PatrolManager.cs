using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System.Linq;
using FightLogic_Hotfix.Scripts.Data;
using System;
namespace ETHotfix.GameManager
{


    public partial class PatrolManager : GameDocManagerBase, IRevertableManager, IEnemyFightPowerManger, ISelfFightPowerManger
    {
        private List<List<Proto.PatrolPoint>> patrolMap;
        private List<PatrolPoint> patrolPointList;
        private Proto.PatrolStatus playerStatus;
        //记录上一次点
        private PatrolPoint lastPatroPoint = new PatrolPoint() { X = -1, Y = -1 };


        public List<List<Proto.PatrolPoint>> PatrolMap { get => patrolMap; }
        public List<PatrolPoint> PatrolPointList { get => patrolPointList; }
        public Proto.PatrolStatus PlayerStatus { get => playerStatus; }
        public PatrolChamber Chamber;

        //是否需要显示初始化动画
        public bool NeedDisplayInitEffect = false;
        public PatrolPoint LastPatroPoint { get => lastPatroPoint; }
        /// <summary>
        /// 游戏通关（打过boss关卡）
        /// </summary>
        public bool IsClearance = false;
        public PatrolGreed MaxGreed { get; private set; }

        public TargetMission TargetMission { get; private set; }
        public long MissionEndTime { get; private set; }
        public int RewardUp { get; private set; }

        /// <summary>
        /// 已经显示了的点（包含已探索，未探索，都是能点击的，不包含长亮显示的点（boss 宝箱等））
        /// </summary>
        public List<PatrolPoint> HasShowPoints = new List<PatrolPoint>();

        public List<Reward> needShowReard = new List<Reward>();
        //外援
        public List<PetInfo> ChamberPets = new List<PetInfo>();
        //战斗结算
        /// <summary>
        /// 是否需要请求显示通关奖励
        /// </summary>
        public bool IsNeedRequestDisplayReward { set; get; } = false;
        /// <summary>
        /// 战斗之前的点
        /// </summary>
        public PatrolPoint LastBattlePatroPoint { get; private set; } = new PatrolPoint() { X = -1, Y = -1 };
        public int TodayCreateCount { get; private set; }

        private MultiKeyDictionary<PatrolGreed> patrolGreedConfig;
        private MultiKeyDictionary<VIPConfig> vIPConfig;
        public MultiKeyDictionary<PatrolGreed> PatrolGreedConfig { get => patrolGreedConfig; }
        public MultiKeyDictionary<BuffDisplayCfg> buffDisplayCfg;
        public MultiKeyDictionary<BuffDisplayCfg> BuffDisplayCfg { get => buffDisplayCfg; }
        public MultiKeyDictionary<SaleManGoodsCfg> SaleManGoodsCfgs { private set; get; }
        public MultiKeyDictionary<PatrolMapTypeResConfig> PatrolMapTypeResConfigs { private set; get; }
        public MultiKeyDictionary<PatrolMissionConfig> PatrolMissionConfigs { private set; get; }
        public MultiKeyDictionary<PatrolBuffDetail> PatrolBuffDetails { private set; get; }
        private PatrolConfig patrolConfig;
        public PatrolConfig PatrolConfig { get => patrolConfig; }


        /// <summary>
        /// 初始化地图数据完成
        /// </summary>
        public delegate void PatrolMapHandle();
        public event PatrolMapHandle PatrolMapHandles;

        /// <summary>
        /// 位置移动
        /// </summary>
        public delegate void PatrolPointChangeHandle(PatrolPoint position);
        public event PatrolPointChangeHandle PatrolPointChangeHandles;
        public Action<Pet> PatrolChamberAction;
        /// <summary>
        /// 战斗奖励
        /// </summary>
        /// <param name="patrolFightSave"></param>
        public delegate void PatrolFightHandle();
        public event PatrolFightHandle PatrolFightHandles;

        public delegate void PatrolBattleHandle(PatrolPoint location);
        public event PatrolBattleHandle PatrolBattleHandles;

        /// <summary>
        /// 宝箱奖励
        /// </summary>
        public delegate void PatrolTreasureHandle();
        public event PatrolTreasureHandle PatrolTreasureHandles;

        /// <summary>
        /// 地图探索奖励
        /// </summary>
        public event System.Action<PatrolSearchEvent, int> GetBuffAction;
        public delegate void PatrolExploreHandle(List<int> patrolBuffStatus);
        public event PatrolExploreHandle PatrolExploreHandles;


        /// <summary>
        /// 底图触发
        /// </summary>
        public delegate void PatrolMapTrigger(PatrolPoint patrolPoint);
        public event PatrolMapTrigger PatrolTriggerHandle;

        public delegate void PatrolSucceedHandle();
        public event PatrolSucceedHandle PatrolSucceed;

        /// <summary>
        /// 本次巡逻结束
        /// </summary>
        public delegate void PatrolFinishHandle();
        public event PatrolFinishHandle PatrolFinishHandles;

        public delegate void PatroBeDefeated();
        public event PatroBeDefeated patroBeDefeated;

        public delegate void PatrolPurchaseHandle();
        public event PatrolPurchaseHandle patrolPurchase;

        public event System.Action NeedShowAwards;

        public event System.Action MissionUpdate;
        public event System.Action MissionInitAction;

        public System.Action<int> BuyGoodsAction;

        public event System.Action CombatResultAction;

        PlayerManager playerManager;

        public PetInfo FindPetInfoInTeam(string curpetIdx)
        {
            PetInfo pet = ChamberPets.Find((it) => it.petProto.Id == curpetIdx);
            if (pet == null)
                pet = GameDoc.PetViewManager.FindPetInfoByIdx(curpetIdx);
            return pet;
        }
        protected override void OnInit()
        {
            patrolMap = new List<List<Proto.PatrolPoint>>();
            playerStatus = new PatrolStatus();

            patrolGreedConfig = GameDoc.ExcelLoader.GetExcelData<PatrolGreed>();
            patrolConfig = GameDoc.ExcelLoader.GetExcelData<PatrolConfig>()["id"][1];
            vIPConfig = GameDocument.Instance.ExcelLoader.GetExcelData<VIPConfig>();
            buffDisplayCfg = GameDoc.ExcelLoader.GetExcelData<BuffDisplayCfg>();
            SaleManGoodsCfgs = GameDoc.ExcelLoader.GetExcelData<SaleManGoodsCfg>();
            PatrolMapTypeResConfigs = GameDoc.ExcelLoader.GetExcelData<PatrolMapTypeResConfig>();
            PatrolMissionConfigs = GameDoc.ExcelLoader.GetExcelData<PatrolMissionConfig>();
            PatrolBuffDetails = GameDoc.ExcelLoader.GetExcelData<PatrolBuffDetail>();
            playerManager = GameDocument.Instance.PlayerManager;
            int maxGreedNumber = 0;
            foreach (PatrolGreed it in patrolGreedConfig)
            {
                if (maxGreedNumber < it.greed)
                {
                    MaxGreed = it;
                    maxGreedNumber = it.greed;
                }
            }
        }



        public override void Reset()
        {
            playerStatus = new PatrolStatus();
            Chamber = null;
            patrolMap.Clear();
            lastPatroPoint.X = -1;
            lastPatroPoint.Y = -1;
            ChamberPets.Clear();
            NeedDisplayInitEffect = false;
            IsClearance = false;
            TargetMission = null;
            MissionEndTime = 0;
            RewardUp = 0;
            HasShowPoints.Clear();
            needShowReard.Clear();
            IsNeedRequestDisplayReward = false;
            LastBattlePatroPoint.X = -1;
            LastBattlePatroPoint.Y = -1;
            NewForeignAid = false;
        }

        public int GetGreedValue()
        {
            if (playerStatus.Greed > MaxGreed.greed)
            {
                return MaxGreed.greed;
            }
            return Mathf.Max(0, playerStatus.Greed);
        }

        #region 协议
        /// <summary>
        /// 开启巡逻队
        /// </summary>
        public async void PatrolInit()
        {
            patrolMap.Clear();
            ChamberPets.Clear();
            var response = await MessageSendHelper.CsPatrolinit(new CS_PatrolInit() { });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TodayCreateCount = response.Status.TodayCreateCount;
                lastReqTime = CommonTools.CurrentTimestamp;
                if (response.NewGame)
                {
                    NeedDisplayInitEffect = response.NewGame;
                    GameDoc.PrepareWarManager.SaveBattleWin(BattleSubTypeEnum.BstePatrol, true);
                }

                List<PatrolPoint> patrolPointMain = response.Map.MainLine.Point.ToList();
                patrolMap.Add(patrolPointMain);
                patrolPointList = patrolPointMain.ToList();
                foreach (var it in response.Map.BranchLine)
                {
                    patrolMap.Add(it.Point.ToList());
                    patrolPointList.AddRange(it.Point);
                }
                playerStatus = response.Status;
                Chamber = PlayerStatus.PatrolChamber;
                InitForeignAids();
                IsClearance = false;
                if (playerStatus.DisplayReward == 1)
                {
                    PatrolDisplayRewardRequest();
                }
                else
                {
                    IsNeedRequestDisplayReward = false;
                }
                foreach (var it in patrolPointList)
                {
                    if ((it.MapEnum == PatrolMapEnum.Boss) && (it.Explored == 1))
                    {
                        IsClearance = true;
                        break;
                    }
                }
                LastBattlePatroPoint.X = playerStatus.Location.X;
                LastBattlePatroPoint.Y = playerStatus.Location.Y;
                PatrolMapHandles?.Invoke();
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 位置移动
        /// </summary>
        /// <param name="position"></param>
        public async ETTask PatrolPointChange(PatrolPoint position)
        {
            var response = await MessageSendHelper.CsPatrolpointchange(new CS_PatrolPointChange() { Position = position });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                SetPatrolMap(response.Position);
                playerStatus.Location = response.Position;
                PatrolPointChangeHandles?.Invoke(response.Position);
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
                if (playerStatus.Location.Explored == 1)
                {
                    lastPatroPoint = playerStatus.Location;
                }
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        /// <summary>
        /// 触发地图探索
        /// </summary>
        public async ETTask PatrolExplore(PatrolPoint location, PatrolSearchEvent events)
        {
            var response = await MessageSendHelper.CsPatrolexplore(new CS_PatrolExplore() { Location = location, Event = events });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                playerStatus.Greed = response.Greed;
                playerStatus.Location.Explored = 1;

                SetPatrolMap(response.Location);
                PatrolExploreHandles?.Invoke(response.StatusCollection.ToList());
                GetBuffAction?.Invoke(events, response.Status);
                playerStatus.Location.X = response.Location.X;
                playerStatus.Location.Y = response.Location.Y;
                PatrolPointChangeHandles?.Invoke(playerStatus.Location);
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
                playerStatus.Status = response.StatusCollection;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 触发地图宝箱
        /// </summary>
        public async ETTask PatrolTreasure(PatrolPoint location, bool buy)
        {
            var response = await MessageSendHelper.CsPatroltreasure(new CS_PatrolTreasure() { Location = location, Buy = buy });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                SetPatrolMap(response.Location);
                playerStatus.Location.Explored = 1;
                PatrolTreasureHandles?.Invoke();
                playerStatus.Location.X = response.Location.X;
                playerStatus.Location.Y = response.Location.Y;
                PatrolPointChangeHandles?.Invoke(playerStatus.Location);
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        /// <summary>
        /// 触发地图宝箱
        /// </summary>
        public async ETTask PatrolTrigger(PatrolPoint location)
        {
            var response = await MessageSendHelper.CsPatroltrigger(new CS_PatrolTrigger() { Location = location });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                location.Explored = 1;
                SetPatrolMap(location);
                playerStatus.Location.Explored = 1;
                PatrolTriggerHandle?.Invoke(location);
                playerStatus.Location.X = location.X;
                playerStatus.Location.Y = location.Y;
                PatrolPointChangeHandles?.Invoke(playerStatus.Location);
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
                if (location.MapEnum == PatrolMapEnum.BossKey)
                {
                    playerStatus.ObtainBossKey = true;
                }
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        /// <summary>
        /// 结束本次巡逻
        /// </summary>
        public async void PatrolFinish()
        {
            var response = await MessageSendHelper.CsPatrolfinish(new CS_PatrolFinish() { });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                patrolMap.Clear();
                PatrolFinishHandles?.Invoke();
                TargetMission = null;
                lastPatroPoint.X = -1;
                lastPatroPoint.Y = -1;
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        /// <summary>
        /// 巡逻队失败继续
        /// </summary>
        public async void PatrolReborn()
        {
            if (PlayerStatus.Failure > PatrolConfig.reborntime)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[992]);
                return;
            }
            var response = await MessageSendHelper.CsPatrolreborn(new CS_PatrolReborn() { });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PlayerStatus.NowFailure = 0;
                PlayerStatus.Greed = response.Greed;
                patroBeDefeated?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 购买卷
        /// </summary>
        public async void PatrolPurchase(System.Action<bool> buyAction)
        {
            if (!ResUtil.TryUseResNotShowTip(PatrolConfig.timeroll))
            {
                buyAction?.Invoke(false);
                return;
            }
            var response = await MessageSendHelper.CsPatrolpurchase(new CS_PatrolPurchase() { });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //购买成功后直接复活
                PatrolReborn();
                buyAction?.Invoke(true);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                buyAction?.Invoke(false);
            }

        }
        /// <summary>
        /// 地图点的探索状态赋值
        /// </summary>
        /// <param name="position"></param>
        private void SetPatrolMap(PatrolPoint position)
        {
            for (int i = 0; i < patrolMap.Count; i++)
            {
                var point = patrolMap[i].FirstOrDefault(s => s.X == position.X && s.Y == position.Y);
                if (point != null)
                {
                    point.Explored = position.Explored;
                }
            }
        }
        //[MessageHandler(MessageId.SC_PatrolIfFinish)]
        //public async void OnPatrolIfFinish(SC_PatrolIfFinish sC_PatrolIf)
        //{
        //    if (sC_PatrolIf.Result.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        TodayCreateCount = sC_PatrolIf.TodayCreateCount;
        //        if (sC_PatrolIf.Finish == 1)
        //        {
        //            //GameDocument.Instance.UIManager.ShowUI<ThePatrolView>();
        //            GameDocument.Instance.UIManager.ShowUI<ThePatrolEnterView>();
        //        }
        //        else
        //        {
        //            await SceneSwitcher.BeginSwitchUIOnly<ThePatrolMapView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
        //            {
        //                setProgress(0.1f);
        //                await Awaiters.NextFrame;
        //                setProgress(0.5f);
        //                await Awaiters.NextFrame;
        //                setProgress(1f);
        //                await Awaiters.NextFrame;
        //            });
        //        }
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(sC_PatrolIf.Result.RetCode_, sC_PatrolIf.Result.Params);
        //    }
        //}
        public async ETTask<SC_PatrolIfFinish> PatrolIfFinishRequest()
        {
            var request = await MessageSendHelper.CsPatroliffinish(new CS_PatrolIfFinish());
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TodayCreateCount = request.TodayCreateCount;
            }
            else
            {
                TipsView.ShowTipsView(request.Result.RetCode_, request.Result.Params);
            }
            return request;
        }
        public void PatrolDisplayRewardRequest()
        {
            IsNeedRequestDisplayReward = false;
            MessageSendHelper.Send(new CS_PatrolDisplayReward());
        }
        public void SetNewRewards(List<Reward> rewards)
        {
            needShowReard = rewards;
            NeedShowAwards?.Invoke();
        }
        [MessageHandler(MessageId.SC_PatrolDisplayReward)]
        public void OnPatrolDisplayReward(SC_PatrolDisplayReward reward)
        {
            if (reward.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                playerStatus.DisplayReward = 0;
                //这个为巡逻队的通关奖励（服务器）
                ShowAwardView.Invoke(GetRewards(), () =>
                {
                    GameDoc.PatrolManager.PatrolFinish();
                    GetResEffectView.Invok(reward.Reward.ToList());
                }, GameDocument.Instance.StrLib[607], GameDocument.Instance.StrLib[1065]);
                ShowAwardView.DisableClickMask();
            }
            else
            {
                TipsView.ShowTipsView(reward.Result.RetCode_, reward.Result.Params);
            }
        }
        [MessageHandler(MessageId.SC_PatrolRewardRefresh)]
        void OnPatrolRewardRefresh(SC_PatrolRewardRefresh reward)
        {
            if (reward.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                playerStatus.Reward = reward.RewardList;
            }
            else
            {
                TipsView.ShowTipsView(reward.Result.RetCode_, reward.Result.Params);
            }
        }
        public double lastReqTime;
        public async void ReqPatrolMissionSwitch(bool pause)
        {
            if (TargetMission == null || MissionEndTime == 0 || TargetMission.Status == MissionStatusEnum.MseFinished)//没有限时任务任务以及任务已完成不需要暂停继续任务
            {
                return;
            }
            lastReqTime = CommonTools.CurrentTimestamp;
            var response = await MessageSendHelper.CsPatrolmissionswitch(new CS_PatrolMissionSwitch() { Pause = pause });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        List<Reward> halfReward = new List<Reward>();
        public List<Reward> GetHalfAwards()
        {
            halfReward.Clear();
            var list = GetRewards();
            foreach (Reward reward in list)
            {
                Reward newReward = new Reward();
                if (reward.Id != GameDocument.Instance.GameConfig.featidlist[2])
                {
                    newReward.Count = Mathf.CeilToInt(reward.Count * (GameDocument.Instance.GameConfig.patrolfailrewardrate / PropertyUtil.PROPERTY_RATE));
                }
                else {
                    newReward.Count = reward.Count;
                }
                newReward.Id = reward.Id;
                newReward.RewardType = reward.RewardType;
                halfReward.Add(newReward);
            }
            return halfReward;
        }
        public List<Reward> GetRewards()
        {
            var list = playerStatus.Reward.OrderByDescending((s) =>
              {
                  var detail = RewardView.GetDetailData(s.RewardType, s.Id);
                  return detail.Quality;

              }).ToList();
            int featId = GameDocument.Instance.GameConfig.featidlist[2];
            int count = GameDocument.Instance.GameConfig.patrol_join;
            list.Add(new Reward() { RewardType = RewardTypeEnum.RteItem, Id = featId, Count = count });//添加功勋奖励
            return list;
        }
        public async void RequestPatrolChamber(PatrolPoint patrolPoint, PatrolChamberEvent chamberEvent)
        {
            var response = await MessageSendHelper.CsPatrolchamber(new CS_PatrolChamber() { Location = new PatrolPoint() { X = patrolPoint.X, Y = patrolPoint.Y }, Event = chamberEvent });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //
                SetPatrolMap(response.Location);
                playerStatus.Location.Explored = 1;
                playerStatus.Location.X = response.Location.X;
                playerStatus.Location.Y = response.Location.Y;
                PatrolPointChangeHandles?.Invoke(playerStatus.Location);
                lastPatroPoint.X = playerStatus.Location.X;
                lastPatroPoint.Y = playerStatus.Location.Y;
                Pet pet = patrolPoint.PetList[(int)chamberEvent];
                AddNewForeignAid(pet);
                PatrolChamberAction?.Invoke(pet);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        public async void BuyShop(int goodsId)
        {
            var shellIt = playerStatus.SaleMan.GoodsList.FirstOrDefault((it) => it.GoodsId == goodsId);
            if (shellIt != null)
            {
                if (shellIt.SaleOut)
                {
                    TipsView.ShowTipsView(GameDoc.StrLib[4012]);
                    return;
                }
            }
            else
            {
                Debug.LogError("不该触发的错误");
                return;
            }

            var response = await MessageSendHelper.CsBuypatrolgoods(new CS_BuyPatrolGoods() { GoodsId = goodsId });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var shell = playerStatus.SaleMan.GoodsList.FirstOrDefault((it) => it.GoodsId == goodsId);
                if (shell != null)
                {
                    shell.SaleOut = true;
                }
                BuyGoodsAction?.Invoke(goodsId);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        [MessageHandler(MessageId.SC_PatrolMissionUpdate)]
        public void OnSC_PatrolMissionUpdate(SC_PatrolMissionUpdate response)
        {
            TargetMission = response.UpdateMission;
            MissionEndTime = response.EndTime;
            //奖励提示值
            RewardUp = response.RewardUp;
            MissionUpdate?.Invoke();
        }
        [MessageHandler(MessageId.SC_PatrolMissionInit)]
        public void OnSC_PatrolMissionInit(SC_PatrolMissionInit response)
        {
            TargetMission = response.Mission;
            MissionEndTime = response.EndTime;
            //奖励提示值
            RewardUp = response.RewardUp;
            if (TargetMission.CfgId > 0)
                MissionInitAction?.Invoke();
        }
        public bool HasMission()
        {
            if (TargetMission == null || TargetMission.CfgId == 0)
            {
                return false;
            }
            return true;
        }
        [MessageHandler(MessageId.SC_PatrolBatlleResult)]
        public void OnSC_PatrolBatlleResult(SC_PatrolBatlleResult result)
        {
            if (playerStatus.Location == null)
                return;
            if (result.Location.MapEnum != PatrolMapEnum.Boss)
            {
                LastBattlePatroPoint.X = playerStatus.Location.X;
                LastBattlePatroPoint.Y = playerStatus.Location.Y;
            }
            else//击败boss点播放移动动画
            {
                LastBattlePatroPoint.X = -1;
                LastBattlePatroPoint.Y = -1;
            }

            playerStatus.Status = result.Status;
            playerStatus.Greed = result.Greed;
            playerStatus.Reward = result.Reward;
            playerStatus.Location = result.Location;
            playerStatus.Failure = result.Failure;
            playerStatus.NowFailure = result.NowFailure;
            playerStatus.DisplayReward = result.DisplayReward;
            //将地图点的探索状态赋值
            SetPatrolMap(playerStatus.Location);
            if (playerStatus.DisplayReward == 1)
            {
                IsNeedRequestDisplayReward = true;
            }
            if ((playerStatus.Location.MapEnum == PatrolMapEnum.Boss) && (playerStatus.Location.Explored == 1))
            {
                IsClearance = true;//已通关
            }

            PatrolPointChangeHandles?.Invoke(playerStatus.Location);
            CombatResultAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_PatrolUpdate)]
        public void OnSC_PatrolUpdate(SC_PatrolUpdate patrolUpdate)
        {
            playerStatus.FreeReborn = patrolUpdate.FreeReborn;
            TodayCreateCount = patrolUpdate.TodayCreateCount;
        }
        #endregion

        #region 其他
        private void AddNewForeignAid(Pet pet)
        {
            var config = GameDoc.PetViewManager.FindPetCfgByBookId(pet.PetBookId);
            if (config != null)
            {
                var newPet = new PetInfo(pet, config);
                if (ChamberPets.FirstOrDefault(s => s.InsId == pet.Id) != null)//防止重复添加相同的宠物
                {
                    Debug.LogError("发现有重复加入助阵宠物id=>" + pet.Id);
                    return;
                }
                ChamberPets.Add(newPet);
            }
        }
        public bool NewForeignAid = false;
        public System.Action NewForeignAidAction;
        /// <summary>
        /// 查看了助阵
        /// </summary>
        public void LookNewForeignAid()
        {
            NewForeignAid = false;
            NewForeignAidAction?.Invoke();
        }
        /// <summary>
        /// 发现有新的外援
        /// </summary>
        public void FindNewForeignAid()
        {
            NewForeignAid = true;
            NewForeignAidAction?.Invoke();
        }

        //助阵
        public void InitForeignAids()
        {
            ChamberPets.Clear();
            if (playerStatus.PatrolChamber == null || playerStatus.PatrolChamber.PetList == null)
            {
                return;
            }
            List<Pet> pets = playerStatus.PatrolChamber.PetList.ToList();
            foreach (Pet pet in pets)
            {
                AddNewForeignAid(pet);
            }
        }

        /// <summary>
        /// 长期显示
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool IsAlwaysShow(PatrolPoint point)
        {
            if (point.MapEnum == PatrolMapEnum.Boss)
            {
                return true;
            }
            else if (point.MapEnum == PatrolMapEnum.Treasure)
            {
                if (point.TreasureGreedConfig > 0)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region 配置文件
        public PatrolGreed PatrolGreeddData(int greed)
        {
            if ((MaxGreed != null) && (greed >= MaxGreed.greed))
            {
                return MaxGreed;
            }
            foreach (PatrolGreed patrol in patrolGreedConfig)
            {
                if (greed <= patrol.greed)
                {
                    return patrol;
                }
            }
            return MaxGreed;
        }
        public string GetPatrolEventName(int searchEvent)
        {
            return GameDoc.StrLib[patrolConfig.titles[searchEvent]];
        }
        public BuffDisplayCfg GetBuffDisplayCfg(int buffId)
        {
            BuffDisplayCfg cfg = BuffDisplayCfg["id"][buffId];
            return cfg;
        }
        public List<int> GetTreasureGreedConfig(int index)
        {
            if (GameDoc.GameConfig.treasuregreedconfig.Count > index)
                return GameDoc.GameConfig.treasuregreedconfig[index];
            Debug.LogError(" index大于数组最大索引");
            return new List<int>();
        }
        public SaleManGoodsCfg GetSaleManGoodsCfgs(int goodsId)
        {
            return SaleManGoodsCfgs["id"][goodsId];
        }
        public PatrolMapTypeResConfig GetIconByMapType(PatrolMapEnum type)
        {
            var cfg = PatrolMapTypeResConfigs["id"][(int)type];
            if (cfg != null)
            {
                return cfg;
            }
            return null;
        }
        public PatrolMissionConfig GetCurrentMissionConfig()
        {
            return GetMissionConfig(TargetMission.CfgId);
        }
        public PatrolMissionConfig GetMissionConfig(int id)
        {
            var item = PatrolMissionConfigs["missionid"][id];
            if (item == null)
            {
                Debug.LogError($"not find id {id} in PatrolMissionConfig");
            }
            return item;
        }
        /// <summary>
        /// 获取免费复活次数
        /// </summary>
        /// <returns></returns>
        public int GetFreeRebirthCount()
        {
            return vIPConfig["ID"][playerManager.VipLevel].patrolreborntimes;
        }
        public PatrolBuffDetail GetPatrolBuffDetail(int id)
        {
            return PatrolBuffDetails["buffId"][id];
        }
        public void RevertManager()
        {
            Debug.Log("RevertManager");
            var mapView = GameDoc.UIManager.GetUIViewModel<ThePatrolMapView>();
            if (mapView == null || mapView.UIState == UIObject.EnumViewState.Hidden)//当没有在巡逻队短线重连时情况数据，防止没有受到战斗更新数据，没有更新
            {
                Debug.Log("Rest");
                Reset();
            }
        }


        #endregion

        #region 战力相关
        public BattleSubTypeEnum BattleType => BattleSubTypeEnum.BstePatrol;

        public bool IsMonseterPowerFromSever => true;

        public long GetMonsterFightPower(params string[] parmers)
        {
            return default;
        }
        public List<Vector2Int> GetSelfBuffs(params string[] parmers)
        {
            if (PlayerStatus == null)
                return null;
            List<Vector2Int> buffs = new List<Vector2Int>();
            foreach (var it in PlayerStatus.Status)
            {
                var detailBuff = GameDocument.Instance.PatrolManager.GetPatrolBuffDetail(it);
                if (detailBuff.buffcamp == 1)
                {
                    buffs.Add(new Vector2Int() { x = it, y = 1 });
                }
            }
            return buffs;
        }
        public List<Vector2Int> GetMonsterBuffs(params string[] parmers)
        {
            return null;
        }
        #endregion

        #region 最新优化，重置处理
        public Action action_ResetPatrol;
        public bool IsReset { get; private set; }
        public void RestToNewDayData()
        {
            action_ResetPatrol?.Invoke();
            IsReset = true;
        }

        public void AlreadyReset()
        {
            IsReset = false;
        }

        /// <summary>
        /// 扫荡
        /// </summary>
        public async ETTask<bool> Send_CS_PatrolSweep()
        {
            CS_PatrolSweep send = new CS_PatrolSweep();
            var request = await MessageSendHelper.CsPatrolsweep(send);
            return request.Result != null && request.Result.RetCode_ == RetCodeEnum.RceSuccess;
        }
        #endregion
    }
}