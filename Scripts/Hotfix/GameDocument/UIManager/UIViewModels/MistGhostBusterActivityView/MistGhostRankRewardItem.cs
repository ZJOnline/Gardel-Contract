using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    public class MistGhostRankRewardItem : UIControllerBase,ILoopListItem<IRankRewardData>
    {
        [UIFieldInit("Rank_Img")]
        public CImage Rank_Img;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt;
        [UIFieldInit("RewardGo")]
        public ETHotfix.UIControlPool RewardGo;
        [UIFieldInit("Rank_Img_End")]
        public CImage Rank_Img_End;
        [UIFieldInit("Rank_Txt_End")]
        public UnityEngine.UI.Text Rank_Txt_End;
        [UIFieldInit("EndNode")]
        public UnityEngine.UI.HorizontalLayoutGroup EndNode;
        [UIFieldInit("Slip")]
        public UnityEngine.UI.Text Slip;



        public void SetData(IRankRewardData data)
        {
            if (data.RankStart == data.RankEnd)
            {
                EndNode.gameObject.SetActive(false);
                Slip.gameObject.SetActive(false);
                SetRankStart(data.RankStart);
            }
            else
            {
                Slip.gameObject.SetActive(true);
                EndNode.gameObject.SetActive(true);
                SetRankStart(data.RankStart);
                SetRankEnd(data.RankEnd);
            }
            RewardGo.UpdateList<List<int>, CommItem>(data.RewardList);
        }
        public void SetRankStart(int index)
        {
            bool needShowRankImg = index <= 3;
            if (needShowRankImg && Rank_Img != null)
            {
                Rank_Img.gameObject.SetActive(true);
                Rank_Txt.gameObject.SetActive(false);
                switch (index)
                {
                    case 1: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && Rank_Txt != null)
            {
                Rank_Img.gameObject.SetActive(false);
                Rank_Txt.gameObject.SetActive(true);
                Rank_Txt.text = index.ToString();
            }
        }

        public void SetRankEnd(int index)
        {
            bool needShowRankImg = index <= 3;
            if (needShowRankImg && Rank_Img_End != null)
            {
                Rank_Img_End.gameObject.SetActive(true);
                Rank_Txt_End.gameObject.SetActive(false);
                switch (index)
                {
                    case 1: Rank_Img_End.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: Rank_Img_End.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: Rank_Img_End.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && Rank_Txt_End != null)
            {
                Rank_Img_End.gameObject.SetActive(false);
                Rank_Txt_End.gameObject.SetActive(true);
                Rank_Txt_End.text = index.ToString();
            }
        }

    }
}
