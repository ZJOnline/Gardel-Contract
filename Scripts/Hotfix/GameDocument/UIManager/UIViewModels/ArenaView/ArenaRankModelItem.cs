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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class ArenaRankModelItem : UIControllerBase
    {
        [UIFieldInit("PetModel")]
        RawImage PetModel;
        [UIFieldInit("Button")]
        ButtonEx Button;
        [UIFieldInit("PlayerName")]
        public Text PlayerNameText;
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


        private PlayerRankingInfo data;
        private ArenaRankingExInfo playerExInfo;
        bool hasShow = false;
        protected override void OnAwake()
        {
            Button.onClick.Add(() =>
            {
                GameDocument.Instance.ArenaManager.RequestClaimArenaOpponentTotalInfo(data.PlayerIdx, (it) =>
                {
                    GameDocument.Instance.UIManager.ShowUI<ArenaPlayerView>().SetInfo(it);
                });
            });
        }
        /// <summary>
        /// 一次隐藏
        /// </summary>
        public void FirstHide()
        {
            if (!hasShow)
                Hide();
        }
        public void SetInfo(PlayerRankingInfo rankingPlayer)
        {
            if (rankingPlayer == null || rankingPlayer.ExInfo == null)
            {

                if (rankingPlayer == null)
                {
                    Debug.LogError("rankingPlayer == null");
                }
                else
                {
                    if (rankingPlayer.ExInfo == null)
                        Debug.LogError(rankingPlayer.PlayerName + " rankingPlayer.ExInfo == null");
                }
                Hide();
                return;
            }
            Show();
            playerExInfo = CommonTools.GetRankingDataExtInfo(rankingPlayer.ExInfo) as ArenaRankingExInfo;
            PetModel.ShowUIModel(playerExInfo.ShowPetId);
            PetModel.SetUIModelAnimation(FightLogic_Hotfix.Scripts.LogicObject.AnimationName.Action);
            SetData(rankingPlayer);
        }


        public void SetData(PlayerRankingInfo data)
        {
            hasShow = true;
            this.data = data;
            PlayerNameText.text = GameDocument.Instance.ArenaManager.GetContinsServerName(data.PlayerName, data.ServerIndex);
            Level.text = data.PlayerLv.ToString();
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
                RankText.text = string.Format(GameDocument.Instance.StrLib[1315], data.Ranking.ToString());
            }
            BattlePower.text = ((long)(playerExInfo.FightAbility.ToRealAbilityNumber())).ToKMString();
            Scroe.text = data.RankingScore.ToKMString();
        }
    }
}