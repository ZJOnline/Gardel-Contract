using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETModel;
using Excel;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 限时礼包
    /// </summary>
    public class LimitGiftActivity : Activity, IShowActivity, IRequestableActivity
    {

        /// <summary> 活动状态 </summary>
        public MissionStatusEnum ActivityState { get; private set; }
        /// <summary> 活动名称</summary>
        public override string Name => GameDocument.Instance.StrLib[GameDocument.Instance.GiftManager.GiftConfig[(int)GiftType.LimitGift].name];

        public string PageNodeName => "ActivityLimitGiftView";

        public LimitGiftActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.GiftManager.RequestGiftQuery((int)GiftType.LimitGift);
        }
    }
}
