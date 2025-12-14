using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public class WishData
    {
        /// <summary> 许愿开放时间 </summary>
        public DateTime OpenWishTime { get; private set; }
        /// <summary> 领取开始时间 </summary>
        public DateTime BeginClaimTime { get; private set; }
        /// <summary> 领取结束时间 </summary>
        public DateTime ClaimOverTime => BeginClaimTime.AddDays(1);
        /// <summary> 许愿选项 </summary>
        public List<RewardView> WishOptions { get; private set; } = new List<RewardView>();
        /// <summary> 愿望ID </summary>
        public int WishIndex { get; private set; }
        /// <summary> 补许愿价格 </summary>
        public RewardView Price_RemedyOption { get; private set; }
        /// <summary> 补领价格 </summary>
        public RewardView Price_RemedyClaim { get; private set; }
        /// <summary> 指示是否已领取 </summary>
        public bool IsClaimd { get; private set; }
        /// <summary> 标识是否需要补许愿 </summary>
        public bool NeedRemedySelectWish => !IsClaimd && m_currentSelectWish == -1 && CommonTools.ServerTime > BeginClaimTime;
        /// <summary> 标识是否需要补领 </summary>
        public bool NeedRemedyClaim => false;   // !IsClaimd && CommonTools.ServerTime > ClaimOverTime;
        /// <summary> 指示该愿望是否是当前激活中的愿望 </summary>
        public bool ActivityWish => CommonTools.ServerTime >= OpenWishTime && CommonTools.ServerTime <= BeginClaimTime;

        public int TargetDay { get; private set; }
        public int DescribeId { get; private set; }

        private int m_currentSelectWish = -1;
        /// <summary> 获取当前选定愿望 </summary>
        public RewardView CurrentSelectView
        {
            get => m_currentSelectWish == -1 ? null : WishOptions[m_currentSelectWish];
        }
        /// <summary> 指示是否是一个宠物愿望 </summary>
        public bool IsPetWish { get; private set; }

        public WishData(WishWellConfig conf)
        {
            WishIndex = conf.id;
            Price_RemedyOption = new RewardView(conf.replenishsignprice);
            Price_RemedyClaim = new RewardView(conf.makeupprice);
            TargetDay = conf.claimday;
            DescribeId = conf.describ;

            var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][conf.rewardoptions];
            foreach (var rewardData in rewardConf.showreward)
            {
                IsPetWish = rewardData[0] == (int)RewardTypeEnum.RtePetFragment;
                if (IsPetWish)
                {
                    var fragConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetFragmentConfig>()["id"][rewardData[1]];
                    if (fragConf != null)
                    {
                        var reward = new RewardView(RewardTypeEnum.RtePet, fragConf.petid, 1);
                        WishOptions.Add(reward);
                    }
                }
                else
                {
                    var reward = new RewardView(rewardData);
                    WishOptions.Add(reward);
                }
            }

            if (WishOptions.Count < 3)
            {
                for (int i = 0; i < 3 - WishOptions.Count; i++)
                {
                    WishOptions.Add(null);
                }
            }
        }

        public void Update(WishingWellItem wishItem)
        {
            IsClaimd = wishItem.State == WishStateEnum.WseClaimed;
            m_currentSelectWish = wishItem.State == WishStateEnum.WseUnChoose ? -1 : wishItem.RewardIndex;
            OpenWishTime = CommonTools.TimestampToDateTime(wishItem.WishTime);
            BeginClaimTime = CommonTools.TimestampToDateTime(wishItem.ClaimTime);
        }

        /// <summary> 向服务器发起请求,选择愿望(如果需要补领,此处总是返回false) </summary>
        /// <param name="reward"></param>
        /// <returns></returns>
        public async ETTask<bool> BeginSelectWish(RewardView reward)
        {
            if (NeedRemedyClaim) return false;

            if (m_currentSelectWish >= 0) return false;
            var selectIndex = WishOptions.IndexOf(reward);
            if (selectIndex == -1) return false;

            var response = await MessageSendHelper.CsChoosewishreward(new CS_ChooseWishReward { WishIndex = WishIndex, RewardIndex = selectIndex });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                m_currentSelectWish = selectIndex;
                return true;
            }
        }

        /// <summary> 向服务器发起请求，领取愿望奖励（补领也调用此接口，并且如果需要补选愿望，需要传入参数） </summary>
        /// <param name="reward"></param>
        /// <returns></returns>
        public async ETTask<bool> BeginClaim(RewardView reward = null)
        {
            if (NeedRemedySelectWish && reward == null) return false;

            var request = new CS_ClaimWishReward()
            {
                WishIndex = this.WishIndex,
                RewardIndex = reward != null ? WishOptions.IndexOf(reward) : -1,
            };
            if (NeedRemedySelectWish) request.ClaimType = 2;
            else if (NeedRemedyClaim) request.ClaimType = 1;
            else request.ClaimType = 0;

            var response = await MessageSendHelper.CsClaimwishreward(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                IsClaimd = true;
                m_currentSelectWish = request.RewardIndex != -1 ? request.RewardIndex : m_currentSelectWish;
                return true;
            }
        }
    }
}
