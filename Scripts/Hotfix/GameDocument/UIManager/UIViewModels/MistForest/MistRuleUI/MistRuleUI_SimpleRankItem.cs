using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    public class MistRuleUI_SimpleRankItem : UIControllerBase,ILoopListItem<IRankData>
    {
        [UIFieldInit("RankImg")]
        public CImage RankImg_Image;
        [UIFieldInit("RankImg")]
        public UnityEngine.UI.LayoutElement RankImg_LayoutElement;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num;
        [UIFieldInit("Bg")]
        public CImage Bg_Image;
        [UIFieldInit("Bg")]
        public UnityEngine.UI.LayoutElement Bg_LayoutElement;
        [UIFieldInit("WhiteBg")]
        public CImage WhiteBg_Image;
        [UIFieldInit("WhiteBg")]
        public UnityEngine.UI.LayoutElement WhiteBg_LayoutElement;
        [UIFieldInit("RankText")]
        public UnityEngine.UI.Text RankText;

        public void SetData(IRankData data)
        {

            Name.text = data.Name;
            Num.text = data.Score.ToKMString();
            SetRank(data.Rank);
        }
        public void SetRank(int RankIndex)
        {
            bool needShowRankImg = RankIndex <= 3;
            if (Bg_Image != null)
                Bg_Image.gameObject.SetActive(RankIndex % 2 == 1);
            if (WhiteBg_Image != null)
                WhiteBg_Image.gameObject.SetActive(RankIndex % 2 == 0);

            if (needShowRankImg && RankImg_Image != null)
            {
                if (RankImg_Image != null)
                    RankImg_Image.gameObject.SetActive(true);
                if (RankText != null)
                    RankText.gameObject.SetActive(false);
                switch (RankIndex)
                {
                    case 1: RankImg_Image.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankImg_Image.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankImg_Image.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
            else if (!needShowRankImg && RankText != null)
            {
                if (RankImg_Image != null)
                    RankImg_Image.gameObject.SetActive(false);
                if (RankText != null)
                {
                    RankText.gameObject.SetActive(true);
                    RankText.text = RankIndex.ToString();
                }
            }
        }

    }
}
