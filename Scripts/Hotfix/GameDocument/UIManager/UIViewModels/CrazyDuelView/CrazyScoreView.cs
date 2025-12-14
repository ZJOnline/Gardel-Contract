using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("CrazyScoreView", EnumUIType.Window)]
    public partial class CrazyScoreView : UIViewModelBase
    {
        GPCommon.Timer timer;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            var list = GameDocument.Instance.ExcelLoader.GetExcelData<CrazyDuelReward>().ToList();
            ScrollView_LoopListView.UpdateList<CrazyDuelReward, CrazyScoreItem>(this, list);
            TextSelfScore.text = GameDocument.Instance.CrazyDuelManager.Weekscore.ToString();
            timer?.TryKill();
            TimeSpan ts = CommonTools.WeeklyRefreshTime - CommonTools.ServerTime;
            TextTimeOut.text = string.Format(GameDocument.Instance.StrLib[1304], ts.ToAutoDayOrHMS());
            timer = GPCommon.Timer.EndlessRepeat(1, () =>
            {
                ts = CommonTools.WeeklyRefreshTime - CommonTools.ServerTime;
                TextTimeOut.text = string.Format(GameDocument.Instance.StrLib[1304], ts.ToAutoDayOrHMS());
            });
        }

        protected override void OnHide()
        {
            timer?.TryKill();
        }
    }
}
