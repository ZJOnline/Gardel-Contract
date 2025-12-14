using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;

namespace ETHotfix
{
    public class PetEscapeActivity : GeneralWithRankActivity, IRequestableActivity
    {
        public PetEscapeActivity(ClientActivity clientActivity) : base(clientActivity)
        {

        }
        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.PetEscapeManager.RequestServerData(ID);
        }
    }
}

