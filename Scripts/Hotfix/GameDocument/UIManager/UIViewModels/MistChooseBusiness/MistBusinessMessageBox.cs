/* ========================================================================
* 贪欲商人中途胜利失败界面
* 
* 作者：zxl 时间：2021/11/29 14:00:06
* 文件名：MistBusinessMessageBox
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
    ///  贪欲商人中途胜利失败界面
    /// </summary>
    [UIViewModel("MistBusinessMessageBox", EnumUIType.Window)]
    public partial class MistBusinessMessageBox : UIViewModelBase
    {
        long m_targetId;
        bool m_isWin;
        protected override void OnAwake()
        {
            CancelBtn_ButtonEx.onClick.Add(OnCancle);
            OkBtn_ButtonEx.onClick.Add(OnOk);
        }
        protected override void OnClickMask()
        {

        }
        private void OnOk()
        {
            if (m_isWin)
            {
                MistBattleEnvironment.Instance.EventInvoker.StartBusinessManGame(m_targetId);
            }
            Hide();
        }

        private void OnCancle()
        {
            if (m_isWin)
            {
                MistBattleEnvironment.Instance.EventInvoker.ClaimBusinessManReward(m_targetId);
            }
            Hide();
        }
        public void SetInfo(long targetId, bool isWin, List<RewardView> loseRewards = null)
        {
            m_targetId = targetId;
            m_isWin = isWin;
            CancelBtn_ButtonEx.gameObject.SetActive(isWin);
            Win_IconNode.gameObject.SetActive(isWin);
            Lose_IconNode.gameObject.SetActive(!isWin);
            if (isWin)
            {
                WinContentText.text = GameDocument.Instance.StrLib[6275];
                okText.text = GameDocument.Instance.StrLib[6273];

            }
            else
            {
                LoseContentText.text = GameDocument.Instance.StrLib[6276];
                okText.text = GameDocument.Instance.StrLib[1];
                loseRewardList_UIControlPool.UpdateList<RewardView, CommItem>(loseRewards);
            }        
        }
        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistBusinessManDead, OnMistBusinessManDead);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistBusinessManDead, OnMistBusinessManDead);
        }


        private void OnMistBusinessManDead(object obj)
        {
            long unityId = (long)obj;
            if (m_targetId == unityId)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6501], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                {
                    Hide();
                });
            }
        }
    }
}