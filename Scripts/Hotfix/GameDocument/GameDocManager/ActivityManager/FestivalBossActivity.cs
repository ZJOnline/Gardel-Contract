using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using static ETHotfix.GameManager.RankActivity;

public class FestivalBossStagePoint : IStagePoint
{
    public int Index { get; private set; }

    public IList<Reward> Rewards { get; private set; }

    public int Point { get; private set; }
    public FestivalBossStagePoint(FestivalBossTreasure bossTreasure)
    {
        Index = bossTreasure.Id;
        Rewards = bossTreasure.Reward;
        Point = bossTreasure.Target;
    }

}
public class FestivalBossActivity : GeneralWithRankActivity, IRequestableActivity
{
    public override string Name => GameDocument.Instance.StrLib[5003000];

    public FestivalBossActivity(ClientActivity activityData) : base(activityData)
    {
    }
    public async ETTask RequestServerData()
    {
        await GameDocument.Instance.FestivalBossManager.RequestServerData();
    }
}
