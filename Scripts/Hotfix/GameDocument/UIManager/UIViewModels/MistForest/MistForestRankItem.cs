using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ETHotfix.GameManager.MistBattleRank;

namespace ETHotfix
{
    public class MistForestRankItem : UIControllerBase, ILoopListItem<RankData>
    {
        [UIFieldInit("PlayerName")]
        public Text PlayerNameText;
        [UIFieldInit("Scroe")]
        public Text ScoreText;
        [UIFieldInit("Head")]
        public AvatarController Head;
        [UIFieldInit("rankText")]
        public Text RankText;
        [UIFieldInit("rankIcon")]
        public Image RankIconImg;
        [UIFieldInit("Level")]
        public Text LevelTxt;
        [UIFieldInit("BattlePower")]
        public Text BattlePower;
        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;

        [UIFieldInit("RankingListItem")]
        public ButtonEx RankingListItem_ButtonEx;

        public Action<RankData> ClickAction;
        private RankData mData;
        protected override void OnAwake()
        {
            if (RankingListItem_ButtonEx != null)
            {
                RankingListItem_ButtonEx.onClick.AddListener(() =>
                {
                       ClickAction?.Invoke(mData);
                });
            }
        }

        public void SetData(RankData data)
        {
            mData = data;
            if (PlayerNameText != null) PlayerNameText.text = data.Name;
            if (ScoreText != null) ScoreText.text = data.Score.ToString();
            if (LevelTxt != null) LevelTxt.text = data.Level.ToString();
            if (Head != null) Head.SetData(data.AvatarBorder, data.Avater, data.AvatarRankIndex);
            if (BattlePower != null) BattlePower.text = data.BattlePower.ToKMString();
            if (TitleIdentifyControl != null) TitleIdentifyControl.SetTitle(data.TitleId);
            bool needShowRankImg = data.Rank <= 3;
            if (needShowRankImg && RankIconImg != null)
            {
                RankIconImg.gameObject.SetActive(true);
                RankText.gameObject.SetActive(false);
                switch (data.Rank)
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
                RankText.text = data.Rank.ToString();
            }
        }
    }
}


