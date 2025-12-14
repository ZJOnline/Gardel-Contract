using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ForeignInvasionRewardItem : UIControllerBase, ILoopListItem<NewForeignInvasionRankingReward>
    {
        [UIFieldInit("RankImg")]
        public UnityEngine.UI.Image RankImg;
        [UIFieldInit("Rank")]
        public UnityEngine.UI.Text Rank;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.HorizontalLayoutGroup Grid_HorizontalLayoutGroup;
        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;

        public void SetData(NewForeignInvasionRankingReward data)
        {

            if (data != null && data.startranking != data.endranking)
            {
                Rank.text = string.Format("{0}-{1}", data.startranking, data.endranking);
                RankImg.gameObject.SetActive(false);
                Rank.gameObject.SetActive(true);
            }
            else if (data != null && data.startranking == data.endranking && data.startranking <= 3)
            {
                Rank.gameObject.SetActive(false);
                RankImg.gameObject.SetActive(true);
                switch (data.startranking)
                {
                    case 1: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            if (data != null)
            {
                var listReward = CommonTools.GetRewardView(data.rewards);
                Grid_UIControlPool.UpdateList<RewardView,CommItem>(listReward);
            }
            else
            {
                List<RewardView> nullList = new List<RewardView>();
                Grid_UIControlPool.UpdateList<RewardView, CommItem>(nullList);
            }
        }

    }
}
