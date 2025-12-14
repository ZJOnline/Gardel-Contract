using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix.GameManager
{
    public class NewBeeGiftActivity : Activity, IRequestableActivity
    {
        public override string Name => throw new System.NotImplementedException();
        public NewBeeGiftActivity(ClientActivity activityData)
         : base(activityData)
        {
        }

        public async ETTask RequestServerData()
        {
           await GameDocument.Instance.NewBeeGiftManager.ClaimNewBeeGift();
        }
    }

  
}
