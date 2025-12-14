using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using ETHotfix.PetUtils;
using ETModel;
using Excel;

namespace ETHotfix.GameManager
{
    public class RedNoticeManager : GameDocManagerBase, IDelayInitManager, IUpdatableManager
    {
        private RedNoticeTool m_redNoticeTool;

        public bool GetNodeState(string nodeName, string instanceId = null)
        {
            return m_redNoticeTool.GetNodeState(nodeName, instanceId);
        }
        public void UpdateNodeState(string nodeName, string instanceId = null)
        {
            m_redNoticeTool.UpdateNodeState(nodeName, instanceId);
        }
        /// <summary>
        /// 将数据记录到硬盘(现在没记录到硬盘了)
        /// </summary>
        /// <param name="nodeName"></param>
        /// <param name="id"></param>
        public void SetNodeSateAndSaveDisk(string nodeName, bool state, string id)
        {
            m_redNoticeTool.SetNodeState(nodeName, state, id);
        }
        ///// <summary>
        ///// 通过硬盘初始化数据状态,(暂时不用)
        ///// </summary>
        ///// <param name="nodeName"></param>
        ///// <param name="id"></param>
        //public void InitStateByDisk(string nodeName, List<string> id)
        //{
        //    var findAll = PlayerPrefsUtils.GetStringList(nodeName).FindAll((it) => id.Contains(it));
        //    PlayerPrefsUtils.SetStringList(nodeName,findAll);//
        //    foreach (var it in id)
        //    {
        //        if (!PlayerPrefsUtils.HasValue(nodeName, it))
        //        {
        //            m_redNoticeTool.SetNodeState(nodeName, true, it);
        //        }
        //    }
        //}


        public void SetNodeStateFalse(string nodeName, string insObj = null)
        {
            m_redNoticeTool.SetNodeState(nodeName, false, insObj);
        }

        public void SetNodeStateFalse(string nodeName, TimeSpan resetTime)
        {
            m_redNoticeTool.SetNodeStateFalse(nodeName, resetTime);
        }

        LookRuneRedPointAgent pointAgent;
        public LookRuneRedPointAgent LookRuneRedPointAgent
        {
            get
            {
                if (pointAgent == null)
                {
                    pointAgent = new LookRuneRedPointAgent(m_redNoticeTool);
                }
                return pointAgent;
            }
        }

        protected override void OnInit()
        {
            m_redNoticeTool = new RedNoticeTool();
            m_redNoticeTool.Init(GameDoc);

            frameTaskAllAdvance = new DelayFrameTask(100, 2, 100, PrepareAdvanceData, DoRefreshPetAdvance);

            GameDoc.PlayerManager.PlayerInitAction += OnPlayerInitAction;
            GameDoc.PlayerManager.OnLevelUpdate += OnPlayerLvlUpdate;
            GameDoc.PlayerManager.FunctionOpenAction += OnFunctionOpenAction;
            GameDoc.PlayerManager.PlayerSkillLvlUpdate += PlayerManager_PlayerSkillLvlUpdate;
            GameDoc.PlayerManager.OnMoneyUpdate += UpdateCountUIGold;
            GameDoc.BagManager.OnBagUpdate += OnBagUpdate;
            GameDoc.BagManager.BagInitAction += OnBagInit;
            GameDoc.BagManager.OnBagAddUpdate += BagManager_OnBagAddUpdate1;
            GameDoc.BagManager.BagItemsUpdate += BagManager_BagItemsUpdate;
            GameDoc.MailManager.OnMailUpdate += OnMailUpdate;
            GameDoc.MailManager.MailItemUpdate += OnMailItemUpdate;
            GameDoc.ExchangeGoldManager.UpdateExchange += OnUpdateExchange;
            GameDoc.FriendManager.OnFriendUpdate += OnFriendUpdate;
            GameDoc.FriendManager.OnFriendApplyUpdate += OnFriendApplyUpdate;
            GameDoc.MissionManager.OnDailyMissionUpdate += MissionManager_OnDailyMissionUpdate;
            GameDoc.MissionManager.OnAchievementUpdate += MissionManager_OnAchievementUpdate;
            GameDoc.PetViewManager.OnPetFragmentUpdate += OnPetFragmentUpdate;
            GameDoc.PetViewManager.PetFragmentInit += OnPetFragmentInit;
            GameDoc.PetViewManager.OnNewPetAdd += PetViewManager_OnNewPetAdd;
            GameDoc.PetViewManager.PetbagInit += PetViewManager_PetbagInit;
            GameDoc.PetViewManager.RemovePetAction += OnRemovePet;
            GameDoc.PetViewManager.OnPetLvlUpdate += OnPetLvlUpdate;
            GameDoc.PetViewManager.PetUpdateAction += PetViewManager_PetUpdateAction;
            GameDoc.PetViewManager.PetAndRuneInitAction += OnPetAndRuneInit;
            GameDoc.PetViewManager.PetAwakenLogic.OnPetAwakenUpdate += PetViewManager_OnPetAwakenUpdate;
            GameDoc.PetViewManager.TeamChangeAction += PetViewManager_TeamChangeAction;
            GameDoc.PetViewManager.PetTeamUpdate += PetViewManager_PetTeamUpdate;
            GameDoc.PetMapManager.UpdatePetCollectAction += OnGetPetCollectAward;
            GameDoc.RuneManager.AddPetRune += OnAddPetRune;
            GameDoc.RuneManager.RemovePetRune += OnRemovePetRune;
            GameDoc.RuneManager.OnPetRuneEquip += OnPetRuneEquip;
            GameDoc.RuneManager.PetChangeEquipType += OnPetChangeEuipType;
            GameDoc.RuneManager.PetRuneUnEuipAction += OnPetRuneUnEuip;
            GameDoc.RuneManager.NewBestRuneAction += PetViewManager_NewBestRuneAction;
            //GameDoc.PetViewManager.StoneUnLockAction += PetViewManager_StoneUnLockAction;
            GameDoc.BagManager.OnBagAddUpdate += BagManager_OnBagAddUpdate;
            GameDoc.PlayerManager.OnAddAvatar += PlayerManager_OnAvatarUpdate;
            GameDoc.PlayerManager.OnAddAvatarBorder += PlayerManager_OnAvatarBorderUpdate;
            GameDoc.PetDelegateManager.petMissionCompleteHandle += PetDelegateManager_petMissionCompleteHandle;
            GameDoc.PetDelegateManager.QuickComplteAction += PetDelegateManager_QuickComplteAction;
            GameDoc.PetDelegateManager.petMissionInit += PetDelegateManager_petMissionInit;
            GameDoc.NoviceCreditManager.HasCanGet += OnNoviceCreditCanGet;
            GameDoc.ActivityManager.ActivityInit += ActivityManager_ActivityInit;
            //GameDoc.ActivityManager.GeneralActivityUpdate += ActivityManager_GeneralActivityUpdate;
            GameDoc.ActivityManager.NormalActivityUpdate += ActivityManager_NormalActivityUpdate;
            GameDoc.ActivityManager.LookActivityAction += ActivityManager_LookActivity;
            GameDoc.ActivityManager.LookActivityOneItemAction += ActivityManager_LookActivityOneItemAction;
            GameDoc.ActivityManager.InitRequestActivityAction += ActivityManager_InitRequestActivityAction;
            GameDoc.ChatManager.OnFriendMessageUpdate += ChatManager_OnFriendMessageUpdate;
            GameDoc.ChatManager.OnWorldMessageUpdate += ChatManager_OnWorldMessageUpdate;
            GameDoc.ChatManager.OnSystemMessageUpdate += ChatManager_OnSystemMessageUpdate;
            GameDoc.PrepareWarManager.OnPrepareWarTeamInfoUpdate += PrepareWarManager_OnPrepareWarTeamInfoUpdate;
            GameDoc.BagManager.OnBagUpdate += PointInstanceStageUpdate;
            GameDoc.PoinInstanceManager.OnStageUnlocked += (unlockedId) => PointInstanceStageUpdate();
            GameDoc.PlayerManager.OnLevelUpdate += UpdateEnemyIntrusionActivity;
            GameDoc.EnemyIntrusionManager.OnForInvStatus += (state) => UpdateEnemyIntrusionActivity();
            GameDoc.ShopManager.OnshopBuyUpdate += ShopManager_OnshopBuyUpdate;
            GameDoc.ShopManager.ShopInitAction += ShopManager_InitShopAction;
            GameDoc.PatrolManager.NewForeignAidAction += PatrolManager_NewForeignAidAction;
            GameDoc.MainLineManager.NewDescRewardAction += MainlineManager_DescRewardRed;
            GameDoc.MainLineManager.OnMainlineQuickHookTimesUpdateHandleUpdate += MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate;
            GameDoc.PlayerManager.FunctionOpenAction += FunctionOpenAction;
            GameDoc.PoinInstanceManager.OnPointRewardStateChanged += PoinInstanceManager_OnPointRewardStateChanged;
            GameDoc.ArenaManager.NewRecordAction += ArenaManager_OnNewRecord;
            GameDoc.ArenaManager.MissionUpdate += ArenaManager_MissionUpdate;
            GameDoc.BossBattleManager.TimesAction += BossBattleManager_OnTimes;
            GameDoc.ThatCardManager.ExpChange += ThatCardManager_ExpChange;
            GameDoc.MainLineManager.QuickHookTimeEnd += OnQuickHookTimeEnd;
            GameDoc.FeedbackManager.TimesAction += onFeedbackManagerRedFlag;
            GameDoc.FeatManager.OnFeatBonusDataChanged += FeatManager_OnBonusStateChanged;
            GameDoc.MissionManager.OnMistSeasonMissionUpdate += MissionManager_OnMistSeasonMissionUpdate;
            GameDoc.MissionManager.OnGrowthMissionUpdate += MissionManager_OnGrowthTrackDataUpdate;
            GameDoc.PetGemManager.OnPetGemPackageInit += PetGemManager_OnPetGemPackageInit;
            GameDoc.PetGemManager.OnPetGemAdd += PetGemManager_OnPetGemAdd;
            GameDoc.PetGemManager.OnPetGemRemove += PetGemManager_OnPetGemRemove;
            GameDoc.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            GameDoc.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
            GameDoc.PetGemManager.OnPetGemEquip += PetGemManager_OnPetGemEquip;
            GameDoc.PetGemManager.OnPetGemNewStatusUpDate += PetGemManager_OnPetGemNewStatusUpDate;
            //GameDoc.GrowthFundManager.InitAction += GrowthFundManager_Update;
            GameDoc.GrowthFundManager.UpdateAction += GrowthFundManager_Update;
            GameDoc.BagManager.BagItemsUpdate += UpdateArtifactRed;
            GameDoc.ArtifactManager.OnArtifactDataInited += ArtifactManager_OnArtifactDataInited;
            GameDoc.PetTurntableManager.MissionUpdate += PetTurntableMissionUpdate;
            GameDoc.PetTurntableManager.PetTurntableInit += PetTurntableInit;
            GameDoc.DailyRechargeManager.RewardStateUpdate += DailyRechargeManager_RewardStateUpdate;
            GameDoc.ZeroBuyManager.OnZeroBuyInfoUpdata += ZeroBuyManager_OnZeroBuyInfoUpdata;
            GameDoc.DirectPurchaseGiftManager.OnDirectPurchaseGiftInited += DirectPurchaseGiftManager_OnDirectPurchaseGiftInited;
            GameDoc.ApocalypseBlessingManager.OnMissionDataInited += ApocalypseBlessingManager_OnMissionDataInited;
            GameDoc.DailyFirstRechargeManager.UpdateAction += DailyFirstRechargeManager_UpdateAction;
            GameDoc.MainLineManager.KeyNodeMissonUpdate += MainLineKeyNodeMisson_UpdateAction;
            GameDoc.CrossArenaHonorManager.CanGetAwardUpdate += CrossArenaHonorManager_CanGetAwardUpdate;
            GameDoc.CrossArenaCPManager.RedPoint_CapterAgreeJoinTeamAction += CrossArenaCPManager_RedPoint_CapterAgreeJoinTeamAction;
            GameDoc.CrossArenaCPManager.RedPoint_CopyActiveAction += CrossArenaCPManager_RedPoint_CopyActiveAction;
            GameDoc.CrossArenaCPManager.RedPoint_NewReciveInviteAction += CrossArenaCPManager_RedPoint_NewReciveInviteAction;
            GameDoc.CrossArenaCPManager.RedPoint_NewReciveJoinAction += CrossArenaCPManager_RedPoint_NewReciveJoinAction;
            GameDoc.CrossArenaCPManager.RedPoint_TeamPlayerFullAction += CrossArenaCPManager_RedPoint_TeamPlayerFullAction;
            GameDoc.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
            GameDoc.MainLineEpisodeManager.EpisodeInfoChanged += MainLineEpisode_Change;
            GameDoc.MainLineEpisodeManager.NewStatusChanged += MainLineEpisode_Change;
            EventManager.Regist(HotfixEventId.OnlineActivityFinshAward, OnOnlineActivityFinshAward);
            EventManager.Regist(HotfixEventId.RuneTreasureInitRedPoint, OnRuneTreasureRedPointInit);
            EventManager.Regist(HotfixEventId.RuneTreasureLookRedPoint, OnLookRuneTreasurePoint);
            EventManager.Regist(HotfixEventId.RuneTreasureMissionRedPoint, OnRuneTreasureMissionRedPoint);
            EventManager.Regist(HotfixEventId.RuneTreasureStateRewardRedPoint, OnRuneTreasureStateRewardRedPoint);
            EventManager.Regist(HotfixEventId.OnGloryRoadBettingEnaleChange, OnGloryRoadBettingEnaleChange);
            EventManager.Regist(HotfixEventId.OnGloryRoadBettingRecordReceived, OnGloryRoadBettingRecordReceived);
            EventManager.Regist(HotfixEventId.OnInitGloryRoadBettingRecord, OnInitGloryRoadBettingRecord);
            EventManager.Regist(HotfixEventId.OnLookGloryRoadRecord, OnLookGloryRoadRecord);
            EventManager.Regist(HotfixEventId.RichManRefreshRedPoint, OnRichManRefreshRedPoint);
            EventManager.Regist(HotfixEventId.ResourceBattleRefreshRedPoint, OnResourceBattleRefreshRedPoint);
            EventManager.Regist(HotfixEventId.ActivityExchangeUpdate, OnActivityExchangeUpdateRefreshRedPoint);
            EventManager.Regist(HotfixEventId.MistMazeMissStateChanged, OnMazeMissStateChange);
            EventManager.Regist(HotfixEventId.MistDailyFreeEntryCountChanged, MistDailyFreeEntryCountChanged);
            UpdateRedState();
        }

