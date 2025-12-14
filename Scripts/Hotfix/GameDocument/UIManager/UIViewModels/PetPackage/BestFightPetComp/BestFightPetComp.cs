using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class BestFightPetComp : UIControllerBase
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("PlayerName")]
        public GameClass.UI.LocalizationText PlayerName;
        [UIFieldInit("BestFightPetComp")]
        public ButtonEx BestFightPetComp_ButtonEx;
        [UIFieldInit("BestFightPetComp")]
        public SimpleRaycast BestFightPetComp_SimpleRaycast;
        public int petCfgId;
        PetViewManager manager;
        PetBaseProperties petConfig;
        int avatarId;
        int avatarBorder;
        int rankIndex;
        string playerName;
        string playerId;
        [UISerializable]
        public bool ClickShowOtherInfo;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            BestFightPetComp_ButtonEx.onClick.Add(OnShowDetail);
        }

        private void OnShowDetail()
        {
            if (ClickShowOtherInfo)
            {
                if (avatarId > 0)
                {
                    PetInfoViewTools.ShowBestPet(petCfgId, avatarId, avatarBorder, playerName, rankIndex);
                }
            }
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(int petId)
        {
            petCfgId = petId;
            petConfig = manager.FindPetCfgByBookId(petId);
            avatarId = 0;
            playerId = null;
            Hide();
            if (petConfig.startrarity <= 1)
            {
                return;
            }
            manager.ReqStrongestPetPlayer(petCfgId, (response) =>
            {
                if (UIState != EnumViewState.Disposed)
                {
                    if (response.AvatarId != 0)
                    {
                        avatarId = response.AvatarId;
                        avatarBorder = response.AvatarBorder;
                        rankIndex = response.RankIndex;
                        playerName = response.PlayerName;
                        Show();
                        UpdateView();
                    }
                    else
                    {
                        Hide();
                    }
                }
            });



        }


        public void SetInfo(int borderId, int headId, int avatarRankIndex, string playerName,string playerId)
        {
            avatarId = headId;
            avatarBorder = borderId;
            rankIndex = avatarRankIndex;
            this.playerName = playerName;
            this.playerId = playerId;
            UpdateView();
        }

        private void UpdateView()
        {
            PlayerHeadItem.SetInfo(avatarBorder, avatarId, rankIndex, playerId);
            PlayerName.text = playerName;
        }
    }
}