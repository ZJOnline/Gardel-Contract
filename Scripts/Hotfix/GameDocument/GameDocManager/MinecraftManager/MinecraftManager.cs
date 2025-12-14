using ETHotfix.Proto;
using ETModel;
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// "矿区争夺"管理类
    /// </summary>
    public sealed class MinecraftManager : GameDocManagerBase
    {
        private List<MineTeam> MinerTeams = new List<MineTeam>();
        Dictionary<int, Mine> m_mineDict = new Dictionary<int, Mine>();
        Dictionary<long, MineSurprise> m_mineSurpriseDict = new Dictionary<long, MineSurprise>();
        private List<MineAttackTip> m_receivedMineAttackTip = new List<MineAttackTip>();
        private Queue<MineFightRecordData> m_unreadNotifys = new Queue<MineFightRecordData>();

        /// <summary> 每日产出上限（ </summary>
        public Dictionary<int, DailyProducLimit> ProducLimit { get; private set; } = new Dictionary<int, DailyProducLimit>();
        /// <summary> 双倍奖励时间状态（ </summary>
        public EnumMineRewardState DoubleRewardState { get; private set; }
        /// <summary> 双倍奖励时间 *服务器时间（根据状态，代表结束时间和开始时间） </summary>
        public DateTime DoubleRewardRelativeTime { get; private set; }

        public List<MineBuff> MineBuffList = new List<MineBuff>();
        /// <summary> 指示是否还存在可用占领矿脉的队伍 </summary>
        public bool HasIdleTeams => GetIdleTeams().Count > 0;
        /// <summary> 指示是否还存在未配置的矿脉小队 </summary>
        public bool HasNoneConfigTeam => GetNoneConfigTeam() > 0;
        /// <summary> 援助券数量 </summary>
        public long FriendTicketCount => GameDoc.BagManager.GetItemNumber(1033);
        /// <summary> 好友助阵帮助类 </summary>
        public MineFriendHelper FriendHelper { get; private set; }
        /// <summary> 矿区等级类 </summary>
        public MineGrade MineGrade { get; private set; } = new MineGrade();
        /// <summary> 最近一次掠夺的矿脉 </summary>
        public Mine LastOccupyMine { get; private set; }

        /// <summary> 掠夺记录列表 </summary>
        public List<MineFightRecordData> FightRecordList { get; private set; }
        /// <summary> 掠夺记录列表更新时触发 </summary>
        public event Action OnFightRecordUpdated;
        /// <summary> 掠夺记录列表新增时触发 </summary>
        public event Action OnFightRecordAddNew;
        /// <summary> 当矿区奖励可领取状态变化时触发 </summary>
        public event Action<int, bool> OnMineRewardUpdate;
        /// <summary> 当新的惊喜出现时触发 </summary>
        public event Action<MineSurprise> OnNewSurpriseArrived;
        /// <summary> 当惊喜消失时触发 </summary>
        public event Action<MineSurprise> OnSurpriseRemoved;
        /// <summary> 当Buff列表发生变化时触发 </summary>
        public event Action OnMineBuffUpdated;

        protected override void OnInit()
        {
            //foreach (Excel.MineRewardConfig conf in GameDoc.ExcelLoader.GetExcelData<Excel.MineRewardConfig>())
            //{
            //    ProducLimit.Add(conf.minerewardtype, new DailyProducLimit(conf));
            //}
        }

        public override void Reset()
        {
            //FriendHelper.Reset();
            //LastOccupyMine = null;
            //m_unreadNotifys.Clear();
            //foreach (var mineTeam in MinerTeams) mineTeam.Reset();
            //m_mineDict?.Clear();
            //m_mineSurpriseDict?.Clear();
            //foreach (var produc in ProducLimit.Values) produc.Reset();
            //DoubleRewardState = default;
            //DoubleRewardRelativeTime = default;
            //MineBuffList?.Clear();
            //MineGrade.SetMineGrade(0);
            //FightRecordList?.Clear();
            //m_receivedMineAttackTip.Clear();
        }

        //public void OnUpdate()
        //{
        //    foreach (var mine in m_mineDict.Values)
        //    {
        //        mine.UpdateTime();
        //    }

        //    if (m_receivedMineAttackTip.Count > 0)
        //    {
        //        foreach (var mineTip in m_receivedMineAttackTip.ToList())
        //        {
        //            mineTip.UpdateTime();
        //            if (mineTip.IsHanded || mineTip.IsTimeout)
        //            {
        //                m_receivedMineAttackTip.Remove(mineTip);
        //            }
        //        }
        //    }

        //    FriendHelper.Update();
        //}


        public void ExistMinecraft()
        {
            MessageSendHelper.Send(new CS_ExitMineFight());
        }

        /// <summary> 返回1表示 采集后会达到上限,返回2表示 已达到上限 返回0表示未达到上限 </summary>
        /// <param name="outReward"></param>
        /// <returns></returns>
        public int CheckRewardIsLimited(RewardView outReward)
        {
            foreach (var limit in ProducLimit.Values)
            {
                if (limit.TargetReward.Type == outReward.Type && limit.TargetReward.Id == outReward.Id)
                {
                    if (limit.FinalLimitValue == limit.CurrentValue)
                        return 2;

                    if ((limit.FinalLimitValue - limit.CurrentValue) < outReward.Num)
                    {
                        return 1;
                    }
                }
            }

            return 0;
        }


        /// <summary>
        /// 申请进入矿区争夺
        /// </summary>
        /// <returns></returns>
        public async void BeginJoinMinecraft()
        {
            var success = await UpdateMinecraftData();
            if (!success) return;

            await SceneSwitcher.BeginSwitchUIOnly<MinecraftView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                var fightRecordRes = await MessageSendHelper.CsMinefightrecord(new CS_MineFightRecord(), 1, true);
                UpdateFightRecord(fightRecordRes.MineRecord, true);
                setProgress(1f);
                await Awaiters.NextFrame;
            });
        }

        public async ETTask<bool> UpdateMinecraftData()
        {
            var response = await MessageSendHelper.CsJoinminefight(new CS_JoinMineFight());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }

            UpdateMineInfo(response.TotalMines);
            UpdateMinerTeamData(response.UsingPetForms);
            UpdateMinerTeamRewards(response.RewardData);
            UpdateMineBuff(response.MineGiftEffect);
            UpdateMineSurpriseObject(response.MineGiftObj);
            UpdateMineDoubleRewardData(response.RewardState, response.NextRewardStateTime);
            UpdateMineDailyLimitData(response.MineDailyReward);
            MineGrade.SetMineGrade(response.MineTotalExp);
            return true;
        }

        public async void RequestUpdateMineReward()
        {
            MessageSendHelper.CsUpdateminerewards(new CS_UpdateMineRewards());
        }

        private void UpdateMineDailyLimitData(MineDailyReward mineDailyReward)
        {
            foreach (var produc in ProducLimit.Values)
                produc.UpdateCurrentValue(0);

            if (mineDailyReward == null) return;

            for (int i = 0; i < mineDailyReward.RewardCfgId.Count; i++)
            {
                var id = mineDailyReward.RewardCfgId[i];
                var newValue = mineDailyReward.DailyGainCount[i];
                if (ProducLimit.TryGetValue(id, out DailyProducLimit value))
                {
                    value.UpdateCurrentValue(newValue);
                }
            }

            EventManager.Dispatch(HotfixEventId.OnMineDailyProduValueChanged);
        }

        private void UpdateMineSurpriseObject(IList<MineGiftObj> mineGiftObj)
        {
            List<long> existKeys = new List<long>();

            foreach (var surpriseObj in mineGiftObj)
            {
                if (m_mineSurpriseDict.ContainsKey(surpriseObj.GiftId))
                {
                    m_mineSurpriseDict[surpriseObj.GiftId].Parse(surpriseObj);
                }
                else
                {
                    var newSurprise = new MineSurprise(surpriseObj);
                    m_mineSurpriseDict.Add(newSurprise.ID, newSurprise);
                    OnNewSurpriseArrived?.Invoke(newSurprise);
                }

                existKeys.Add(surpriseObj.GiftId);
            }

            foreach (var key in m_mineSurpriseDict.Keys.ToList())
            {
                if (!existKeys.Contains(key))
                {
                    if (m_mineSurpriseDict.TryGetValue(key, out MineSurprise value))
                    {
                        m_mineSurpriseDict.Remove(key);
                        OnSurpriseRemoved?.Invoke(value);
                    }
                }
            }
        }

        private void UpdateMineBuff(IList<MineGiftEffect> mineGiftEffect)
        {
            MineBuffList.Clear();
            foreach (var effectData in mineGiftEffect)
            {
                MineBuffList.Add(new MineBuff(effectData));
            }

            OnMineBuffUpdated?.Invoke();
        }

        public RewardView OccupyTickPrice { get; private set; }

        public async ETTask<bool> BuyOccupyTicket()
        {
            var response = await MessageSendHelper.CsBuyexploitscroll(new CS_BuyExploitScroll { BuyNum = 1 });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }

            return true;
        }

        /// <summary> 获取加成(VIP+矿区等级加成) </summary>
        /// <param name="reward"></param>
        /// <returns></returns>
        public long GetMineRewardPlus(RewardView reward, EnumMineQuality quality)
        {
            if (reward.Type == RewardTypeEnum.RteMineExp) return reward.Num;//矿区经验不享受加成

            var vipConf = GameDoc.ExcelLoader.GetExcelData<Excel.VIPConfig>()["id"][GameDoc.PlayerManager.VipLevel];
            var factor = 1 + vipConf.mineexaddition / 1000f;
            MineGrade.PlusTypeEnum plusType = default;
            switch (quality)
            {
                case EnumMineQuality.EmqPoor: plusType = MineGrade.PlusTypeEnum.Type3; break;
                case EnumMineQuality.EmqNormal: plusType = MineGrade.PlusTypeEnum.Type2; break;
                case EnumMineQuality.EmqRich: plusType = MineGrade.PlusTypeEnum.Type1; break;
            }
            factor += MineGrade.GetPlusFactorByType(plusType) / 1000f;
            return (long)(reward.Num * factor + 0.5f);
        }

        

        /// <summary>
        /// 向服务器发送选中奖励请求
        /// </summary>
        /// <param name="selectReward"></param>
        public void SendRewardSelection(int selectIndex, Mine mine)
        {
            MessageSendHelper.Send(
                new CS_ChooseRewardType
                {
                    MineId = mine.ID.ToString(),
                    ChooseIndex = selectIndex
                });
        }

        /// <summary>
        /// 处理矿区PVP请求
        /// </summary>
        /// <param name="tip"></param>
        /// <param name="acceptOrNot"></param>
        public void HandleAttackTip(MineAttackTip tip, bool acceptOrNot)
        {
            if (GameDoc.FightManager.IsFighting)
            {
                TipsView.ShowTipsView(GameDoc.StrLib[2493]);
                return;
            }

            if (m_receivedMineAttackTip.Remove(tip))
            {
                tip.IsHanded = true;
                MessageSendHelper.Send(new CS_ResponseMinePvpFight { AcceptBattle = acceptOrNot, MineId = tip.MineId.ToString() });
            }
        }

        public MineAttackTip GetAttackTipByMine(Mine mine)
        {
            foreach (var tip in m_receivedMineAttackTip)
            {
                if (tip.MineId == mine.ID)
                    return tip;
            }

            return null;
        }

        public async void ClaimReward(MineTeam minerTeam)
        {
            var response = await MessageSendHelper.CsClaimminereward(
                new CS_ClaimMineReward
                {
                    ClaimIndex = (int)minerTeam.TeamNum
                });

            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                var getView = CommGetView.Invoke(response.Reward);

                if (!string.IsNullOrEmpty(response.WinnerName))
                    getView.ShowTipContent(string.Format(GameDoc.StrLib[2618], response.WinnerName));
            }
        }

        /// <summary>
        /// 获取可供选择的矿区队伍配置名称列表
        /// </summary>
        /// <returns></returns>
        public List<MineTeam> GetIdleTeams()
        {
            List<MineTeam> team = new List<MineTeam>();
            foreach (var mineTeam in MinerTeams)
            {
                if (mineTeam.State == MineTeam.TeamState.Idle)
                    team.Add(mineTeam);
            }

            return team;
        }

        public int GetNoneConfigTeam()
        {
            int res = 0;
            foreach (var mineTeam in MinerTeams)
            {
                if (mineTeam.State == MineTeam.TeamState.NoneConfig)
                    res++;
            }

            return res;
        }

        public List<MineTeam> GetAllMineTeams()
        {
            return MinerTeams.ToList();
        }

        /// <summary>
        /// 根据矿区Id获得矿区对象
        /// </summary>
        /// <param name="mineId"></param>
        /// <returns></returns>
        public Mine GetMineById(int mineId)
        {
            m_mineDict.TryGetValue(mineId, out Mine res);
            return res;
        }

        public List<MineSurprise> GetMineSurpriseList()
        {
            return m_mineSurpriseDict.Values.ToList();
        }

        public MineFightRecordData GetNotify()
        {
            if (m_unreadNotifys.Count > 0)
            {
                return m_unreadNotifys.Dequeue();
            }

            return null;
        }

        /// <summary>
        /// 发起占领矿脉请求
        /// </summary>
        /// <param name="target">目标矿脉</param>
        /// <param name="formIdx">占领阵容</param>
        public async ETTask<bool> OccupyMine(Mine target, TeamNumEnum formIdx)
        {
            var preState = target.State;

            var response =
                await MessageSendHelper.CsOccupymine(
                    new CS_OccupyMine { FormIdx = (int)formIdx, MineId = target.ID.ToString() });

            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }
            else
            {
                LastOccupyMine = target;
                if (preState == EnumMineState.EmsProducting)//对一个生产状态下的矿区发起掠夺，弹出掠夺等待界面
                {
                    GameDocument.Instance.UIManager.ShowUI<Minecraft_IntroBattle>();
                }
                return true;
            }
        }

        //[MessageHandler(MessageId.SC_UpdateMineInfo)]
        void ReceiveUpdateMineInfoMsg(SC_UpdateMineInfo msg)
        {
            UpdateMineInfo(msg.UpdateMines);
        }

        //[MessageHandler(MessageId.SC_MineGainDailyReward)]
        void ReceiveMineGainDailyReward(SC_MineGainDailyReward msg)
        {
            UpdateMineDailyLimitData(msg.MineDailyReward);
        }

        //[MessageHandler(MessageId.SC_UpdateMineRewardTime)]
        void ReceiveMineRewardTime(SC_UpdateMineRewardTime msg)
        {
            UpdateMineDoubleRewardData(msg.RewardState, msg.NextRewardStateTime);
        }

        private void UpdateMineDoubleRewardData(EnumMineRewardState state, long serverTimestamp)
        {
            DoubleRewardState = state;
            DoubleRewardRelativeTime = CommonTools.TimestampToDateTime(serverTimestamp);
        }

        //[MessageHandler(MessageId.SC_GenerateMineGift)]
        void OnReceiveMineGiftInfo(SC_GenerateMineGift msg)
        {
            UpdateMineSurpriseObject(msg.MineGiftObj);
        }

        //[MessageHandler(MessageId.SC_UpdateMineGiftEffectInfo)]
        void OnReceivedMineEffectMessage(SC_UpdateMineGiftEffectInfo msg)
        {
            UpdateMineBuff(msg.MineGiftEffect);
        }

        //[MessageHandler(MessageId.SC_UpdateMineExp)]
        void OnReceivedUpdateMineExp(SC_UpdateMineExp msg)
        {
            int oldLvl = MineGrade.Grade;
            MineGrade.SetMineGrade(msg.MineTotalExp);
            int newLvl = MineGrade.Grade;
            if (oldLvl > 0 && newLvl > oldLvl)
            {
                //矿区等级提升
                GameDocument.Instance.UIManager.ShowWindowWithSequence<MinecraftLvlUpView>((view) =>
                {
                    if (view is MinecraftLvlUpView lvlUpView)
                    {
                        lvlUpView.SetLvl(newLvl);
                    }
                });
            }
        }

        //[MessageHandler(MessageId.SC_KickOutFromMineFight)]
        async void OnServerKickout(SC_KickOutFromMineFight msg)
        {
            //使用场景切换逻辑,释放矿区资源
            await SceneSwitcher.BeginSwitchPagebackUIOnly(LoadingView.ViewStyle.Door, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                setProgress(1f);
                await Awaiters.NextFrame;
            });
        }

        //[MessageHandler(MessageId.SC_RequestMinePvpFight)]
        void ReceivedPvpFightTip(SC_RequestMinePvpFight msg)
        {
            var mineId = int.Parse(msg.MineId);
            var conf = GameDoc.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][msg.MineType];
            var newTip = new MineAttackTip
            {
                MineId = mineId,
                RemainHandleTime = GameDoc.GameConfig.waitminebattletime,
                AttackedMineLevel = (EnumMineLevel)conf.level,
                AttackedMineQuality = (EnumMineQuality)conf.quality
            };
            m_receivedMineAttackTip.Add(newTip);

            MinecraftTipView.PopUI(newTip);
        }

        //[MessageHandler(MessageId.SC_UpdateUsingPetForm)]
        void ReceivedPetFormUpdate(SC_UpdateUsingPetForm msg)
        {
            var petFormInfo = msg.UsingPetForms;
            UpdateMinerTeamData(petFormInfo);
        }

        //[MessageHandler(MessageId.SC_UpdateMineRewards)]
        void ReceivedMinerTeamRewardsState(SC_UpdateMineRewards msg)
        {
            UpdateMinerTeamRewards(msg.RewardData);
        }

        //[MessageHandler(MessageId.SC_MineFightRecord)]
        void ReceivedFightRecord(SC_MineFightRecord msg)
        {
            UpdateFightRecord(msg.MineRecord, msg.NeedClear);
        }

        void UpdateMinerTeamRewards(IList<MineRewardInfo> rewardData)
        {
            foreach (var mineTeam in MinerTeams)
            {
                mineTeam.OutputReward = null;
                mineTeam.RewardMineIcon = null;
                OnMineRewardUpdate?.Invoke(mineTeam.TeamIdx, false);
            }

            foreach (var rewardInfo in rewardData)
            {
                foreach (var mineTeam in MinerTeams)
                {
                    if ((int)mineTeam.TeamNum == rewardInfo.FromIndex)
                    {
                        mineTeam.OutputReward = rewardInfo.Reward;
                        if (mineTeam.HasRewardToClaim)
                        {
                            var conf = GameDoc.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][rewardInfo.CfgId];
                            var quality = (EnumMineQuality)conf.quality;
                            var level = (EnumMineLevel)conf.level;

                            mineTeam.RewardMineIcon = CommonTools.GetMineIcon(quality, level);
                            mineTeam.RewardMineQualityBordIcon = MineObject.GetMineQualityBorder(quality);

                            OnMineRewardUpdate?.Invoke(mineTeam.TeamIdx, true);
                        }
                        else
                        {
                            OnMineRewardUpdate?.Invoke(mineTeam.TeamIdx, false);
                        }
                    }
                }
            }
        }

        private void UpdateMinerTeamData(PetFormOccupyMineDict petFormInfo)
        {
            foreach (var mineTeam in MinerTeams)
            {
                mineTeam.MineId = -1;
            }

            if (petFormInfo == null) return;

            for (int i = 0; i < petFormInfo.Keys.Count; i++)
            {
                var teamNum = (TeamNumEnum)petFormInfo.Keys[i];
                var mineId = int.Parse(petFormInfo.Values[i]);
                foreach (var mineTeam in MinerTeams)
                {
                    if (mineTeam.TeamNum == teamNum)
                    {
                        mineTeam.MineId = mineId;
                        break;
                    }
                }
            }
        }

        
        private void UpdateFightRecord(IList<MineFightRecordInfo> mineRecordList, bool updateAll)
        {
            if (updateAll)//全量更新
            {
                FightRecordList.Clear();
                foreach (var recordData in mineRecordList)
                    FightRecordList.Add(new MineFightRecordData(recordData));
            }
            else//增加新的Item
            {
                foreach (var recordData in mineRecordList)
                {
                    var newRecord = new MineFightRecordData(recordData);
                    FightRecordList.Add(newRecord);
                    m_unreadNotifys.Enqueue(newRecord);
                }

                OnFightRecordAddNew?.Invoke();
            }

            OnFightRecordUpdated?.Invoke();
        }

        void UpdateMineInfo(IEnumerable<MineInfo> mineInfos)
        {
            foreach (var mineInfo in mineInfos)
            {
                var mineId = int.Parse(mineInfo.Id);
                if (m_mineDict.TryGetValue(mineId, out Mine mineObj))
                {
                    mineObj.Parse(mineInfo);
                }
                else
                {
                    m_mineDict.Add(mineId, new Mine(mineInfo));
                }
            }
        }

        public MinecraftManager()
        {
            //MinerTeams.Add(new MineTeam(0));
            //MinerTeams.Add(new MineTeam(1));
            //MinerTeams.Add(new MineTeam(2));

            //FriendHelper = new MineFriendHelper();
            //var rewardData = GameDocument.Instance.GameConfig.mineexploitscrollprice;
            //OccupyTickPrice = new RewardView(rewardData[0], rewardData[1], rewardData[2]);
            //FightRecordList = new List<MineFightRecordData>();
        }
    }
}
