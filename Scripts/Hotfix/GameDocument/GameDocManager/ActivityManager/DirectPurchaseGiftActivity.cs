using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ETHotfix.GameManager
{


    public class DirectPurchaseGiftActivity : Activity, IRequestableActivity
    {

        public override string Name => string.Empty;


        public DirectPurchaseGiftActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public async ETTask RequestServerData()
        {
            await GameDocument.Instance.DirectPurchaseGiftManager.RequestServerData();
        }
    }
}
