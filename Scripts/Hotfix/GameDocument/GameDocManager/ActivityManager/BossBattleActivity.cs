using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBattleActivity : Activity, IShowActivity, IRequestableActivity, IShowActivityWithEffectLabel
{
    public string PageNodeName => "BossBattlePage";

    public override string Name => GameDocument.Instance.StrLib[83];

    public bool EnableEffect
    {
        get
        {
            if (State == EnumActivityState.CommingSoon)
                return GetStateRelativeTimeSpan().TotalMinutes < 15;
            else if (State == EnumActivityState.Activiting)
                return true;
            return false;
        }
    }


    public BossBattleActivity(ClientActivity activityData) : base(activityData)
    {

    }

    public async ETTask RequestServerData()
    {
        await GameDocument.Instance.BossBattleManager.BossBattleData();
    }
}
