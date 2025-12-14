using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using UnityEngine;
using UnityScript.Steps;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 首充活动
    /// </summary>
    public class FirstPayActivity : Activity, IRequestableActivity
    {
        public override string Name => String.Empty;

        /// <summary> 首充奖励列表 </summary>
        public List<Bonus> FirstPayBonusList { get; private set; }
        /// <summary> 累充奖励列表 </summary>
        public List<Bonus> CumuPayBonusList { get; private set; }
        /// <summary> 累计充值进度 </summary>
        public int CumuPayStep { get; private set; }
        /// <summary> 表示首充条件是否已经达成 </summary>
        public bool IsFirstPayEnable { get; private set; }
        public bool IsCumuPayEnable => CumuPayStep >= GameDocument.Instance.GameConfig.cumupaymaxstep;
        public event Action OnInfoChange;

        public async ETTask RequestServerData()
        {
            if (FirstPayBonusList == null) FirstPayBonusList = new List<Bonus>();
            else FirstPayBonusList.Clear();

            if (CumuPayBonusList == null) CumuPayBonusList = new List<Bonus>();
            else CumuPayBonusList.Clear();

            CumuPayStep = default;
            IsFirstPayEnable = default;

            await MessageSendHelper.CsGetpayactivityinfo(new CS_GetPayActivityInfo { });
        }


        private void updateActivityBonus(object msg)
        {
            var response = msg as SC_GetPayActivityInfo;
            for (int i = 0; i < response.FirstPayBonusList.Count; i++)
            {
                var protoData = response.FirstPayBonusList[i];
                if (FirstPayBonusList.Count - 1 < i)
                    FirstPayBonusList.Add(new Bonus());
                FirstPayBonusList[i].Parse(protoData, 0);
            }

            for (int i = 0; i < response.CumuPayBonusList.Count; i++)
            {
                var protoData = response.CumuPayBonusList[i];
                if (CumuPayBonusList.Count - 1 < i)
                    CumuPayBonusList.Add(new Bonus());
                CumuPayBonusList[i].Parse(protoData, 1);
            }

            CumuPayStep = response.CumuPayStep;
            IsFirstPayEnable = response.FirstPayEnable;
            EventManager.Dispatch(HotfixEventId.OnFirstPayEnableChanged);

            OnInfoChange?.Invoke();

            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.FIRSTPAY_LEAF);
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.CUMUPAY_LEAF);
        }

        public FirstPayActivity(ClientActivity activityData) : base(activityData)
        {
            MessageDispatcher.AddListener(MessageId.SC_GetPayActivityInfo, updateActivityBonus);
        }

        public class Bonus
        {
            /// <summary> 0:首充 1:累充 </summary>
            public int BonusType { get; private set; }
            /// <summary> 奖励列表 </summary>
            List<RewardView> m_bonusList;
            /// <summary> 0:不可领取 1:已领取 2:一定时间后可领取 </summary>
            public int ClaimState { get; private set; }
            /// <summary> 可领取时间戳 </summary>
            long timeStampToClaim;

            private GPCommon.Timer updateStateTimer;

            public void Parse(PayActivityBonus proto, int bonusType)
            {
                BonusType = bonusType;
                ClaimState = proto.BonusState;
                timeStampToClaim = proto.ClaimTimestamp;
                if (m_bonusList == null) m_bonusList = new List<RewardView>();
                else m_bonusList.Clear();

                foreach (var reward in proto.Bonus)
                {
                    m_bonusList.Add(new RewardView(reward));
                }

                updateStateTimer.TryKill();
                updateStateTimer = null;

                if (ClaimState == 2)
                {
                    float claimRemainTime = (float)GetRemainTimeToClaim().TotalSeconds;
                    if (claimRemainTime > 0)
                    {
                        updateStateTimer = GPCommon.Timer.DelayAction(claimRemainTime, () =>
                          {
                              GameDocument.Instance.RedNoticeManager.UpdateNodeState(BonusType == 0 ? RedTreeNodeName.FIRSTPAY_LEAF : RedTreeNodeName.CUMUPAY_LEAF);
                          });
                    }
                }
            }

            public async ETTask ClaimBonus()
            {
                var response = await MessageSendHelper.CsClaimpayactivitybonus(new CS_ClaimPayActivityBonus { PayRewardType = BonusType });
                if (response.Ret.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.Ret.RetCode_, response.Ret.Params);
                }
            }

            public List<RewardView> GetBonusList()
            {
                return m_bonusList;
            }

            /// <summary> 获得距离可领取时机 </summary>
            /// <returns></returns>
            public TimeSpan GetRemainTimeToClaim()
            {
                float temp = timeStampToClaim - CommonTools.ServerTime.DateTimeToTimestamp();
                return TimeSpan.FromMilliseconds(Mathf.Clamp(temp, 0, float.MaxValue));
            }

        }


    }
}
