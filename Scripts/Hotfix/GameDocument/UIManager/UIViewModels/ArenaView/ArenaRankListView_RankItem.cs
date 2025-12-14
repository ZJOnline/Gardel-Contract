using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using Excel;
using System.Linq;
using System.Collections.Generic;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class ArenaRankListView_RankItem : UIControllerBase, ILoopListItem<ArenaRankingPlayerInfo>
    {
        [UIFieldInit("PlayerName")]
        public Text NickNameTxt;
        [UIFieldInit("rankText")]
        public Text RankTxt;
        [UIFieldInit("Rank_Icon")]
        public Image RankIcon;
        [UIFieldInit("ArenaDan")]
        public TitleIdentifyControl ArenaDanUI;
        [UIFieldInit("IDController")]
        public RoleNewTitleItem NewTitleUI;
        [UIFieldInit("rankValue")]
        public RankActivityPage_RankValue RankValueUI;
        [UIFieldInit("AvatarController")]
        public AvatarController AvatarUI;
        [UIFieldInit("Empty")]
        public GameObject Empty;

        public UniversalRankView HostView => GameDocument.Instance.UIManager.GetUIViewModel<UniversalRankView>();

        ArenaRankingPlayerInfo dataContext_Player;

        protected override void OnAwake()
        {
            AvatarUI.OnClick += AvatarUI_OnClick;
        }

        private async void AvatarUI_OnClick()
        {
            if (dataContext_Player != null)
            {
                var playerId = dataContext_Player.SimpleInfo.PlayerIdx;

                if (GameDocument.Instance.PlayerManager.PlayerId == playerId)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
                }
                else
                {
                    GameDocument.Instance.PlayerManager.QueryPlayerInfo(playerId, (baseInfo) =>
                    {
                        var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                        view.SetInfo(baseInfo);
                    });
                }
            }
        }

        public void SetNullUI(int rank)
        {
            dataContext_Player = null;

            NickNameTxt.text = GameDocument.Instance.StrLib[1942];
            AvatarUI.gameObject.SetActiveEx(false);
            Empty?.SetActiveEx(true);
            ArenaDanUI.gameObject.SetActiveEx(false);
            NewTitleUI.gameObject.SetActiveEx(false);
            SetRankUI(rank);
            RankValueUI.gameObject.SetActiveEx(false);
        }

        public void SetData(ArenaRankingPlayerInfo data)
        {
            dataContext_Player = data;

            NickNameTxt.text = data.SimpleInfo.Name;

            ArenaDanUI.gameObject.SetActiveEx(true);
            ArenaDanUI.SetTitle(data.SimpleInfo.TitleId);
            var danStr = ArenaDanUI.LocalText_LocalizationText.text;

            //NewTitleUI.SetTitleId(data.NewTitleId);

            SetRankUI(data.Ranking);
            RankValueUI.gameObject.SetActiveEx(true);
            string prefix = null;
            if(data.Ranking <= 3)
            {
                prefix = HostView.DataContext.RankDataType.GetRankScoreDesprefix();
            }
            RankValueUI.SetRankValue(HostView.DataContext.RankDataType, data.SimpleInfo.FightAbility, prefix, danStr);
            Empty?.SetActiveEx(false);
            AvatarUI.gameObject.SetActiveEx(true);
            AvatarUI.SetData(data.SimpleInfo.AvatarBorder, data.SimpleInfo.Avatar, data.SimpleInfo.AvatarBorderRank);
        }

        private void SetRankUI(int ranking)
        {
            if (ranking > 3)
            {
                RankIcon.gameObject.SetActiveEx(false);
                RankTxt.gameObject.SetActiveEx(true);

                RankTxt.text = ranking.ToString();
            }
            else
            {
                RankIcon.gameObject.SetActiveEx(true);
                RankTxt.gameObject.SetActiveEx(false);

                switch (ranking)
                {
                    case 1: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
        }
    }
}
