using ETHotfix.Proto;
using ETModel;
using Excel;
using Google.Protobuf.Collections;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ETHotfix.GameManager.FeatManager;

namespace ETHotfix.GameManager
{

    public class FeatInfo
    {
        private long? m_currentFeatValue;
        public long CurrentFeatValue
        {
            get
            {
                if (!m_currentFeatValue.HasValue)
                    m_currentFeatValue = GameDocument.Instance.BagManager.GetItemNumber(ItemId);
                return m_currentFeatValue.Value;
            }
            set
            {
                if (m_currentFeatValue == value) return;

                m_currentFeatValue = value;
            }
        }

        /// <summary> 重置倒计时 </summary>
        public TimeSpan ResetTime => TimeSpan.FromMilliseconds(m_resetTimeStamp - CommonTools.ServerTime.DateTimeToTimestamp());
        private long m_resetTimeStamp;
        public EnumFeatServiceState State { get; private set; }

        public int FeatType { get; private set; }

        public int FeatName { get; private set; }
        public int FeatItemName { get; private set; }
        public (string, string, string) Icon { get; private set; }

        public int RestTimeTip { get; private set; }

        public int TipInfo { get; private set; }

        public int Rechargeproductid { get; private set; }

        /// <summary> 勋章奖励列表 </summary>
        private List<FeatBonus> _featBonusList;
        public List<FeatBonus> FeatBonusList
        {
            get
            {
                if (_featBonusList == null)
                {
                    _featBonusList = new List<FeatBonus>();
                    foreach (FeatsRewardConfig config in GameDocument.Instance.ExcelLoader.GetExcelData<FeatsRewardConfig>())
                    {
                        if (config.type == FeatType)
                        {
                            _featBonusList.Add(new FeatBonus(config, this));
                        }
                    }
                }
                return _featBonusList;
            }
        }

        public bool ClientModify;

        private int ItemId;
        public FeatInfo(int iFeatType, EnumFeatServiceState featServiceState, long resetTimeStamp, IList<int> claimedExtraRewards,
            IList<int> claimedNormalRewards)
        {
            FeatType = iFeatType;
            State = featServiceState;
            m_resetTimeStamp = resetTimeStamp;
            Rechargeproductid = GameDocument.Instance.GameConfig.featspricerechargeproductid[iFeatType];
            ItemId = GameDocument.Instance.GameConfig.featidlist[iFeatType];
            foreach (var featBonus in FeatBonusList)
            {
                featBonus.UpdateState(claimedExtraRewards, claimedNormalRewards);
            }
            if (iFeatType == 0)
            {
                FeatItemName = 2602;
                FeatName = 1270;
                Icon = (UISpriteLoader.FeatView._gongxun_icon_huodong1, UISpriteLoader.FeatView._gongxun_icon_huodong2, string.Empty);
                RestTimeTip = 2603;
                TipInfo = 2605;
            }
            if (iFeatType == 1)
            {
                FeatItemName = 3047;
                RestTimeTip = 3046;
                FeatName = 3351;
                Icon = (UISpriteLoader.FeatView._gongxun_icon_wujinjianta1, UISpriteLoader.FeatView._gongxun_icon_wujinjianta2, string.Empty);
                TipInfo = 3049;
            }
            if (iFeatType == 2)
            {
                FeatItemName = 3048;
                FeatName = 3353;
                RestTimeTip = 2603;
                TipInfo = 3050;
                Icon = (UISpriteLoader.FeatView._gongxun_icon_xukongmijin1, UISpriteLoader.FeatView._gongxun_icon_xukongmijin2, string.Empty);
            }
        }

        public void Update(EnumFeatServiceState featServiceState, IList<int> claimedExtraRewards,
            IList<int> claimedNormalRewards, long resetTimeStamp)
        {
            m_resetTimeStamp = resetTimeStamp;
            if (ClientModify == false)
            {
                State = featServiceState;
            }
            foreach (var featBonus in FeatBonusList)
            {
                featBonus.UpdateState(claimedExtraRewards, claimedNormalRewards);
            }
        }

