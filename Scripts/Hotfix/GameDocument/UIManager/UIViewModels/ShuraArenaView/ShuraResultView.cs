using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ShuraResultView", EnumUIType.Window)]
    public partial class ShuraResultView : UIViewModelBase
    {
        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {
            //var data = GameDocument.Instance.ShuraArenaManager.CacheBattleSettle;
            //if(data.BeforeScore < data.NowScore)
            //{
            //    ImageTitle.SetSprite(UISpriteLoader.ShuraArenaView._mfwz_pwts);
            //}
            //else
            //{
            //    ImageTitle.SetSprite(UISpriteLoader.ShuraArenaView._mfwz_pwxj);
            //}
            //TextScoreOld.text = data.BeforeScore.ToKMString();
            //TextScoreNow.text = data.NowScore.ToKMString();
            //TextRankOld.text = data.BeforeRank.ToKMString();
            //TextRankNow.text = data.NowRank.ToKMString();
            //RewardPool_UIControlPool.UpdateList<Reward, CommItem>(data.Rewards);
        }

        protected override void OnHide()
        {
            //GameDocument.Instance.ShuraArenaManager.ClearCacheBattleSettle();
        }
    }
}
