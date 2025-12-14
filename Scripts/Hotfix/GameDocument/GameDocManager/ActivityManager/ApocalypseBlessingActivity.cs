using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ApocalypseBlessingActivity : GeneralActivity, IRequestableActivity
    {
        public override string Name => string.Empty;

        public override EnumClientActivityTabType ActivityPageType =>  EnumClientActivityTabType.EcattIndependent;
        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.ApocalypseBlessingManager.ClaimApocalypseBlessingInfo();
        }

        public ApocalypseBlessingActivity(ClientActivity clientActivity) : base(clientActivity)
        {
           
        }
    }
}
