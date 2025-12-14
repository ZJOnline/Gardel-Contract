using ETHotfix.GameManager;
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
    public class PetCouponLvlItem : UIControllerBase
    {
        [UIFieldInit("queryBtn")]
        public CImage queryBtn_Image;
        [UIFieldInit("queryBtn")]
        public ButtonEx queryBtn_ButtonEx;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;

        protected override void OnAwake()
        {
            queryBtn_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<CouponTeamView>();
        }

        protected override void OnShow()
        {
            RefreshView();
            GameDocument.Instance.PetViewManager.PetUpdateAction += PetViewManager_PetUpdateAction;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += PrepareWarManager_OnPrepareWarTeamNumUpdate;
            GameDocument.Instance.PrepareWarManager.CoupTeamLvlUpdate += PrepareWarManager_CoupTeamLvlUpdate;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetViewManager.PetUpdateAction -= PetViewManager_PetUpdateAction;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= PrepareWarManager_OnPrepareWarTeamNumUpdate;
            GameDocument.Instance.PrepareWarManager.CoupTeamLvlUpdate -= PrepareWarManager_CoupTeamLvlUpdate;
        }

        private void PrepareWarManager_OnPrepareWarTeamNumUpdate(TeamNumEnum typeEnum)
        {
            if (typeEnum == TeamNumEnum.TneCoupon)
            {
                RefreshView();
            }
        }

        private void PetViewManager_PetUpdateAction(List<string> obj)
        {
            RefreshView();
        }


        private void PrepareWarManager_CoupTeamLvlUpdate()
        {
            RefreshView();
        }

        void RefreshView()
        {
            Text.text = string.Format(GameDocument.Instance.StrLib[7605], GameDocument.Instance.PetViewManager.CouponLvl, GameDocument.Instance.PrepareWarManager.CoupRecordMaxLvl);
        }
    }
}