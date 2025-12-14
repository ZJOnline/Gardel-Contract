using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static ETHotfix.UIControllerBase;

namespace ETHotfix.GameManager
{
    public class SevenDayActivity : GeneralActivity
    {
        public override string PageNodeName => AssetList.SevenDaySignIn;
        public SevenDayActivity(ClientActivity activityData) : base(activityData)
        {

        }
    }
}