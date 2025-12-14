using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;
using System.Collections.Generic;
using Excel;
using DG.Tweening;

namespace ETHotfix
{
    public class RankActivityPage_RankPlayerItem : UIControllerBase, ILoopListItem<RankActivity.RankPlayerData>
    {
        [UIFieldInit("normalRank")]
        public Text normalRank;
        [UIFieldInit("ranking")]
        public Image ranking;
        [UIFieldInit("playerName")]
        public Text playerName;
        [UIFieldInit("Avatar")]
        public AvatarController Avatar;
        [UIFieldInit("rankValue")]
        public RankActivityPage_RankValue rankValue;
        [UIFieldInit("playerName")]
        public Button PlayerNameButton;
        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;


        public RankActivity.RankPlayerData DataContext { get; private set; }

        protected override void OnAwake()
        {
            Avatar.OnClick += OnClickQueryPlayerRoleInfo;
            PlayerNameButton.onClick.Add(OnClickQueryPlayerRoleInfo);
        }

        private void OnClickQueryPlayerRoleInfo()
        {
            if (DataContext != null)
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(DataContext.PlayerIdx, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo);
                });
            }
        }

        public void SetData(RankActivity.RankPlayerData data)
        {
            DataContext = data;
            if (data.RankIndex > 3)
            {
                normalRank.gameObject.SetActive(true);
                ranking.gameObject.SetActive(false);
                normalRank.text = data.RankIndex.ToString();
            }
            else
            {
                normalRank.gameObject.SetActive(false);
                ranking.gameObject.SetActive(true);
                switch (data.RankIndex)
                {
                    case 1: ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }

            playerName.text = data.PlayerName;
            Avatar.SetData(data.AvatarBorder, data.AvatarId, data.AvatarRankIndex);

            rankValue.SetRankValue(data.RankType, data.RankValue);
            TitleIdentifyControl.SetTitle(data.TitleId);
        }
    }
}
