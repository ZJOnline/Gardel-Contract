using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    public class RechargeRebateActivity : Activity, IShowActivity
    {
        public string PageNodeName => AssetList.RechargeRebateActivityControll;

        public override string Name => GameDocument.Instance.StrLib[4040];

        public int RebateRate { get => rebateRate; }

        private int rebateRate;

        public RechargeRebateActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public override void Init(ClientActivity activityData)
        {
            rebateRate = activityData.RebateRate;
            base.Init(activityData);
        }

        public override void Reset()
        {
            rebateRate = 0;
        }
    }
}
