using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 每日签到
    /// </summary>
    public class CumuSignInManager : GameDocManagerBase
    {
        public DateTime NextSignTime;

        public static readonly int PAGECOUNT = 30;

        private List<SignItem> m_signItemList;
        /// <summary> 获取签到选项 </summary>
        public List<SignItem> SignItemList
        {
            get
            {
                List<SignItem> res = new List<SignItem>();
                int signPageIndex = SignTime / PAGECOUNT;
                for (int i = signPageIndex * PAGECOUNT; i < signPageIndex * PAGECOUNT + PAGECOUNT; i++)
                {
                    if (m_signItemList.Count > i)
                    {
                        res.Add(m_signItemList[i]);
                    }
                }

                return res;
            }
        }

        /// <summary> 累计签到次数 </summary>
        public int SignTime { get; private set; }
        /// <summary> 指示是否可以签到 </summary>
        public bool CanSign
        {
            get
            {
                return CommonTools.ServerTime > NextSignTime;
            }
        }

        public List<Reward> SignInReward = new List<Reward>();

        /// <summary> 当签到相关数据变动时触发 </summary>
        public event Action<SignItem> OnSignStateChanged;

        protected override void OnInit()
        {
            m_signItemList = GetSignItem();
        }

        public override void Reset()
        {
            //SignItemList.Clear();
            m_signItemList = GetSignItem();
            NextSignTime = DateTime.MaxValue;
            SignTime = 0;
            SignInReward?.Clear();
        }

        public async ETTask UpdateSignData()
        {
            var response = await MessageSendHelper.CsClaimcumusignin(new CS_ClaimCumuSignIn());
            NextSignTime = CommonTools.BaseTime.AddMilliseconds(response.NextSignInTime);
            SignTime = response.CumuDays;
        }

        public async ETTask<bool> BeginClaim()
        {
            if (!CanSign) return false;

            var response = await MessageSendHelper.CsSignin(new CS_SignIn());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }

            NextSignTime = CommonTools.BaseTime.AddMilliseconds(response.NextSignInTime);
            SignTime++;

            SignItem claimSuccessItem = null;
            foreach (var item in SignItemList)
            {
                if (item.index == SignTime)
                {
                    claimSuccessItem = item; break;
                }
            }
            OnSignStateChanged?.Invoke(claimSuccessItem);

            return true;
        }

        private List<SignItem> GetSignItem()
        {
            List<SignItem> res = new List<SignItem>();
            var config = GameDoc.ExcelLoader.GetExcelData<Excel.CumuSignIn>();

            var daycfgs = config.ToList();
            for (int i = 0; i < daycfgs.Count; i++)
            {
                var dayCfg = daycfgs[i];
                var signItem = new SignItem();
                signItem.index = i + 1;
                signItem.RewardList = CommonTools.GetRewardView(dayCfg.rewards);
                res.Add(signItem);
            }

            return res;
        }


        public class SignItem
        {
            /// <summary> 取值范围从1开始 </summary>
            public int index { get; set; }
            public List<RewardView> RewardList { get; set; }
            /// <summary> 签到选项状态(1:已领取,2:可领取,3:不可领取) </summary>
            public int State
            {
                get
                {
                    var signTime = GameDocument.Instance.CumuSignInManager.SignTime;
                    if (signTime >= index)
                        return 1;
                    else if ((signTime + 1 == index) && GameDocument.Instance.CumuSignInManager.CanSign)
                        return 2;
                    else
                        return 3;
                }
            }
        }
    }
}
