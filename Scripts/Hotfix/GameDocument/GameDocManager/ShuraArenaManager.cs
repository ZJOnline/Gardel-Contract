using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class ShuraArenaManager : GameDocManagerBase, IUpdatableManager
{
    /// <summary>
    /// panel数据整体更新
    /// </summary>
    public Action action_UpdatePanelData;
    /// <summary>
    /// 服务器推送数据更新
    /// </summary>
    public Action action_UpdateAreaInfo;

    public SC_MagicThronPanel PanelData { get; private set; }
    public Dictionary<int, SC_MagicThronRank> RankDic { get; private set; }

    public ShuraArenaManager()
    {
        RankDic = new Dictionary<int, SC_MagicThronRank>();
    }

    public override void Reset()
    {
        PanelData = null;
        RankDic.Clear();
    }


    #region 发送
    public async ETTask<bool> Send_CS_MagicThronPanel()
    {
        if (PanelData != null)
        {
            return true;
        }
        CS_MagicThronPanel send = new CS_MagicThronPanel();
        var request = await MessageSendHelper.CsMagicthronpanel(send);
        if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
        {
            PanelData = request;
            action_UpdatePanelData?.Invoke();
            return true;
        }
        else
        {
            TipsView.ShowTipsView(request.Result);
            return false;
        }
    }

    /// <summary>
    /// 记录
    /// </summary>
    /// <returns></returns>
    public async ETTask<SC_MagicThronRecord> Send_CS_MagicThronRecord()
    {
        CS_MagicThronRecord send = new CS_MagicThronRecord();
        var request = await MessageSendHelper.CsMagicthronrecord(send);
        return request;
    }

    /// <summary>
    /// 排行榜数据
    /// </summary>
    /// <param name="area"></param>
    /// <returns></returns>
    public async ETTask<SC_MagicThronRank> Send_CS_MagicThronRank(int area)
    {
        if (RankDic.ContainsKey(area) && RankDic[area].ExpireTime > CommonTools.CurrentTimestamp)
        {
            return RankDic[area];
        }
        CS_MagicThronRank send = new CS_MagicThronRank();
        send.Area = area;
        var request = await MessageSendHelper.CsMagicthronrank(send);
        RankDic[area] = request;
        return request;
    }
    #endregion

    #region 接收
    [ETHotfix.MessageHandler(MessageId.SC_MagicAreaInfoUpdate)]
    private void OnSC_MagicAreaInfoUpdate(SC_MagicAreaInfoUpdate request)
    {
        if(PanelData != null)
        {
            PanelData.PlayerRank = request.MyRank;
            PanelData.PlayerCumuDamage = request.MaxDamage;
            PanelData.PlayerLastDamage = request.LastDamage;
            PanelData.BossTimes = request.BossTimes;
            action_UpdateAreaInfo?.Invoke();
        }
    }
    #endregion

    public void OnUpdate()
    {
        if ((PanelData != null && PanelData.ExpireTime <= CommonTools.CurrentTimestamp) || ((CommonTools.WeeklyRefreshTime - CommonTools.ServerTime).TotalMilliseconds <= 0))
        {
            Send_CS_MagicThronPanel().Coroutine();
        }
    }

    public int GetCurBossTimes()
    {
        for (int i = 0; i < PanelData.BossTimes.Keys.Count; i++)
        {
            if(PanelData.BossTimes.Keys[i] == PanelData.PlayerArea)
            {
                return PanelData.BossTimes.Values[i];
            }
        }
        return 0;
    }

    /// <summary>
    /// 获取T1-T3显示名字
    /// </summary>
    public string GetAreaName(int area)
    {
        return "T" + area;
    }
}