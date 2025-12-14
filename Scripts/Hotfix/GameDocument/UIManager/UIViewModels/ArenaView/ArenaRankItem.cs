using ETHotfix.PetUtils;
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
    public partial class ArenaRankItem : UIControllerBase, ILoopListItem<ArenaRankingPlayerInfo>
    {
        [UIFieldInit("PlayerName")]
        public Text PlayerNameText;
        [UIFieldInit("PlayerHeadItem")]
        public PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("rankText")]
        public Text RankText;
        [UIFieldInit("rankIcon")]
        public Image RankIconImg;
        [UIFieldInit("Level")]
        public Text Level;
        [UIFieldInit("avatorImg")]
        public Image AvatorImg;
        [UIFieldInit("BattlePower")]
        public Text BattlePower;
        [UIFieldInit("Scroe")]
        public Text Scroe;
        [UIFieldInit("TitleIdentifyControl")]
        TitleIdentifyControl TitleIdentifyControl;
        ArenaRankingPlayerInfo info;
        protected override void OnAwake()
        {

        }
        void OnShowPlayerInfo(string playerId)
        {
            GameDocument.Instance.ArenaManager.RequestClaimArenaOpponentTotalInfo(playerId, (it) =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaPlayerView>().SetInfo(it);
            });
        }
        public void SetData(ArenaRankingPlayerInfo data)
        {
            this.info = data;
            if (PlayerNameText != null) PlayerNameText.text = GameDocument.Instance.ArenaManager.GetContinsServerName(data.SimpleInfo.Name, data.SimpleInfo.ServerIndex);
            if (TitleIdentifyControl != null) {
                //TitleIdentifyControl.SetTitle(data.SimpleInfo.TitleId);//竞技场不需要显示段位
                TitleIdentifyControl.SetTitle(0);
            }
            if (Level != null) Level.text = data.SimpleInfo.Level.ToString();
            if (PlayerHeadItem != null)
                PlayerHeadItem.SetInfo(data.SimpleInfo.AvatarBorder, data.SimpleInfo.Avatar, data.SimpleInfo.AvatarBorderRank, data.SimpleInfo.PlayerIdx, OnShowPlayerInfo);
            bool needShowRankImg = data.Ranking <= 3;
            if (needShowRankImg && RankIconImg != null)
            {
                RankIconImg.gameObject.SetActive(true);
                RankText.gameObject.SetActive(false);
                switch (data.Ranking)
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
                RankText.text = data.Ranking.ToString();
            }
            BattlePower.text = ((long)(data.SimpleInfo.FightAbility.ToRealAbilityNumber())).ToKMString();
            Scroe.text = data.SimpleInfo.Score.ToKMString();
        }
    }
}