        public void UpdateFeatValue()
        {
            CurrentFeatValue = GameDocument.Instance.BagManager.GetItemNumber(ItemId);
        }
        public void ClientModifyUpdate()
        {
            ClientModify = true;
            State = EnumFeatServiceState.ExtraFeat;
        }

    }
    public partial class FeatManager : GameDocManagerBase
    {
        //private long? m_currentFeatValue;
        ///// <summary> 当前功勋值 </summary>
        //public long CurrentFeatValue
        //{
        //    get
        //    {
        //        if (!m_currentFeatValue.HasValue)
        //            m_currentFeatValue = GameDoc.BagManager.GetItemNumber(1115);

        //        return m_currentFeatValue.Value;
        //    }
        //    set
        //    {
        //        if (m_currentFeatValue == value) return;

        //        m_currentFeatValue = value;
        //        OnFeatBonusDataChanged?.Invoke();
        //    }
        //}
        ///// <summary> 重置倒计时 </summary>
        //public TimeSpan ResetTime => TimeSpan.FromMilliseconds(m_resetTimeStamp - CommonTools.ServerTime.DateTimeToTimestamp());
        ///// <summary> 高级勋章购买价格 </summary>
        //public RewardView BuyExtraPrice { get; private set; }
        ///// <summary> 勋章购买状态 </summary>
        //public EnumFeatServiceState State { get; private set; }

        ///// <summary> 勋章奖励列表 </summary>
        //private List<FeatBonus> _featBonusList;
        //public List<FeatBonus> FeatBonusList
        //{
        //    get
        //    {
        //        if (_featBonusList == null)
        //        {
        //            _featBonusList = new List<FeatBonus>();
        //            foreach (FeatsRewardConfig config in GameDoc.ExcelLoader.GetExcelData<FeatsRewardConfig>())
        //            {
        //                _featBonusList.Add(new FeatBonus(config));
        //            }
        //        }
        //        return _featBonusList;
        //    }
        //}
        /// <summary> 当勋章奖励数据状态变化时触发 </summary>
        public event Action OnFeatBonusDataChanged;

        //private long m_resetTimeStamp;

        Dictionary<int, FeatInfo> featInfoDic = new Dictionary<int, FeatInfo>();
        public Dictionary<int, FeatInfo> FeatInfoDic { get => featInfoDic; }

        public int ViewSelectFeatType=0;
        public async ETTask GetFeatsInfo()
        {
            await MessageSendHelper.CsGetfeatsinfo(new CS_GetFeatsInfo());
        }

        protected override void OnInit()
        {
            //BuyExtraPrice = new RewardView(GameDoc.GameConfig.advancedfeatsprice);

            GameDoc.BagManager.OnBagUpdate += UpdateFeatValue;
        }

        private void UpdateFeatValue()
        {
            foreach (var item in featInfoDic.Keys)
            {
                featInfoDic[item].UpdateFeatValue();
            }

            OnFeatBonusDataChanged?.Invoke();
            //CurrentFeatValue = GameDoc.BagManager.GetItemNumber(1115);
        }

        //public async ETTask<bool> BuyExtra()
        //{
        //    if (State == EnumFeatServiceState.ExtraFeat) return false;

        //    if (ResUtil.TryUseResNotShowTip((int)BuyExtraPrice.Type, BuyExtraPrice.Id, BuyExtraPrice.Num))
        //    {
        //        var response = await MessageSendHelper.CsBuyadvancefeats(new CS_BuyAdvanceFeats());
        //        if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
        //        {
        //            TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //            return false;
        //        }
        //        else
        //        {
        //            State = EnumFeatServiceState.ExtraFeat;
        //            OnFeatBonusDataChanged?.Invoke();
        //            return true;
        //        }
        //    }

        //    return false;
        //}

