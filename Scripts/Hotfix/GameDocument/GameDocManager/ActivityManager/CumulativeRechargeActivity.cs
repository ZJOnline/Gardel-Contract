using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    /// <summary>
    /// 累计充值
    /// </summary>
    public class CumulativeRechargeActivity : GeneralActivity, IShowActivity
    {
        public string PageNodeName => AssetList.ActivityCumulativeRechargeView;

        public CumulativeRechargeActivity(ClientActivity activityData)
           : base(activityData)
        {

        }
        public override string ActivityDescrib
        {
            get => string.Format(base.ActivityDescrib, MissionList.Last().Step);
            ////TODO;测试累计充值活动
            //get => base.ActivityDescrib + "当前累计充值：" + MissionList[0].Step;
        }


    }
}