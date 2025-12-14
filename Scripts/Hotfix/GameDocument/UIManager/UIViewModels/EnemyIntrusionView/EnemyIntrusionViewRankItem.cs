using ETHotfix;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class EnemyIntrusionViewRankItem : UIControllerBase, ILoopListItem<RankingPlayerInfo>
    {
        [UIFieldInit("Rank")]
        public Text Rank;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Num")]
        public Text Num;

        [UIFieldInit("RankImg")]
        public Image RankImg;

        [UIFieldInit("Bg")]
        public Image Bg;

        [UIFieldInit("WhiteBg")]
        public Image WhiteBg;
        
        public RankingPlayerInfo rank;
        public void SetData(RankingPlayerInfo data)
        {

            if (Rank != null)
                Rank.gameObject.SetActive(data != null);
            if (Name != null)
                Name.gameObject.SetActive(data != null);
            if (RankImg != null)
                RankImg.gameObject.SetActive(data != null);
            if (Num != null)
                Num.gameObject.SetActive(data != null);
            if (data!=null)
            {
                rank = data;
                Num.text = data.TotalDamage.ToString();
                Name.text = data.PlayerName;
                SetRank(data.RankingIndex);
            }
            if (data == null)
            {
                Name.gameObject.SetActive(true);
                Name.text = GameDocument.Instance.StrLib[614];
            }
        }

        public void SetRank(int RankIndex)
        {
            bool needShowRankImg = RankIndex <= 3;
            if (Bg != null)
                Bg.gameObject.SetActive(RankIndex%2==1);
            if (WhiteBg != null)
                WhiteBg.gameObject.SetActive(RankIndex % 2 == 0);

            if (needShowRankImg && RankImg != null)
            {
                if (RankImg != null)
                    RankImg.gameObject.SetActive(true);
                if (Rank != null)
                    Rank.gameObject.SetActive(false);
                switch (RankIndex)
                {
                    case 1: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && Rank != null)
            {
                if (RankImg != null)
                    RankImg.gameObject.SetActive(false);
                if (Rank != null)
                {
                    Rank.gameObject.SetActive(true);
                    Rank.text = RankIndex.ToString();
                }
            }
        }

    }

}
