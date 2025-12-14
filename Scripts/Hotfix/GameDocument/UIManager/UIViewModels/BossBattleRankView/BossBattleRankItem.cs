using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ETHotfix.GameManager.RankActivity;

namespace ETHotfix
{
    public class BossBattleRankItem : UIControllerBase, ILoopListItem<RankPlayerData>
    {
        [UIFieldInit("PlayerName")]
        public Text PlayerNameText;
        [UIFieldInit("Scroe")]
        public Text ScoreText;
        [UIFieldInit("Head")]
        public AvatarController Avatar;
        [UIFieldInit("rankText")]
        public Text RankText;
        [UIFieldInit("rankIcon")]
        public Image RankIconImg;
        [UIFieldInit("Level")]
        public Text LevelTxt;

        public void SetData(RankPlayerData data)
        {
            if (PlayerNameText != null) PlayerNameText.text = data.PlayerName;
            if (ScoreText != null) ScoreText.text = data.RankValue.ToKMString();
            //if (LevelTxt != null) LevelTxt.text = data..ToString();
            if (Avatar != null) Avatar.SetData(data.AvatarBorder, data.AvatarId, data.AvatarRankIndex);

            bool needShowRankImg = data.RankIndex <= 3;
            if (needShowRankImg && RankIconImg != null)
            {
                RankIconImg.gameObject.SetActive(true);
                RankText.gameObject.SetActive(false);
                switch (data.RankIndex)
                {
                    case 1: RankIconImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankIconImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankIconImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                    default: RankIconImg.sprite = null; break;
                }
            }
            else if (!needShowRankImg && RankText != null)
            {
                RankIconImg.gameObject.SetActive(false);
                RankText.gameObject.SetActive(true);
                RankText.text = data.RankIndex.ToString();
            }
        }
    }
}


