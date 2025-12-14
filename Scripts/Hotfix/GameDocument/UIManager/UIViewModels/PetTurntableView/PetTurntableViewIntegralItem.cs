using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class PetTurntableViewIntegralItem : UIControllerBase,ILoopListItem<RankActivity.RankPlayerData>
    {
     
        [UIFieldInit("RankValueImg")]
        public UnityEngine.UI.Image RankValueImg;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("IntegralValue")]
        public UnityEngine.UI.Text IntegralValue_Text;
        [UIFieldInit("IntegralValue")]
        public UnityEngine.UI.ContentSizeFitter IntegralValue_ContentSizeFitter;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt_Text;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.ContentSizeFitter Rank_Txt_ContentSizeFitter;


        public void SetData(RankActivity.RankPlayerData data)
        {
            if (Name != null) Name.text = data.PlayerName;
            if (IntegralValue_Text != null) IntegralValue_Text.text = data.RankValue.ToKMString();
            //if (LevelTxt != null) LevelTxt.text = data..ToString();
            //if (Avatar != null) Avatar.SetData(data.AvatarBorder, data.AvatarId, data.AvatarRankIndex);

            bool needShowRankImg = data.RankIndex <= 3;
            if (needShowRankImg && RankValueImg != null)
            {
                RankValueImg.gameObject.SetActive(true);
                Rank_Txt_Text.gameObject.SetActive(false);
                switch (data.RankIndex)
                {
                    case 1: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                    default: RankValueImg.sprite = null; break;
                }
            }
            else if (!needShowRankImg && Rank_Txt_Text != null)
            {
                RankValueImg.gameObject.SetActive(false);
                Rank_Txt_Text.gameObject.SetActive(true);
                Rank_Txt_Text.text = data.RankIndex.ToString();
            }
        }
    }
}
