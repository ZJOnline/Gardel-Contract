using ETHotfix.Proto;
using ETModel;
using static ETHotfix.UIControllerBase;

namespace ETHotfix.GameManager
{
    public class AdsActivity : Activity, IRequestableActivity, IShowActivity
    {
        public AdsActivity(ClientActivity activityData) : base(activityData)
        {
        }

        public override string Name => GameDocument.Instance.StrLib[821];
        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattWelfare;
        public string PageNodeName => AssetList.AdsActivityControll;

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.AdBonusManager.GetAdBonusInfo();
        }
    }
}