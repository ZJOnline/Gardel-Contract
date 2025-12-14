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
    [UIViewModel("GloryRoadBetMessageBox", EnumUIType.Window)]
    public partial class GloryRoadBetMessageBox : UIViewModelBase
    {
        public System.Action m_OnClick;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnSure);
        }

        private void OnSure()
        {
            m_OnClick?.Invoke();
            Hide();
        }
        public void SetInfo(NodePlayerInfo nodePlayer, List<int> gloryroadquizconsume, System.Action action)
        {
            m_OnClick = action;
            consumeBar_ConsumeBar.SetCfgInfo(gloryroadquizconsume, true, true);
            PlayerHeadItem.SetInfo(nodePlayer.AvatarBorder, nodePlayer.Avatar, nodePlayer.AvatarBorderRank, nodePlayer.PlayerIdx);
            nickName_Text.text = nodePlayer.Name;
            SmallNewTitleMark.gameObject.SetActive(nodePlayer.NewTitleId > 0);
            SmallNewTitleMark.SetInfo(nodePlayer.NewTitleId);
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
    }
}