/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/22 21:02:34
* 文件名：CrossArenaTopPlayManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 巅峰竞技场
    /// </summary>
    public class CrossArenaTopPlayManager : GameDocManagerBase
    {
        SC_CrossArenaTopPlay m_data;
        public SC_CrossArenaTopPlay Data => m_data;
        public System.Action InitAction;
        /// <summary>
        /// 是否已报名
        /// </summary>
        public bool IsJoin => Data.TeamInfo != null;
        protected override void OnInit()
        {

        }
        public override void Reset()
        {
            m_data = null;
        }
        /// <summary>
        /// 报名
        /// </summary>
        /// <param name="onfinsh"></param>
        public async void ReqCS_CrossArenaTopPlayJion(System.Action onfinsh)
        {
            var req = await MessageSendHelper.CsCrossarenatopplayjion(new CS_CrossArenaTopPlayJion() { });
            if (req.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke();
                ReqCS_CrossArenaTopPlay();
                TipsView.ShowTipsView(GameDoc.StrLib[84017]);
            }
            else
            {
                TipsView.ShowTipsView(req.RetCode);
            }
        }
        public async void ReqCS_CrossArenaTopPlay(System.Action onfinsh = null)
        {
            var req = await MessageSendHelper.CsCrossarenatopplay(new CS_CrossArenaTopPlay() { });
            if (req.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                m_data = req;
                onfinsh?.Invoke();
                InitAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(req.RetCode);
            }
        }
        public void EnterTopPlayerView()
        {
            ReqCS_CrossArenaTopPlay(() =>
            {
                switch (Data.State)
                {
                    case CrossArenaTopPlayState.TopTopnot:
                    case CrossArenaTopPlayState.TopJion:
                    case CrossArenaTopPlayState.TopMatching:
                        GameDoc.UIManager.ShowUI<CrossArenaTopPlayJoinView>();
                        break;
                    case CrossArenaTopPlayState.TopFight:
                        GameDoc.UIManager.ShowUI<CrossArenaTopPlayMatchView>();
                        break;
                    case CrossArenaTopPlayState.TopFightend:
                    case CrossArenaTopPlayState.TopEnd:
                    case CrossArenaTopPlayState.TopView:
                        GameDoc.UIManager.ShowUI<CrossArenaTopPlayRankView>();
                        break;
                }
            });
        }
    }
}