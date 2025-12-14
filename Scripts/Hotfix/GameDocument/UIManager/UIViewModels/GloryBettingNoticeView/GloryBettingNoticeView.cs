using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("GloryBettingNoticeView", EnumUIType.Window)]
    public partial class GloryBettingNoticeView : UIViewModelBase
    {
        public void SetData(GloryBettingManul.BettingRecord newBettingRec)
        {
            Bg_Win.gameObject.SetActiveEx(newBettingRec.IsWin);
            Bg_Lose.gameObject.SetActiveEx(!newBettingRec.IsWin);

            ScheduleName.text = newBettingRec.NameOfMatch;
            var winner = newBettingRec.Winner;
            WinnerHead.SetData(winner.AvatarBorder, winner.Avatar, winner.AvatarBorderRank);
            WinnerName_Text.text = winner.Name;
            if (!newBettingRec.IsWin)
            {
                RewardNode_ContentSizeFitter.gameObject.SetActiveEx(false);
            }
            else
            {
                RewardNode_ContentSizeFitter.gameObject.SetActiveEx(true);
                RewardIcon_Image.SetSprite(newBettingRec.BettingIncoming.Icon);
                RewardNum.text = (newBettingRec.BettingIncoming.Num + newBettingRec.QuizCostCount).ToKMString();
            }
        }
    }
}