        /// <summary>
        /// 获得所有高级奖励总和和可领取额外奖励总和(已解锁部分)
        /// </summary>
        /// <returns></returns>
        public void GetExtraBonusWhenBuyExtra(int iFeatType, out List<RewardView> allExtraBonus, out List<RewardView> canClaimBonus)
        {
            Dictionary<RewardView.IdentityDefine, RewardView> allExtraBonusDict = new Dictionary<RewardView.IdentityDefine, RewardView>();
            Dictionary<RewardView.IdentityDefine, RewardView> canClaimBonusDict = new Dictionary<RewardView.IdentityDefine, RewardView>();
            FeatInfo featInfo = null;
            featInfoDic.TryGetValue(iFeatType, out featInfo);
            if (featInfo != null)
            {
                foreach (var bonus in featInfo.FeatBonusList)
                {
                    foreach (var bonusData in bonus.ExtraBonus)
                    {
                        if (!allExtraBonusDict.ContainsKey(bonusData.Reward.Identity))
                        {
                            var reward = bonusData.Reward;
                            allExtraBonusDict.Add(bonusData.Reward.Identity, new RewardView(reward.Type, reward.Id, reward.Num));
                        }
                        else
                        {
                            allExtraBonusDict[bonusData.Reward.Identity].Num += bonusData.Reward.Num;
                        }
                    }

                    if (bonus.IsArrivableToClaim)
                    {
                        foreach (var bonusData in bonus.ExtraBonus)
                        {
                            if (!canClaimBonusDict.ContainsKey(bonusData.Reward.Identity))
                            {
                                var reward = bonusData.Reward;
                                canClaimBonusDict.Add(bonusData.Reward.Identity, new RewardView(reward.Type, reward.Id, reward.Num));
                            }
                            else
                            {
                                canClaimBonusDict[bonusData.Reward.Identity].Num += bonusData.Reward.Num;
                            }
                        }
                    }
                }

            }

            allExtraBonus = allExtraBonusDict.Values.ToList();
            canClaimBonus = canClaimBonusDict.Values.ToList();
        }

        [MessageHandler(MessageId.SC_GetFeatsInfo)]
        void OnReceivedFeatsInfo(SC_GetFeatsInfo msg)
        {
            if (msg.RetCode.RetCode_ != RetCodeEnum.RceSuccess) return;

            for (int i = 0; i < msg.Info.count; i++)
            {
                if (!featInfoDic.ContainsKey(msg.Info[i].Type))
                {
                    var featInfo = new FeatInfo(msg.Info[i].Type, (EnumFeatServiceState)msg.Info[i].FeatsType, msg.Info[i].ResetTime,
                    msg.Info[i].ClaimedAdvancedReward, msg.Info[i].ClaimedBasicReward);
                    featInfoDic.Add(msg.Info[i].Type, featInfo);
                }
                else
                {
                    featInfoDic[msg.Info[i].Type].Update((EnumFeatServiceState)msg.Info[i].FeatsType,
                    msg.Info[i].ClaimedAdvancedReward, msg.Info[i].ClaimedBasicReward, msg.Info[i].ResetTime);
                }
            }

            //m_resetTimeStamp = msg.ResetTime;

            //if (ClientModify == false)
            //{
            //    State = (EnumFeatServiceState)msg.FeatsType;
            //}

            //var claimedExtraRewards = msg.ClaimedAdvancedReward;
            //var claimedNormalRewards = msg.ClaimedBasicReward;

            //foreach (var featBonus in FeatBonusList)
            //{
            //    featBonus.UpdateState(claimedExtraRewards, claimedNormalRewards);
            //}

            OnFeatBonusDataChanged?.Invoke();
        }

        public override void Reset()
        {
            //ClientModify = false;
            //m_currentFeatValue = null;
            //m_resetTimeStamp = default;
            //State = default;
            featInfoDic.Clear();
            ViewSelectFeatType = 0;
        }

        private bool ClientModify;


        public void SetFeatsState(int iFeatType)
        {
            FeatInfo featInfo = null;
            featInfoDic.TryGetValue(iFeatType, out featInfo);
            if (featInfo != null)
            {
                featInfo.ClientModifyUpdate();
            }
            OnFeatBonusDataChanged?.Invoke();
        }
        public enum EnumFeatServiceState
        {
            /// <summary> 没充钱的穷逼 </summary>
            Normal,
            /// <summary> 充了钱的土豪 </summary>
            ExtraFeat
        }
    }
}
