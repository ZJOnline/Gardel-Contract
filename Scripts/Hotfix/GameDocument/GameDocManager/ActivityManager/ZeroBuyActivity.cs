using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    public class ZeroBuyActivity :  Activity, IRequestableActivity, IShowActivity, IActivityRedGetAward
    {
        public string PageNodeName => AssetList.ZeroBuyActivityControll;
       // public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattWelfare;

        public override string Name => GameDocument.Instance.StrLib[893];

        public int HasGetAwardCount => GameDocument.Instance.ZeroBuyManager.IsRed==true?1:0;

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.ZeroBuyManager.ClaimZeroBuyInfo();
        }
        public ZeroBuyActivity(ClientActivity activityData) : base(activityData)
        {

        }
    }
}
