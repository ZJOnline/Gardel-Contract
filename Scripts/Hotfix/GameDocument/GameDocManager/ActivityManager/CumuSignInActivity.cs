using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETModel;
using static ETHotfix.UIControllerBase;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 累计签到活动
    /// </summary>
    public class CumuSignInActivity : Activity, IRequestableActivity,IShowActivity
    {
        public override string Name => GameDocument.Instance.StrLib[2213];

        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattWelfare;

        public string PageNodeName => AssetList.ActivityCumuSignIn;

        public CumuSignInActivity(ClientActivity activityData)
            : base(activityData)
        {
            
        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.CumuSignInManager.UpdateSignData();
        }
    }
}
