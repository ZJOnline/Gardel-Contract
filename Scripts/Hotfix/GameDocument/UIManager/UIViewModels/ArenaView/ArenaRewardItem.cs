using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class ArenaRewardItem : UIControllerBase, ILoopListItem<ArenaRankingReward>
    {
        [UIFieldInit("WeekRewardNode")]
        public GameObject WeekRewardNode;
        [UIFieldInit("DailyRewardNode")]
        public GameObject DailyRewardNode;
        [UIFieldInit("Rank_Txt")]
        public Text RankTxt;
        [UIFieldInit("Rank_Img")]
        public Image RankIcon;
        [UIFieldInit("Rank_Txt_End")]
        public Text RankTxtEnd;
        [UIFieldInit("Rank_Img_End")]
        public Image RankIconEnd;
        [UIFieldInit("EndNode")]
        public GameObject EndNode;
        [UIFieldInit("Slip")]
        public GameObject Slip;
        [UIFieldInit("dailyItems")]
        public List<CommItem> dailyItems;
        [UIFieldInit("weekItems")]
        public List<CommItem> weekItems;
        public void SetRankStart(int index)
        {
            //bool needShowRankImg = index <= 3;
            bool needShowRankImg = false;//不需要显示图片
            if (needShowRankImg && RankIcon != null)
            {
                RankIcon.gameObject.SetActive(true);
                RankTxt.gameObject.SetActive(false);
                switch (index)
                {
                    case 1: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && RankTxt != null)
            {
                RankIcon.gameObject.SetActive(false);
                RankTxt.gameObject.SetActive(true);
                RankTxt.text = index.ToString();
            }
        }

        public void SetRankEnd(int index)
        {
            //bool needShowRankImg = index <= 3;
            bool needShowRankImg = false;//不需要显示图片
            if (needShowRankImg && RankIconEnd != null)
            {
                RankIconEnd.gameObject.SetActive(true);
                RankTxtEnd.gameObject.SetActive(false);
                switch (index)
                {
                    case 1: RankIconEnd.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankIconEnd.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankIconEnd.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && RankTxtEnd != null)
            {
                RankIconEnd.gameObject.SetActive(false);
                RankTxtEnd.gameObject.SetActive(true);
                RankTxtEnd.text = index.ToString();
            }
        }

        public void SetData(ArenaRankingReward rankingReward)
        {
            List<List<int>> dailyRewardList = GameDocument.Instance.ArenaManager.RewardById(rankingReward.dailyrewards).showreward;
            List<List<int>> weekRewardList = GameDocument.Instance.ArenaManager.RewardById(rankingReward.weeklyrewards).showreward;
            if (dailyItems != null)
            {
                for (int i = 0; i < dailyItems.Count; i++)
                {
                    if (dailyRewardList.Count > i)
                    {
                        dailyItems[i].Show();
                        dailyItems[i].SetRewardView(new RewardView(dailyRewardList[i]));
                    }
                    else
                        dailyItems[i].Hide();
                }
            }

            if (weekItems != null)
            {
                for (int i = 0; i < weekItems.Count; i++)
                {
                    if (weekRewardList.Count > i)
                    {
                        weekItems[i].Show();
                        weekItems[i].SetRewardView(new RewardView(weekRewardList[i]));
                    }
                    else
                        weekItems[i].Hide();
                }
            }
            if (rankingReward.startranking == rankingReward.endranking)
            {
                EndNode.SetActive(false);
                Slip.SetActive(false);
                SetRankStart(rankingReward.startranking);
            }
            else
            {
                Slip.SetActive(true);
                EndNode.SetActive(true);
                SetRankStart(rankingReward.startranking);
                SetRankEnd(rankingReward.endranking);
            }
        }
        public void SetEveryDay(bool everyDay)
        {
            DailyRewardNode.SetActive(everyDay);
            WeekRewardNode.SetActive(!everyDay);
        }
    }
}