        private void MainLineEpisode_Change()
        {
            for (int i = 0; i < GameDoc.MainLineEpisodeManager.EpisodeInfos.Count; i++)
            {
                if (GameDoc.MainLineEpisodeManager.EpisodeInfos[i].isNew)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEEPISODE_LEAF, true);
                    return;
                }
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEEPISODE_LEAF, false);
        }
        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            if (typeEnum == TeamTypeEnum.TteCoup)
            {
                UpdateAllPetLvlUp();
            }
        }

        private void CrossArenaCPManager_RedPoint_TeamPlayerFullAction(bool obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.CACPTEAMFULL_LEAF, obj);
        }
        /// <summary>
        /// 申请，收到加入请求
        /// </summary>
        /// <param name="obj"></param>
        private void CrossArenaCPManager_RedPoint_NewReciveJoinAction(bool obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.CACPRECVENEWJOIN_LEAF, obj);
        }
        /// <summary>
        ///  邀请，收到邀请
        /// </summary>
        /// <param name="obj"></param>
        private void CrossArenaCPManager_RedPoint_NewReciveInviteAction(bool obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.CACPRECVENEWINVITE_LEAF, obj);
        }

        private void CrossArenaCPManager_RedPoint_CopyActiveAction(bool obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.CACPCOPYACTIVE_LEAF, obj);
        }

        private void CrossArenaCPManager_RedPoint_CapterAgreeJoinTeamAction(bool obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.CACPRECVEAGREEJOIN_LEAF, obj);
        }

        private void CrossArenaHonorManager_CanGetAwardUpdate()
        {
            UpdateNodeState(RedTreeNodeName.CROSSARENAHONOR_LEAF);
        }

        private void MainLineKeyNodeMisson_UpdateAction()
        {
            Dictionary<int, List<PlotInfoMssion>> valuePairs;
            bool flag = false;
            if (GameDoc.MainLineManager.MainLineMissionDic.TryGetValue(GameDoc.MainLineManager.CurChapterId, out valuePairs))
            {
                if (valuePairs.ContainsKey(GameDoc.MainLineManager.CurKeyNodeId))
                {
                    flag = valuePairs[GameDoc.MainLineManager.CurKeyNodeId].Where(s => s.MissionStatus == MissionStatusEnum.MseUnFinished).Count() == 0;
                }
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEPLOTTASK_LEAF, flag);
        }
        private void PetGemManager_OnPetGemEquip(string arg1, string arg2)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            updataAllPetgem();
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            updataAllPetgem();
        }

        private void ApocalypseBlessingManager_OnMissionDataInited()
        {
            ////天启赐福活动的任务是初始化跟更新走的通用任务但是并没有保存任务状态走的单独的消息
            if (GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity != null)
            {
                SetLookActivity(GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity);
                SetActivityRedState(GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity);
            }
        }

        private void DirectPurchaseGiftManager_OnDirectPurchaseGiftInited()
        {
            if (GameDoc.ActivityManager.DirectPurchaseGiftActivity != null)
            {
                foreach (var item in GameDoc.DirectPurchaseGiftManager.PurchaseGiftInfos)
                {
                    SetLookActivityOneItem(GameDoc.ActivityManager.DirectPurchaseGiftActivity, item.Idx, item.LimitBuy);
                }
            }

        }
        private void SetLookActivityOneItem(Activity activity, long insId, int count)
        {
            bool isNeedShowRedPoint = false;
            if (activity.RedDotType == EnumRedDotType.ErdtFirstLoginInDay)
            {
                var newId = activity.ID + insId;
                isNeedShowRedPoint = IsTodayShowActivity(newId);
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.DIRECTPURCHASEGIFTITEM_LEAF, isNeedShowRedPoint && count > 0, insId.ToString());
        }

        private void ActivityManager_LookActivityOneItemAction(Activity activity, long arg2)
        {
            if (activity.RedDotType == EnumRedDotType.ErdtFirstLoginInDay)
            {
                long newId = activity.ID + arg2;
                string str = GetActivityRedInfoByLocal(newId);
                string allActivityStr = PlayerPrefsUtils.GetString(PlayerPrefsUtils.Activity);
                string acitivityStr = newId + "^" + GetTodayString();
                if (allActivityStr == null || str == null)
                {
                    PlayerPrefsUtils.AddVale(PlayerPrefsUtils.Activity, acitivityStr);
                }
                else
                {
                    string newStr = allActivityStr.Replace(str, acitivityStr);
                    PlayerPrefsUtils.SetString(PlayerPrefsUtils.Activity, newStr);
                }
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.DIRECTPURCHASEGIFTITEM_LEAF, false, arg2.ToString());
        }

        private void ZeroBuyManager_OnZeroBuyInfoUpdata()
        {
            if (GameDoc.ActivityManager.ZeroBuyActivity != null)
            {
                SetActivityRedState(GameDoc.ActivityManager.ZeroBuyActivity);
            }
        }

        private void PetTurntableInit()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLENEW_LEAF, true);
            long count = GameDoc.BagManager.GetItemNumber(GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[1]);
            if (GameDoc.ActivityManager.PetTurntableActivity != null && GameDoc.ActivityManager.PetTurntableActivity.State == Activity.EnumActivityState.Activiting)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLEONE_LEAF, count >= 1);

                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLETEN_LEAF, count >= 10);
            }
            else
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLEONE_LEAF, false);

                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLETEN_LEAF, false);
            }

        }

        private void MistDailyFreeEntryCountChanged()
        {
            GhostBusterEnterRedPoint();
        }

        private void GhostBusterEnterRedPoint()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.GHOSTENTER_LEAF, false);
            if (GameDoc.ActivityManager.MistGhostBusterActivity != null)
            {
                var timeRange = GameDoc.ActivityManager.MistGhostBusterActivity.ActivityTime;   //限时活动
                if (CommonTools.ServerTimeByTimeZone > timeRange.start && CommonTools.ServerTimeByTimeZone <= timeRange.end)
                {
                    var num = GameDocument.Instance.BagManager.GetItemNumber((int)ItemIDEnum.MistGhostBusterticket);
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.GHOSTENTER_LEAF, GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.DailyFreeEntryCount > 0 || num > 0);
                }
            }
        }

        private void PetTurntableMissionUpdate()
        {
            var findishCount = GameDoc.PetTurntableManager.DailyMissionInfos.Where(s => s != null && s.missionSt != null && s.missionSt.Status == MissionStatusEnum.MseFinished).Count();
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLEGET_LEAF, findishCount > 0 || GameDoc.PetTurntableManager.RechargeInfo != null && GameDoc.PetTurntableManager.RechargeInfo.CanClaimItemCount > 0);
        }

        private void PetGemManager_OnPetGemNewStatusUpDate()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            GameDoc.PetGemManager.UpStarRed.Clear();
            foreach (var item in GameDoc.PetGemManager.PetGemInfoDic.Values)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, item.isNewGet, item.Id);
                // m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, GameDoc.PetGemManager.JudgmentUpStar(item), item.Id);
                GameDoc.PetGemManager.JudgmentUpStar(item);
            }
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            GameDoc.PetGemManager.UpStarRed.Clear();
            foreach (var item in GameDoc.PetGemManager.PetGemInfoDic.Values)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, item.isNewGet, item.Id);
                //m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, GameDoc.PetGemManager.JudgmentUpStar(item), item.Id);
                var flag = GameDoc.PetGemManager.JudgmentUpStar(item);

                if (flag && !GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id))
                {
                    GameDoc.PetGemManager.RedStatusDis.Add(item.Id, true);
                }
                if (flag == false && GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id))
                {
                    GameDoc.PetGemManager.RedStatusDis.Remove(item.Id);
                }
            }
        }

        private void PetGemManager_OnPetGemRemove(List<PetGemInfo> obj)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            foreach (var item in obj)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, false, item.Id);
                //m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, false, item.Id);
                if (GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id))
                {
                    GameDoc.PetGemManager.RedStatusDis.Remove(item.Id);
                }
            }
            GameDoc.PetGemManager.UpStarRed.Clear();
            foreach (var item in GameDoc.PetGemManager.PetGemInfoDic.Values)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, item.isNewGet, item.Id);
                if (GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id))
                {
                    var flag = GameDoc.PetGemManager.JudgmentUpStar(item);
                    if (flag == false)
                    {
                        GameDoc.PetGemManager.RedStatusDis.Remove(item.Id);
                    }
                    // m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, flag, item.Id);
                }
            }
            updataAllPetgem();
        }

        private void PetGemManager_OnPetGemAdd(List<PetGemInfo> obj)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            GameDoc.PetGemManager.UpStarRed.Clear();
            foreach (var item in obj)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, item.isNewGet, item.Id);

                if (!GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id))
                {
                    var flag = GameDoc.PetGemManager.JudgmentUpStar(item);
                    if (flag)
                    {
                        GameDoc.PetGemManager.RedStatusDis.Add(item.Id, true);
                    }

                    // m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, flag, item.Id);
                }
            }
            updataAllPetgem();
        }

        private void PetGemManager_OnPetGemPackageInit()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem))
            {
                return;
            }
            GameDoc.PetGemManager.UpStarRed.Clear();
            foreach (var item in GameDoc.PetGemManager.PetGemInfoDic.Values)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMLISTITEM_LEAF, item.isNewGet, item.Id);

                var flag = GameDoc.PetGemManager.JudgmentUpStar(item);
                if (!GameDoc.PetGemManager.RedStatusDis.ContainsKey(item.Id) && flag == true)
                {
                    GameDoc.PetGemManager.RedStatusDis.Add(item.Id, true);
                }
                // m_redNoticeTool.SetNodeState(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, flag, item.Id);
            }
            updataAllPetgem();
        }

        private void MissionManager_OnMistSeasonMissionUpdate()
        {
            bool hasClaimableMission = false;
            foreach (var item in GameDoc.MistBattleManager.RuleLoader.CommonRule.GetMilestoneScroeReward())
            {
                if (item.Status == MissionStatusEnum.MseFinished)
                {
                    hasClaimableMission = true; break;
                }
            }

            m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTFIRSTREWARDCANCLAIM_LEAF, hasClaimableMission);
        }

        private void FeatManager_OnBonusStateChanged()
        {
            //m_redNoticeTool.SetNodeState(RedTreeNodeName.FEATMISSIONCANCLAIMREWARD_LEAF, false);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.FEATCANCLAIM_LEAF, false);
            var allFeat = GameDoc.FeatManager.FeatInfoDic.Values.ToList();
            foreach (var featInfo in allFeat)
            {
                for (int i = 0; i < featInfo.FeatBonusList.Count; i++)
                {
                    if (featInfo.ResetTime.TotalSeconds > 0 && featInfo.FeatBonusList[i].State == FeatBonus.EnumState.CanClaim || featInfo.FeatBonusList[i].State == FeatBonus.EnumState.ClaimedBasicButExtraBonusUnClaimed)
                    {
                        //m_redNoticeTool.SetNodeState(RedTreeNodeName.FEATMISSIONCANCLAIMREWARD_LEAF, true);
                        m_redNoticeTool.SetNodeState(RedTreeNodeName.FEATCANCLAIM_LEAF, true);
                        break;
                    }
                }
            }
            foreach (var item in GameDoc.FeatManager.FeatInfoDic.Keys)
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FEATMISSIONCANCLAIMREWARD_LEAF, item.ToString());
            }

        }
        private void onFeedbackManagerRedFlag()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.FEEDBACKRED_LEAF, GameDoc.FeedbackManager.count > 0);
        }

        private void FunctionOpenAction(EnumFunction function)
        {
            if (function == EnumFunction.AutoOnHook)
            {
                MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate(0);
            }
            if (function == EnumFunction.ResCopy)
            {
                OnResourceBattleRefreshRedPoint();
            }
        }
        private void MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate(int times)
        {
            var config = GameDocument.Instance.MainLineManager.GetConfigMainLineQuickHookByCount(GameDocument.Instance.MainLineManager.TodayOnHookTimeQuick + 1);
            if (config != null)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEFREEQUICKHOOK_LEAF, !GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.AutoOnHook) && config.consumes.Count == 0);
            }
        }

        private void BossBattleManager_OnTimes()
        {
            if (GameDoc.ActivityManager.BossBattleActivity != null)
            {
                string nodeName = GameDoc.ActivityManager.BossBattleActivity.IsLoopActivity ? RedTreeNodeName.ACTIVITYPOLLINS_LEAF : RedTreeNodeName.ACTIVITYWONDERFULINS_LEAF;
                m_redNoticeTool.SetNodeState(nodeName, GameDoc.BossBattleManager.Times > 0, GameDoc.ActivityManager.BossBattleActivity.ID.ToString());
            }
        }

        private void ArenaManager_OnNewRecord(ArenaRecord arenaRecord)
        {
            if (arenaRecord.BattleType == 2)
                m_redNoticeTool.SetNodeState(RedTreeNodeName.ARENARECORD_LEAF, true);
        }

        private void ArenaManager_MissionUpdate()
        {
            ArenaManager manager = GameDoc.ArenaManager;
            foreach (var it in manager.MissionDatas)
            {
                foreach (var s in it.Value)
                {
                    string nodeName = null;
                    switch (s.Type)
                    {
                        case ArenaMissionType.Challenge:
                            nodeName = RedTreeNodeName.ARENARANKMISSIONINS_LEAF;
                            break;
                        case ArenaMissionType.Daily:
                            nodeName = RedTreeNodeName.ARENADAYMISSIONINS_LEAF;
                            break;
                    }
                    //if (s.Statue == MissionStatusEnum.MseFinished)
                    //{
                    //    Debug.Log(nodeName + "  ::" + s.Mission.id);
                    //}
                    m_redNoticeTool.SetNodeState(nodeName, s.Statue == MissionStatusEnum.MseFinished, s.Mission.id.ToString());
                }
            }
        }
        private void PoinInstanceManager_OnPointRewardStateChanged()
        {
            var plan = GameDoc.PoinInstanceManager.GetCurrentPlan();
            if (plan != null && plan.PlanState == Activity.EnumActivityState.Activiting)
            {
                foreach (var rewardOption in plan.RewardList)
                {
                    if (!rewardOption.IsClaimed && rewardOption.PointCondition <= GameDoc.PoinInstanceManager.PointValue)
                    {
                        m_redNoticeTool.SetNodeState(RedTreeNodeName.POINTREWARD_LEAF, true);
                        return;
                    }
                }
            }

            m_redNoticeTool.SetNodeState(RedTreeNodeName.POINTREWARD_LEAF, false);
        }

        private void PatrolManager_NewForeignAidAction()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FOREIGNAID_LEAF);
        }

        private void MainlineManager_DescRewardRed(bool arg)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEDESC_LEAF, arg);
        }

        private void ShopManager_InitShopAction(int obj)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.SHOP_LEAF, (obj).ToString());
            foreach (var it in GameDoc.ShopManager.GetShopConfig(obj).freegetids)
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.SHOP_LEAF, obj + "-" + it);
            }
        }

        private void ShopManager_OnshopBuyUpdate(Proto.ShopTypeEnum arg1, ShopigInfo arg2)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.SHOP_LEAF, ((int)arg1).ToString());
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.SHOP_LEAF, ((int)arg1 + "-" + arg2.Id).ToString());
        }

        private void UpdateEnemyIntrusionActivity()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ENEMYINTRUSION_LEAF);
        }

        private void PointInstanceStageUpdate()
        {
            var plan = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
            if (plan.PlanState == Activity.EnumActivityState.Activiting) 
            {
                bool red = false;
                foreach (var stage in GameDoc.PoinInstanceManager.GetCurrentPlan().StageList)
                {
                    m_redNoticeTool.UpdateNodeState(RedTreeNodeName.POINTINSTANCESTAGE_LEAF, stage.CfgId.ToString());
                    if (red==false)
                    {
                        red = !stage.IsLocked && stage.TicketCost.IsCostEnough();
                    }
                }
                m_redNoticeTool.SetNodeState(RedTreeNodeName.FUNCTIONPOINTINSTANCEROOT_LEAF, red);
            }
               
              


    
        }

        private void PrepareWarManager_OnPrepareWarTeamInfoUpdate()
        {
            //var curTeamInfo = GameDoc.PrepareWarManager.TeamInfos[GameDoc.PrepareWarManager.Selection];
            //var count = curTeamInfo.PetMap.Where(s => s != null).Count();

            m_redNoticeTool.SetNodeState(RedTreeNodeName.PREPAREWAR_LEAF, GameDoc.PrepareWarManager.UnLockPos.Count > 0);
            //if (GameDoc.ActivityManager.BossBattleActivity.State== Activity.EnumActivityState.Activiting)
            //{
            //    m_redNoticeTool.SetNodeState(RedTreeNodeName.BOSSBATTLEPREPAREWAR_LEAF, GameDoc.PrepareWarManager.BossBattleTeamInfo.PetMap.count< GameDoc.PrepareWarManager.UnlockPosition);
            //}

        }

        private void ChatManager_OnSystemMessageUpdate()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.SYSTEMWORDMSG_LEAF, true);
        }

        private void ChatManager_OnWorldMessageUpdate(string ChannelId)
        {
            if (GameDoc.TheWarManager.Environment != null && GameDoc.TheWarManager.Environment.RoomIdx.Equals(ChannelId))
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.THEWAR_MSGBTN_LEAF, true);
            }
            else if (ChannelId.Equals(ChatManager.WordIdx))
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.WORDMSG_LEAF, true);
            }
            else
            {
                var channelInfo = GameDoc.ChatManager.ChatChannels.FirstOrDefault(s => s.ChannelId.Equals(ChannelId));
                if (channelInfo != null && channelInfo.redPoint)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.CHANNELMSG_LEAF, true);
                }
            }
        }

        private void ChatManager_OnFriendMessageUpdate(string idx)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRIENDMESSAGE_LEAF, idx);
        }


        #region 活动红点
        private List<long> notLookLoopIds = new List<long>();
        public List<long> NotLookLoopIds { get => notLookLoopIds; }
        private void SetLookActivity(Activity activity)
        {
            if (activity != null)
            {
                if (activity.IsLookDisableRedPoint)
                {
                    bool isNeedShowRedPoint = false;
                    if (activity.RedDotType == EnumRedDotType.ErdtEveryLogIn)
                    {
                        isNeedShowRedPoint = !GameDoc.ActivityManager.IsResume;
                    }
                    else
                    {
                        isNeedShowRedPoint = IsTodayShowActivity(activity.ID);
                    }
                    if (isNeedShowRedPoint)
                    {
                        if (activity is GrowthFundActivity growth)
                        {//成长基金
                            if (!growth.IsContent)
                            {
                                if (!notLookLoopIds.Contains(activity.ID))
                                    notLookLoopIds.Add(activity.ID);
                            }
                        }
                        else
                        {
                            if (!notLookLoopIds.Contains(activity.ID))
                                notLookLoopIds.Add(activity.ID);
                        }
                    }
                }
            }
        }

        private string GetTodayString()
        {
            return (CommonTools.ServerTime.Year.ToString() + CommonTools.ServerTime.DayOfYear);
        }
        public bool IsTodayShowActivity(long id)
        {
            string str = GetActivityRedInfoByLocal(id);
            bool isNeedShowRedPoint = false;
            if (str != null)
            {
                string day = str.Split('^')[1];
                if (day != GetTodayString())//不是当天则需要显示红点
                {
                    isNeedShowRedPoint = true;
                }
            }
            else
            {
                isNeedShowRedPoint = true;
            }
            return isNeedShowRedPoint;
        }
        /// <summary>
        /// 通过本地获得红点信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetActivityRedInfoByLocal(long id)
        {
            List<string> localActivitys = PlayerPrefsUtils.GetStringList(PlayerPrefsUtils.Activity);
            foreach (var it in localActivitys)
            {
                if (it.Contains(id.ToString() + "^"))
                {
                    return it;
                }
            }
            return null;
        }
        /// <summary>
        /// 活动通用红点
        /// </summary>
        /// <param name="obj"></param>
        private void ActivityManager_ActivityInit(Activity activity)
        {
            SetLookActivity(activity);
            SetActivityRedState(activity);

            if (activity is MistGhostBusterActivity)
            {
                GhostBusterEnterRedPoint();
            }
        }
        private void ActivityManager_GeneralActivityUpdate(Activity activity)
        {
            SetActivityRedState(activity);
        }

        private void ActivityManager_NormalActivityUpdate(Activity activity)
        {
            SetActivityRedState(activity);
        }

        private void ActivityManager_InitRequestActivityAction(bool isReConnect)
        {
            if (!isReConnect)
                notLookLoopIds.Clear();
        }
        private void ActivityManager_LookActivity(Activity activity)
        {
            if (activity.IsLookDisableRedPoint)
            {
                if (notLookLoopIds.Contains(activity.ID))
                {
                    notLookLoopIds.Remove(activity.ID);
                    if (activity.RedDotType == EnumRedDotType.ErdtFirstLoginInDay)
                    {
                        string str = GetActivityRedInfoByLocal(activity.ID);
                        string allActivityStr = PlayerPrefsUtils.GetString(PlayerPrefsUtils.Activity);
                        string acitivityStr = activity.ID + "^" + GetTodayString();
                        if (allActivityStr == null || str == null)
                        {
                            PlayerPrefsUtils.AddVale(PlayerPrefsUtils.Activity, acitivityStr);
                        }
                        else
                        {
                            string newStr = allActivityStr.Replace(str, acitivityStr);
                            PlayerPrefsUtils.SetString(PlayerPrefsUtils.Activity, newStr);
                        }
                    }
                }
            }
            SetActivityRedState(activity);
        }
        public void SetActivityRedState(Activity activity)
        {
            string nodeName = string.Empty;
            switch (activity.ActivityPageType)
            {
                case EnumClientActivityTabType.EcattIndependent:
                    nodeName = RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF;
                    break;
                case EnumClientActivityTabType.EcattRecharge:
                    nodeName = string.Empty;
                    break;
                case EnumClientActivityTabType.EcattExciting:
                    nodeName = RedTreeNodeName.ACTIVITYWONDERFULINS_LEAF;
                    break;
                case EnumClientActivityTabType.EcattPolling:
                    nodeName = RedTreeNodeName.ACTIVITYPOLLINS_LEAF;
                    break;
                case EnumClientActivityTabType.EcattNormal:
                    nodeName = RedTreeNodeName.ACTIVITYNORMALINS_LEAF;
                    break;
                case EnumClientActivityTabType.EcattWelfare:
                    nodeName = RedTreeNodeName.ACTIVITYWELFAREINS_LEAF;
                    break;
            }
            int count = 0;

            if (activity.IsLookDisableRedPoint)
            {
                if (notLookLoopIds.Contains(activity.ID))
                {
                    if (activity is GrowthFundActivity growth)
                    {//成长基金
                        if (!growth.IsContent)
                        {
                            m_redNoticeTool.SetNodeState(nodeName, true, activity.ID.ToString());
                        }
                    }
                    else
                    {
                        m_redNoticeTool.SetNodeState(nodeName, true, activity.ID.ToString());
                    }
                    if (activity.Tag == ActivityTagEnum.TagMazeShop)
                    {
                        m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTMAZENEW_LEAF, true);
                    }
                    return;
                }
            }

            if (activity is IActivityRedGetAward IgetAward)
            {
                count = IgetAward.HasGetAwardCount;
            }
            if (activity.Tag == ActivityTagEnum.TagMazeExchange)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTMAZECOLLECT_LEAF, count > 0);
            }
            else if (activity.Tag == ActivityTagEnum.TagMazeShop)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTMAZENEW_LEAF, count > 0);
            }

            if (activity is MistGhostBusterActivity)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.GHOSTMISSION_LEAF, count > 0);
            }

            m_redNoticeTool.SetNodeState(nodeName, count > 0, activity.ID.ToString());
        }
        /// <summary>
        /// 每日充值红点更新
        /// </summary>
        private void DailyRechargeManager_RewardStateUpdate()
        {
            SetActivityRedState(GameDoc.ActivityManager.DailyRechargeActivity);
        }
        private void GrowthFundManager_Update()
        {
            SetActivityRedState(GameDoc.ActivityManager.GrowthFundActivity);
        }
        /// <summary>
        /// 新手积分可以领取奖励数量变化
        /// </summary>
        /// <param name="count"></param>
        private void OnNoviceCreditCanGet(int count)
        {
            SetActivityRedState(GameDoc.ActivityManager.NoviceCreditDataActivity);
        }

        private void OnOnlineActivityFinshAward(object obj)
        {
            if (obj is Activity activity)
            {
                SetActivityRedState(activity);
            }
        }

        private void OnActivityExchangeUpdateRefreshRedPoint(object obj)
        {
            if (obj is Activity activity)
            {
                SetActivityRedState(activity);
            }
        }
        #region  符文密藏

        private void OnRuneTreasureRedPointInit()
        {
            string day = PlayerPrefsUtils.GetString(PlayerPrefsUtils.RuneTreasure);
            string today = GetTodayString();
            bool isNeedShowPoint = day != today;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASURENEW_LEAF, isNeedShowPoint);
            OnRuneTreasureStateRewardRedPoint();

        }

        public void OnLookRuneTreasurePoint()
        {
            PlayerPrefsUtils.SetString(PlayerPrefsUtils.RuneTreasure, GetTodayString());
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASURENEW_LEAF, false);
        }

        public void UpdateRuneTreasureKeyCount()
        {
            int id = GameDoc.RuneTreasureManager.RuneTreasureCfg.drawprice[1];
            long count = GameDoc.BagManager.GetItemNumber(id);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASUREHASKEY1_LEAF, count >= 1);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASUREHASKEY10_LEAF, count >= 10);
        }

        private void OnRuneTreasureMissionRedPoint()
        {
            int dailyCount = GameDoc.RuneTreasureManager.DailyCanGetAwardCount;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASUREMISSION_LEAF, dailyCount > 0);
        }

        private void OnRuneTreasureStateRewardRedPoint()
        {
            int count = GameDoc.RuneTreasureManager.StageRewardsCount;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNETREASURESTAGEAWARD_LEAF, count > 0);
        }

        #endregion



        private void DailyFirstRechargeManager_UpdateAction()
        {
            SetActivityRedState(GameDoc.ActivityManager.DailyFirstRechagrgeActivity);
        }
        #endregion
        private void PetDelegateManager_petMissionInit()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.AWARDRED_LEAF);
        }

        /// <summary>
        /// 宠物委托
        /// </summary>
        private void PetDelegateManager_petMissionCompleteHandle(string id)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.AWARDRED_LEAF);
        }
        private void PetDelegateManager_QuickComplteAction()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.AWARDRED_LEAF);
        }
        private void PlayerManager_OnAvatarUpdate()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.AVATARRED_LEAF, true);
        }

        private void PlayerManager_OnAvatarBorderUpdate()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.BORDERRED_LEAF, true);
        }

        private void BagManager_OnBagAddUpdate(BagItem item)
        {
            if (item.IsMistTreasureBox)//迷雾宝箱显示红点
            {
                bool hasKey = false;
                foreach (var needItem in item.ConfigItem.usecostitem)
                {
                    if (ResUtil.EnoughRes(needItem))
                    {
                        hasKey = true; break;
                    }
                }
                SetNodeSateAndSaveDisk(
                    RedTreeNodeName.NEWCHEST_LEAF,
                    item.Num > 0 && hasKey,
                    item.ConfigItem.id.ToString());
            }
        }

        #region 宠物相关
        #region 宠物红点

        private void DoRefreshAllRuneRedState()
        {
            foreach (var petInfo in GameDoc.PetViewManager.PetDataInfoDic)
            {
                UpdateRuneRed(petInfo.Value);
            }
        }

        /// <summary>
        /// 刷新所有宠物装备符文的红点状态
        /// </summary>
        public void RefreshAllRuneRedState()
        {
            needRuneRedState = true;
        }
        public void UpdateRuneRedByPetId(string petId)
        {
            var pet = GameDoc.PetViewManager.FindPetInfoByIdx(petId);
            if (pet != null)
            {
                UpdateRuneRed(pet);
            }
        }
        /// <summary>
        /// 在某个槽位位置是否需要一个符文
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="isFindRune1"></param>
        /// <returns></returns>
        private bool NeedTypeRune(PetInfo petInfo, int slot)
        {
            bool isNeed = false;
            bool isFindRune = false;
            if (GameDoc.RuneManager.PetRuneEquipDic.ContainsKey(petInfo.InsId))
            {
                isFindRune = GameDoc.RuneManager.PetRuneEquipDic[petInfo.InsId].ContainsKey(slot);
            }
            if (isFindRune)
            {
                isNeed = false;
            }
            else
            {
                isNeed = GameDoc.RuneManager.NotEquipDic.ContainsKey(slot) ? GameDoc.RuneManager.NotEquipDic[slot].Count > 0 : false;
            }
            return isNeed;
        }

        void UpdateRuneRed(PetInfo petInfo)
        {

            bool isNeedRune1 = false;
            bool isNeedRune2 = false;
            bool isNeedRune3 = false;
            bool isNeedRune4 = false;

            if (!GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment))
            {
                if (petInfo.petProto.IsInTeam())
                {
                    isNeedRune1 = NeedTypeRune(petInfo, 1);
                    isNeedRune2 = NeedTypeRune(petInfo, 2);
                    isNeedRune3 = NeedTypeRune(petInfo, 3);
                    isNeedRune4 = NeedTypeRune(petInfo, 4);
                }
            }
            bool isAnlyNeed = (isNeedRune1 || isNeedRune2 || isNeedRune3 || isNeedRune4);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNE_LEAF, isAnlyNeed, petInfo.petProto.Id);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNE_LEAF, isNeedRune1, petInfo.petProto.Id + RuneStr_1);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNE_LEAF, isNeedRune2, petInfo.petProto.Id + RuneStr_2);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNE_LEAF, isNeedRune3, petInfo.petProto.Id + RuneStr_3);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNE_LEAF, isNeedRune4, petInfo.petProto.Id + RuneStr_4);
        }

        public const string RuneStr_1 = "_1";
        public const string RuneStr_2 = "_2";
        public const string RuneStr_3 = "_3";
        public const string RuneStr_4 = "_4";
        public const string LookRunePetStr = "Pet_";

        private void PetViewManager_PetTeamUpdate(List<PetInfo> obj)
        {
            foreach (var it in obj)
            {
                UpdateOnePetLvlUp(it);
                UpdateRuneRed(it);
                updataPetgem(it);
                UpdatePetAwake(it);
            }
        }



        /// <summary>
        /// 更新对应宠物的符文红点状态
        /// </summary>
        /// <param name="petInfos"></param>
        private void UpdatePetsRuneRedState(List<PetInfo> petInfos)
        {
            bool findRune = GameDoc.RuneManager.PetRuneInfo.FirstOrDefault((it) => string.IsNullOrEmpty(it.rune.RunePet)) != null;
            bool isFindRune1 = false;
            bool isFindRune2 = false;
            bool isFindRune3 = false;
            bool isFindRune4 = false;
            foreach (var it in GameDoc.RuneManager.PetRuneInfo)
            {
                if ((!isFindRune1) && ((it.petRuneConfig.runetype == 1) && string.IsNullOrEmpty(it.rune.RunePet)))
                {
                    isFindRune1 = true;
                }
                if ((!isFindRune2) && ((it.petRuneConfig.runetype == 2) && string.IsNullOrEmpty(it.rune.RunePet)))
                {
                    isFindRune2 = true;
                }
                if ((!isFindRune3) && ((it.petRuneConfig.runetype == 3) && string.IsNullOrEmpty(it.rune.RunePet)))
                {
                    isFindRune3 = true;
                }
                if ((!isFindRune4) && ((it.petRuneConfig.runetype == 4) && string.IsNullOrEmpty(it.rune.RunePet)))
                {
                    isFindRune4 = true;
                }
            }
            bool isFindAnlyRune = isFindRune1 || isFindRune2 || isFindRune3 || isFindRune4;
            //foreach (var it in petInfos)
            //{
            //    if (it.petProto.IsInTeam()) {
            //        if()
            //    }
            //}
        }
        /// <summary>
        /// 更新所有编队宠物升级
        /// </summary>
        public void UpdateAllPetLvlUp()
        {
            if (GameDoc.PetViewManager.PetDataInfoDic == null)
                return;
            foreach (var it in GameDoc.PetViewManager.PetDataInfoDic)
            {
                UpdateOnePetLvlUp(it.Value);
            }
        }
        public void UpdateOnePetLvlUp(PetInfo petInfo)
        {
            bool state = false;
            if (petInfo.petProto.IsInTeam() && PetTools.CanPetLvlUp(petInfo.InsId, petInfo.Level + 1))
            {
                var upConsume = PetTools.GetPetUpConsume(PetUpType.level, petInfo);
                if (ResUtil.EnoughRes(upConsume))
                {
                    state = true;
                }
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETLVLUP_LEAF, state, petInfo.InsId);
            updataPetgem(petInfo);
        }

        public void updataPetgem(PetInfo petInfo)
        {
            var state = false;
            if (petInfo.petProto.IsInTeam() && petInfo.Level >= GameDocument.Instance.GameConfig.voidstoneunlocklvl &&
                string.IsNullOrEmpty(petInfo.GemId))
            {
                state = GameDoc.PetGemManager.NotEquippedGem();
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETVIEWPETGEM_LEAF, state, petInfo.InsId);
        }

        public void updataAllPetgem()
        {
            UpdataAllPet(updataPetgem);
        }
        public void UpdataAllPet(System.Action<PetInfo> petinfoAction)
        {
            foreach (var item in GameDoc.PetViewManager.PetDataInfoDic)
            {
                petinfoAction?.Invoke(item.Value);
            }
        }
        List<PetInfo> needUpdateAwake = new List<PetInfo>();
        /// <summary>
        /// 更新宠物的觉醒红点
        /// </summary>
        public void UpdateAwakeUpRedPoint()
        {
            int count = GameDoc.PetViewManager.PetLvlSortList.Count;
            needUpdateAwake.Clear();
            for (int i = 0; i < count; i++)
            {
                var petInfo = GameDoc.PetViewManager.PetLvlSortList[i].GetPetInfo();
                if (petInfo.petProto.IsInTeam())
                {
                    needUpdateAwake.Add(petInfo);
                }
            }
            UpdatePetAwakes(needUpdateAwake);
        }
        void UpdatePetAwakes(List<PetInfo> petInfos)
        {
            for (int i = 0; i < petInfos.Count; i++)
            {
                UpdatePetAwake(petInfos[i]);
            }
        }
        public void UpdatePetAwake(PetInfo petInfo)
        {
            if (petInfo == null)
                return;
            if (!petInfo.petProto.IsInTeam())
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETAWAKEATTACK_LEAF, false, petInfo.InsId);
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETAWAKEDEFENSE_LEAF, false, petInfo.InsId);
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETAWAKEHEALTH_LEAF, false, petInfo.InsId);
                m_redNoticeTool.SetNodeState(RedTreeNodeName.PETAWAKEBREACH_LEAF, false, petInfo.InsId);
                return;
            }
            int propertyModel = petInfo.PetConfig.propertymodel;
            PetAwake attackAwake = null;
            PetAwake defenseAwake = null;
            PetAwake healthAwake = null;
            for (int j = 0; j < petInfo.petProto.Awake.Count; j++)
            {
                var awake = petInfo.petProto.Awake[j];
                if (awake.Type == 1)
                {
                    attackAwake = awake;
                }
                else if (awake.Type == 2)
                {
                    defenseAwake = awake;
                }
                else if (awake.Type == 3)
                {
                    healthAwake = awake;
                }
            }

            for (int awakeType = 1; awakeType <= 3; awakeType++)
            {

                List<ItemPetAwakeExpConfig> configs = GameDoc.PetViewManager.PetAwakenLogic.GetItemPetAwakeExpConfigsByType(awakeType);
                PetAwake awake = null;
                string nodeName = string.Empty;
                switch ((AwakeType)awakeType)
                {
                    case AwakeType.Attack:
                        awake = attackAwake;
                        nodeName = RedTreeNodeName.PETAWAKEATTACK_LEAF;
                        break;
                    case AwakeType.Defense:
                        awake = defenseAwake;
                        nodeName = RedTreeNodeName.PETAWAKEDEFENSE_LEAF;
                        break;
                    case AwakeType.Health:
                        awake = healthAwake;
                        nodeName = RedTreeNodeName.PETAWAKEHEALTH_LEAF;
                        break;
                    default:
                        break;
                }
                int awakeLvl = 0;
                int awakeExp = 0;
                if (awake != null)
                {
                    awakeLvl = awake.Level;
                    awakeExp = awake.CurExp;
                }
                bool canAwake = PetTools.CanAwakUp(petInfo.Level, petInfo.UpLvl, awakeType, awakeLvl, awakeExp, propertyModel, configs);
                m_redNoticeTool.SetNodeState(nodeName, canAwake, petInfo.InsId);
            }

            bool canAwakeBreach = GameDoc.PetViewManager.PetAwakenLogic.CanBreach(petInfo);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETAWAKEBREACH_LEAF, canAwakeBreach, petInfo.InsId);
        }
        #endregion



        private void PetViewManager_NewBestRuneAction(Dictionary<int, Dictionary<int, PetRuneInfo>> obj)
        {
            //RefreshAllRuneRedState(obj);
        }
        /// <summary>
        /// 卸载符文
        /// </summary>
        /// <param name="obj"></param>
        private void OnPetRuneUnEuip(string petId, string runeId)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment))
            {
                return;
            }
            RefreshAllRuneRedState();
        }
        /// <summary>
        /// 装备符文
        /// </summary>
        /// <param name="runeIdList"></param>
        private void OnPetRuneEquip(string petId, List<string> runeIdList)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment))
            {
                return;
            }
            RefreshAllRuneRedState();
        }

        private void OnPetChangeEuipType(string petId, int arg2)
        {

        }

        /// <summary>
        /// 宠物升级
        /// </summary>
        /// <param name="petId"></param>
        private void OnPetLvlUpdate(string petId)
        {

        }



        private void PetViewManager_PetbagInit()
        {
            RefreshAllAdvancePet();
        }
        private void PetViewManager_PetUpdateAction(List<string> petIds)
        {
            foreach (var petId in petIds)
            {
                var pet = GameDoc.PetViewManager.FindPetInfoByIdx(petId);
                if (pet != null)
                {
                    UpdateOnePetLvlUp(pet);
                    UpdatePetAwake(pet);
                }
            }
            RefreshAllAdvancePet();
        }
        private void OnPetAndRuneInit()
        {
            LookRuneRedPointAgent.Init();
            foreach (var it in GameDoc.PetViewManager.PetDataInfoDic)
            {
                UpdateOnePetLvlUp(it.Value);
                UpdateRuneRed(it.Value);
            }
        }

        private void OnGetPetCollectAward()
        {
            //m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ILLUSTRATIONREWARD_LEAF);
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTMAP_LEAF);
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.PETMAP_LEAF);
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.LINKMAP_LEAF);
        }

        private void OnAddPetRune(List<PetRuneInfo> list)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment))
            {
                return;
            }
            RefreshAllRuneRedState();
            foreach (var obj in list)
                m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNELIST_LEAF, true, obj.rune.Id);//新符文显示红点

        }

        private void PetViewManager_OnPetAwakenUpdate(int petUpLvl, string id)
        {
            UpdatePetAwake(GameDoc.PetViewManager.FindPetInfoByIdx(id));
        }

        private void PetViewManager_TeamChangeAction(PetInfo pet, bool obj)
        {
        }
        private void OnRemovePetRune(List<PetRuneInfo> list)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment))
            {
                return;
            }
            foreach (var rune in list)
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.RUNELIST_LEAF, false, rune.rune.Id);
            }
            RefreshAllRuneRedState();
        }
        Vector2Int PrepareAdvanceData()
        {
            needRreshAdvacneList.Clear();
            CanAdvacneDic.Clear();
            PetViewManager manager = GameDoc.PetViewManager;
            foreach (var item in manager.PetLvlSortList)
            {
                var petInfo = item.GetPetInfo();
                needRreshAdvacneList.Add(petInfo);
            }
            return new Vector2Int(0, needRreshAdvacneList.Count);
        }
        private void DoRefreshPetAdvance(int index)
        {
            var petInfo = needRreshAdvacneList[index];
            bool canAdvance = PetAdvanceUtil.GetCanAdvance(petInfo, CanAdvacneDic); ;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.PETADVANCEDINS_LEAF, canAdvance, petInfo.InsId);
        }

        //Unity.Profiling.ProfilerMarker profilerMarker = new Unity.Profiling.ProfilerMarker("RefreshAllAdvancePet");
        public void RefreshAllAdvancePet()
        {
            //profilerMarker.Begin();
            frameTaskAllAdvance.StartTask(GameDoc.PetViewManager.PetLvlSortList.Count);
            // profilerMarker.End();
        }


        private void PetViewManager_StoneUnLockAction(string petId, int obj)
        {

        }
        private void PetViewManager_OnNewPetAdd(List<PetInfo> obj)
        {
            RefreshAllAdvancePet();
        }


        private void OnRemovePet(List<PetInfo> objs)
        {
            foreach (var obj in objs)
            {
                string petId = obj.petProto.Id;
                SetNodeStateFalse(RedTreeNodeName.RUNE_LEAF, petId);//宠物删除时删除符文装备红点
                SetNodeStateFalse(RedTreeNodeName.RUNE_LEAF, petId + RuneStr_1);//符文装备1号位置
                SetNodeStateFalse(RedTreeNodeName.RUNE_LEAF, petId + RuneStr_2);//符文装备2号位置
                SetNodeStateFalse(RedTreeNodeName.RUNE_LEAF, petId + RuneStr_3);//符文装备3号位置
                SetNodeStateFalse(RedTreeNodeName.RUNE_LEAF, petId + RuneStr_4);//符文装备4号位置
                SetNodeStateFalse(RedTreeNodeName.PETADVANCEDINS_LEAF, obj.InsId);//宠物进阶红点置为fasle
                SetNodeStateFalse(RedTreeNodeName.PETVIEWPETGEM_LEAF, obj.InsId);
                SetNodeStateFalse(RedTreeNodeName.PETLVLUP_LEAF, petId);//删除等级红点

            }
            RefreshAllAdvancePet();

        }
        private void OnPetFragmentInit()
        {
            foreach (var item in GameDoc.PetViewManager.PetDebrisInfoDic)
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRAGMENTLIST_LEAF, item.Value.petDebrisProto.Id);
            }
        }
        private void OnPetFragmentUpdate(List<PetDebrisInfo> ids)
        {
            foreach (var item in ids)
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRAGMENTLIST_LEAF, item.petDebrisProto.Id);
            }
        }


        #endregion
        private void MissionManager_OnAchievementUpdate()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ACHIEVEMENT_LEAF);
        }

        private void MissionManager_OnDailyMissionUpdate()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.DAILYTASK_LEAF);
        }

        private void OnFriendApplyUpdate()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRIENDAPPLICATION_LEAF);
        }
        private void OnFriendUpdate(bool delete)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRIEND_LEAF);
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.FRIENDAPPLICATION_LEAF);
        }

        private void OnUpdateExchange()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.GOLDRED_LEAF);
        }
        [Obsolete("废弃原先的技能系统")]
        private void UpdateAllPlayerSkills()
        {
            //foreach (var it in GameDoc.PlayerManager.Playerskills)
            //{
            //    if (it.SkillCfgId > 0)
            //        m_redNoticeTool.UpdateNodeState(RedTreeNodeName.PLAYERSKILLINS_LEAF, it.SkillCfgId.ToString());
            //}
        }

        /// <summary>
        /// 玩家信息初始化
        /// </summary>
        private void OnPlayerInitAction()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.GOLDRED_LEAF);
            //UpdateAllPlayerSkills();

            //m_redNoticeTool.InitDiskState();
        }

        private void PlayerManager_PlayerSkillLvlUpdate(int arg1, int arg2)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.PLAYERSKILLINS_LEAF, arg1.ToString());
        }
        private void OnMailItemUpdate(Mail mail)
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.MAILLIST_LEAF, mail.mailIdx);
        }
        private void OnMailUpdate(List<Mail> list)
        {
            foreach (var mail in list)
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.MAILLIST_LEAF, mail.mailIdx);
        }

        private void OnQuickHookTimeEnd()
        {
            var flag = !GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.QuickOnHook);
            m_redNoticeTool.SetNodeState(RedTreeNodeName.MAINLINEQUICKHOOK_LEAF, flag && true);
        }
        //public void OnUpdate()
        //{
        //    m_redNoticeTool?.Update();
        //}

        public override void Reset()
        {
            m_redNoticeTool?.Reset();
            notLookLoopIds.Clear();
            ClientRedPointComp.ClearData();
        }

        private void OnBagUpdate()
        {
            //UpdateAllPlayerSkills();
            UpdateRuneTreasureKeyCount();

            List<Activity> allExchage = GameDoc.ActivityManager.GetAllExchangeActivity();
            foreach (var item in allExchage)
            {
                SetActivityRedState(item);
            }
        }

        private void UpdateArtifactRed(List<int> itemIds)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainArtifact))
            {
                return;
            }
            foreach (var artifac in GameDoc.ArtifactManager.GetAllArtifact())
            {
                foreach (var itemId in itemIds)
                {
                    if (artifac.StarUpReward.Id == itemId)
                    {
                        m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, artifac.Id.ToString());
                    }
                    if (artifac.EnhanceReawrd.Id == itemId)
                    {
                        m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, artifac.Id.ToString());
                    }
                }
            }
        }

        private void ArtifactManager_OnArtifactDataInited()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainArtifact))
            {
                return;
            }
            foreach (var artifac in GameDoc.ArtifactManager.GetAllArtifact())
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, artifac.Id.ToString());
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, artifac.Id.ToString());
            }
        }

        private void BagManager_BagItemsUpdate(List<int> list)
        {
            bool isFindpetUpRes = false;
            bool isFindpetAwakeRes = false;
            bool isFindpetAdvanceRes = false;
            foreach (var it in list)
            {
                if (!isFindpetUpRes && GameDoc.PetViewManager.PetUpRes.Contains(new Vector2Int() { x = 3, y = it }))
                {
                    UpdateAllPetLvlUp();
                    isFindpetUpRes = true;
                }
                if (!isFindpetAwakeRes && GameDoc.PetViewManager.PetAwakenLogic.PetAwakeItemIds.Contains(it))
                {
                    UpdateAwakeUpRedPoint();
                    isFindpetAwakeRes = true;
                }
                if (!isFindpetAdvanceRes && GameDoc.PetAdvanceManager.SortAdvanceSoulIds.Contains(it))
                {
                    RefreshAllAdvancePet();
                    isFindpetAdvanceRes = true;
                }
            }
        }

        private void UpdateCountUIGold(MoneyType moneyType, long num, long oldNum)
        {
            //UpdateAllPlayerSkills();
            if (moneyType == MoneyType.Gold)
            {
                PetGemManager_OnPetGemUpDate();
            }
            if (GameDoc.PetViewManager.PetUpRes.Contains(new Vector2Int() { x = (int)moneyType, y = 0 }))
            {
                UpdateAllPetLvlUp();
            }
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.PETTREASUREDO_LEAF);

        }

        private void BagManager_OnBagAddUpdate1(BagItem bag)
        {
            var bagManager = GameDocument.Instance.BagManager;
            long count = bagManager.GetItemNumber(GameDoc.ThatCardManager.drawCardConfig.commomdrawcardconsumeitem);
            bool n = (count > 0 && (!GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard)));
            m_redNoticeTool.SetNodeState(RedTreeNodeName.DRAWNORAMLCARD_LEAF, n);

            if (bag.ConfigItem.id == (int)ItemIDEnum.OathContract) //召唤卷轴有变化的
            {
                long OathContractcount = bagManager.GetItemNumber((int)ItemIDEnum.OathContract);
                if (GameDoc.ActivityManager.PetTurntableActivity != null && GameDoc.ActivityManager.PetTurntableActivity.State == Activity.EnumActivityState.Activiting)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLEONE_LEAF, OathContractcount >= 1);

                    m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLETEN_LEAF, OathContractcount >= 10);
                }
                else
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLEONE_LEAF, false);

                    m_redNoticeTool.SetNodeState(RedTreeNodeName.PETTURNTABLETEN_LEAF, false);
                }
            }
            if (bag.ConfigItem.id == (int)ItemIDEnum.MistGhostBusterticket)
            {
                GhostBusterEnterRedPoint();
            }
            if (bag.ConfigItem.id == 1125)//精炼石有变化宝石红点更新
            {
                PetGemManager_OnPetGemUpDate();
            }
        }
        private void OnBagInit()
        {
            var bagManager = GameDocument.Instance.BagManager;
            long count = bagManager.GetItemNumber(GameDoc.ThatCardManager.drawCardConfig.commomdrawcardconsumeitem);
            bool n = (count > 0 && (!GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard)));
            m_redNoticeTool.SetNodeState(RedTreeNodeName.DRAWNORAMLCARD_LEAF, n);
            ArtifactManager_OnArtifactDataInited();
            GhostBusterEnterRedPoint();
            UpdateAwakeUpRedPoint();
            RefreshAllAdvancePet();
        }
        private void OnPlayerLvlUpdate()
        {
            //UpdateAllPlayerSkills();
            UpdateAllPetLvlUp();
            UpdateArtifactRed();
            UpdateGrowthFundActivity();
            PetGemManager_OnPetGemPackageInit();
        }
        private void UpdateGrowthFundActivity()
        {
            if (GameDoc.ActivityManager.GrowthFundActivity == null)
                return;
            SetActivityRedState(GameDoc.ActivityManager.GrowthFundActivity);
        }

        private void UpdateArtifactRed()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainArtifact))
            {
                return;
            }
            foreach (var artifact in GameDocument.Instance.ArtifactManager.GetAllArtifact())
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, artifact.Id.ToString());
            }
        }

        private void ThatCardManager_ExpChange(int obj)
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.DRAWHIGHCARD_LEAF, obj >= GameDoc.ThatCardManager.GetCurrentNeedExp());
        }
        private void OnFunctionOpenAction(EnumFunction enumFunction)
        {
            Debug.Log("newFunction==>>" + enumFunction);
            switch (enumFunction)
            {
                case EnumFunction.DrawCard:
                    var bagManager = GameDocument.Instance.BagManager;
                    long count = bagManager.GetItemNumber(GameDoc.ThatCardManager.drawCardConfig.commomdrawcardconsumeitem);
                    bool n = (count > 0);
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.DRAWNORAMLCARD_LEAF, n);
                    break;

            }
        }

        private void MissionManager_OnGrowthTrackDataUpdate()
        {
            foreach (var mission in GameDoc.MissionManager.funcMissions)
            {
                if (GameDoc.MissionManager.growthMissionInfos.ContainsKey(mission.id) &&
                    GameDoc.MissionManager.growthMissionInfos[mission.id].Status == MissionStatusEnum.MseFinished)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.FUNCUNLOCK_LEAF, true);
                    break;
                }
                m_redNoticeTool.SetNodeState(RedTreeNodeName.FUNCUNLOCK_LEAF, false);
            }
            foreach (var mission in GameDoc.MissionManager.levelMissions)
            {
                if (GameDoc.MissionManager.growthMissionInfos.ContainsKey(mission.id) &&
                    GameDoc.MissionManager.growthMissionInfos[mission.id].Status == MissionStatusEnum.MseFinished)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.GROWROAD_LEAF, true);
                    break;
                }
                m_redNoticeTool.SetNodeState(RedTreeNodeName.GROWROAD_LEAF, false);
            }
        }

        #region 荣耀之路


        private void OnLookGloryRoadRecord()
        {
            m_redNoticeTool.SetNodeState(RedTreeNodeName.GLORYROADBETTINGRECORD_LEAF, false);
            //查看红点后，才能修改本地记录数量
            PlayerPrefsUtils.SetInt(PlayerPrefsUtils.GloryRoadBetingRecord, GameDocument.Instance.GloryRoadManager.BettingManul.BettingRecordList.Count);
        }
        private void OnGloryRoadBettingRecordReceived()
        {
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<GloryRoadQuizRecordView>())//在没查看竞猜记录的时候，需要显示红点
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.GLORYROADBETTINGRECORD_LEAF, true);
            }
        }

        private void OnInitGloryRoadBettingRecord()
        {
            int recordNumber = GameDocument.Instance.GloryRoadManager.BettingManul.BettingRecordList.Count;
            if (recordNumber > 0)
            {
                int localRecordNumber = PlayerPrefsUtils.GetInt(PlayerPrefsUtils.GloryRoadBetingRecord);
                if (localRecordNumber != recordNumber)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.GLORYROADBETTINGRECORD_LEAF, true);
                    return;
                }
            }
            m_redNoticeTool.SetNodeState(RedTreeNodeName.GLORYROADBETTINGRECORD_LEAF, false);
        }

        private void OnGloryRoadBettingEnaleChange()
        {
            if (GameDocument.Instance.GloryRoadManager.BettingManul.CurrentBetting == null)
                return;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.GLORYROADBETTING_LEAF, GameDocument.Instance.GloryRoadManager.BettingManul.CurrentBetting.EnableBet);
        }
        #endregion

        #region 大富翁

        private void OnRichManRefreshRedPoint()
        {
            m_redNoticeTool.UpdateNodeState(RedTreeNodeName.LUCKRICHMANROOT_LEAF);
        }

        #endregion

        #region 资源副本

        private void OnResourceBattleRefreshRedPoint()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy))
            {
                return;
            }
            GameDocument.Instance.ResourceBattleManager.SetAllRedPoint((isRedPoint, instId) =>
            {
                m_redNoticeTool.SetNodeState(RedTreeNodeName.RESOURCEBATTLE_RESTYPE1_LEAF, isRedPoint, instId);
            });
        }

        #endregion


        #region 迷宫任务
        private void OnMazeMissStateChange()
        {
            var misslist = GameDoc.MistBattleManager.RuleLoader.MazeRule.mazeMissionListLoader.dailyMissionInfos;
            foreach (var item in misslist)
            {
                if (item.Status == MissionStatusEnum.MseFinished)
                {
                    m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTMAZEMISSION_LEAF, true);
                    break;
                }
                m_redNoticeTool.SetNodeState(RedTreeNodeName.MISTMAZEMISSION_LEAF, false);
            }
        }
        #endregion
        #region 固定时间刷新红点
        async void UpdateRedState()
        {
            while (true)
            {
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.AWARDRED_LEAF);
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.THEWAR_HASCOLLECTION_LEAF);
                m_redNoticeTool.UpdateNodeState(RedTreeNodeName.GHOSTENTER_LEAF);
                await 10f;
            }
            ////不需要延迟放在这里
            //ChatRed.gameObject.SetActive(GameDocument.Instance.ChatManager.NewSystemMessage ||
            //    GameDocument.Instance.ChatManager.NewWordMessage);
        }
        #endregion
        #region 帧更新
        bool needRuneRedState = false;
        DelayFrameTask frameTaskAllAdvance;
        List<PetInfo> needRreshAdvacneList = new List<PetInfo>();
        Dictionary<Vector2Int, bool> CanAdvacneDic = new Dictionary<Vector2Int, bool>();

        public void OnUpdate()
        {
            if (needRuneRedState)
            {
                DoRefreshAllRuneRedState();
                needRuneRedState = false;
            }
            frameTaskAllAdvance?.UpdateTask();
        }
        #endregion
    }
}
