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
    public struct ArenaPlayBack
    {
        public int Index;//-1 表示一场战斗 ，0表示队伍1
        public long BattleLink;
        public int BattleResult;//1:胜利，2:失败
        public string OpponentName;
        public int OpponentAvatarBorder;
        public int OpponentAvatarId;
        public int OpponentAvatarBorderRank;
        public ArenaPlayBack(ArenaBattlePlayBack playBack, int index, string opponentName,
            int opponentAvatarBorder, int opponentAvatarId, int opponentAvatarBorderRank)
        {
            Index = index;
            BattleLink = string.IsNullOrEmpty(playBack.LinkBattleId) ? 0 : long.Parse(playBack.LinkBattleId);
            BattleResult = playBack.BattleResult;
            OpponentName = opponentName;
            OpponentAvatarBorder = opponentAvatarBorder;
            OpponentAvatarId = opponentAvatarId;
            OpponentAvatarBorderRank = opponentAvatarBorderRank;
        }
    }
    public partial class ArenaRecordItem_VideoItem : UIControllerBase, IUIPool<ArenaPlayBack>
    {
        [UIFieldInit("teamName")]
        public UnityEngine.UI.Text teamName;
        [UIFieldInit("btn")]
        public CImage btn_Image;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("leftPlayer")]
        public ETHotfix.ArenaRecordItem_PlayerItem leftPlayer;
        [UIFieldInit("rightPlayer")]
        public ETHotfix.ArenaRecordItem_PlayerItem rightPlayer;


        ArenaPlayBack m_data;
        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(() =>
            {
                if (m_data.BattleLink == 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[9275]);
                    return;
                }
                RecordDifferencesSetting.ShowBattleDetailView(m_data.BattleLink);
            });
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(ArenaPlayBack data)
        {
            m_data = data;
            if (m_data.Index == -1)
            { //只有一场
                teamName.gameObject.SetActive(false);
            }
            else
            {
                teamName.gameObject.SetActive(true);
                teamName.text = GameDocument.Instance.StrLib[103 + m_data.Index];//103 表示队伍1
            }
            bool isWin = m_data.BattleResult == 1;
            leftPlayer.SetInfo(GameDocument.Instance.PlayerManager.PlayerName, isWin, GameDocument.Instance.PlayerManager.AvatarBorderId, GameDocument.Instance.PlayerManager.AvatarId,
                GameDocument.Instance.ArenaManager.PlayerRanking);//左边玩家表示自己
            rightPlayer.SetInfo(m_data.OpponentName, !isWin, m_data.OpponentAvatarBorder, m_data.OpponentAvatarId, m_data.OpponentAvatarBorderRank);
            btn_ButtonEx.gameObject.SetActive(m_data.BattleLink > 0);
        }
    }
}