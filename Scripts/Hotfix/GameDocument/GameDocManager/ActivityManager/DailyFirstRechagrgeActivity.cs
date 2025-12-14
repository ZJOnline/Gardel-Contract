using ETHotfix.Proto;
using ETModel;

namespace ETHotfix.GameManager
{
    public class DailyFirstRechagrgeActivity : Activity, IRequestableActivity, IActivityRedGetAward
    {
        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattIndependent;
        public DailyFirstRechagrgeActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public override string Name => string.Empty;

        public int HasGetAwardCount
        {
            get
            {
                var manager = GameDocument.Instance.DailyFirstRechargeManager;
                if (manager.SeverData == null) {
                    return 0;
                }
                return manager.SeverData.ExploreTime + (manager.SeverData.State == PayActivityStateEnum.PasSignOn ? 1 : 0);
            }
        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.DailyFirstRechargeManager.CS_ClaimDailyFirstRechargeInfo();
        }
    }
}