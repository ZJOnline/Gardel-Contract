/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/23 14:02:09
* 文件名：CrossArenaTopPlayMatchView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 巅峰赛匹配界面
    /// </summary>
    [UIViewModel("CrossArenaTopPlayMatchView", EnumUIType.Window)]
    public partial class CrossArenaTopPlayMatchView : UIViewModelBase, IUIUpdator
    {
        CrossArenaTopPlayManager manager;
        public float reqTime = 10f;
        float reqLastTime;
        public float matchTime = 0.5f;
        public int matchIndex = 0;
        float matchLastTime;
        
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaTopPlayManager;
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
            UpdateView();
        }
        protected override void OnHide()
        {
        }

        private void UpdateOtherPlayer()
        {

            switch (manager.Data.State)
            {
                case CrossArenaTopPlayState.TopTopnot:
                case CrossArenaTopPlayState.TopJion:
                case CrossArenaTopPlayState.TopMatching:
                    Debug.LogError("未知异常！！！");
                    break;
                case CrossArenaTopPlayState.TopFight:
                    if (manager.Data.OtherInfo == null)
                    {
                        Matching.gameObject.SetActive(true);
                        InBattle.gameObject.SetActive(false);
                        other.SetData(manager.Data.Group[matchIndex]);
                    }
                    else
                    {
                        Matching.gameObject.SetActive(false);
                        InBattle.gameObject.SetActive(true);
                        other.SetData(manager.Data.OtherInfo);
                    }
                    double time = manager.Data.StateEndTime - CommonTools.CurrentTimestamp;
                    time = time > 0 ? time : 0;
                    var timeSpan = TimeSpan.FromMilliseconds(time);
                    TimeText.text = string.Format(GameDocument.Instance.StrLib[84008], timeSpan.ToAutoDayOrHMS());
                    break;
                case CrossArenaTopPlayState.TopFightend:
                case CrossArenaTopPlayState.TopEnd:
                case CrossArenaTopPlayState.TopView:
                    Hide();
                    GameDocument.Instance.UIManager.ShowUI<CrossArenaTopPlayRankView>();
                    return;
                default:
                    break;
            }
        }

        private void UpdateView()
        {
            UpdateOtherPlayer();
            Self.SetData(manager.Data.SelfInfo);
            CATopPlayerRankControl.UpdateView(true);
        }
        public void OnUpdate()
        {
            if (Time.time - reqLastTime > reqTime)
            {
                reqLastTime = Time.time;
                manager.ReqCS_CrossArenaTopPlay(UpdateView);
            }
            else if (Time.time - matchLastTime > matchTime)
            {
                matchLastTime = Time.time;
                matchIndex++;
                if (matchIndex >= manager.Data.Group.Count)
                {
                    matchIndex = 0;
                }
                if (manager.Data.Group[matchIndex].PlayerId == manager.Data.SelfInfo.PlayerId)//跳过自己
                {
                    matchIndex++;
                    if (matchIndex >= manager.Data.Group.Count)
                    {
                        matchIndex = 0;
                    }
                }
                UpdateOtherPlayer();
            }
        }
    }
}