using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ETHotfix.MistRankView_RewardItem;

namespace ETHotfix
{
    public class MistRankView_RewardItem : UIControllerBase, ILoopListItem<RankRewardData>
    {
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
        [UIFieldInit("CommItemList")]
        public List<CommItem> CommItemList;

        public void SetRankStart(int index)
        {
            bool needShowRankImg = index <= 3;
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
            bool needShowRankImg = index>=0 && index <= 3;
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
                RankTxtEnd.text = index!=-1?index.ToString(): GameDocument.Instance.StrLib[1068];
            }
        }

        public void SetData(RankRewardData data)
        {
            if (CommItemList != null)
            {
                for (int i = 0; i < CommItemList.Count; i++)
                {
                    if (data.RewardList.Count > i)
                    {
                        CommItemList[i].Show();
                        CommItemList[i].SetRewardView(data.RewardList[i]);
                    }
                    else
                        CommItemList[i].Hide();
                }
            }

            if (data.RankStart == data.RankEnd)
            {
                EndNode.SetActive(false);
                Slip.SetActive(false);
                SetRankStart(data.RankStart);
            }
            else
            {
                Slip.SetActive(true);
                EndNode.SetActive(true);
                SetRankStart(data.RankStart);
                SetRankEnd(data.RankEnd);
            }
        }
    }
}
