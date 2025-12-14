using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public interface IMapModeView
    {
        void SetMap(bool isMap);
    }
    [UIViewModel("ArtifactView", EnumUIType.Page)]
    public partial class ArtifactView : UIViewModelBase, IMapModeView
    {
        public TeamTypeEnum TeamType { get; private set; }
        public BattleSubTypeEnum BattleSubType { get; private set; }

        private static int MapArtifactId;
        List<IMapModeView> mapControlList = new List<IMapModeView>();
        bool IsMap => MapArtifactId > 0;

        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);
            ArtifactItemBar_ArtifactView_ArtifactItemBar.InitArtifactIcon();
            foreach (var item in ChildrenUIList)
            {
                if (item.Key is IMapModeView mapView)
                {
                    mapControlList.Add(mapView);
                }
            }
        }

        public void SetTeamType(TeamTypeEnum teamType, BattleSubTypeEnum battleType)
        {
            TeamType = teamType;
            BattleSubType = battleType;
        }

        private void OnEnhanceToggleChanged(bool state)
        {
            if (state && CurrentSelect.IsLocked)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3544]);
                StarUpToggle_Toggle.isOn = true;
                return;
            }

            Page_Enhance.gameObject.SetActiveEx(state);
            if (state)
                Page_Enhance.SetData(CurrentSelect);
        }

        private void OnStarUpToggleChanged(bool state)
        {
            Page_UpStar.gameObject.SetActiveEx(state);
            if (state)
                Page_UpStar.SetData(CurrentSelect);
        }

        protected override void OnShow()
        {
            SetMapMode();
            UpdateTotalView();

            ArtifactItemBar_ArtifactView_ArtifactItemBar.OnArtifactObjectSelected += UpdateTotalView;
            EnhanceToggle_Toggle.onValueChanged.Add(OnEnhanceToggleChanged);
            StarUpToggle_Toggle.onValueChanged.Add(OnStarUpToggleChanged);

            TeamType = TeamTypeEnum.TteCommon;
        }
        protected override void OnHide()
        {
            MapArtifactId = 0;
            ArtifactItemBar_ArtifactView_ArtifactItemBar.OnArtifactObjectSelected -= UpdateTotalView;
            EnhanceToggle_Toggle.onValueChanged.RemoveAllListeners();
            StarUpToggle_Toggle.onValueChanged.RemoveAllListeners();

            GameDocument.Instance.ArtifactManager.UpdateArtifactPropertiesCache();
        }
        ArtifactObject CurrentSelect
        {
            get
            {
                if (MapArtifactId > 0)
                {
                    return GameDocument.Instance.ArtifactManager.GetArtifactMapObject(MapArtifactId);
                }
                return ArtifactItemBar_ArtifactView_ArtifactItemBar.CurrentSelect;
            }
        }
        /// <summary>
        /// 根据是否是图鉴设置为图鉴还是正常ui
        /// </summary>
        void SetMapMode()
        {
            SetMap(IsMap);
        }
        private void UpdateTotalView()
        {
            ArtifactObject artifactObj = CurrentSelect;
            if (EnhanceToggle_Toggle.isOn && artifactObj.IsLocked)
            {
                EnhanceToggle_Toggle.group.NotifyToggleOn(StarUpToggle_Toggle);
            }
            ArtifactTotalView.SetData(CurrentSelect);
            comRedPoint_enhance.SetPoint(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, artifactObj.Id.ToString());
            comRedPoint_star.SetPoint(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, artifactObj.Id.ToString());
            Page_Enhance.gameObject.SetActiveEx(EnhanceToggle_Toggle.isOn);
            if (EnhanceToggle_Toggle.isOn)
                Page_Enhance.SetData(CurrentSelect);
            Page_UpStar.gameObject.SetActiveEx(StarUpToggle_Toggle.isOn);
            if (StarUpToggle_Toggle.isOn)
                Page_UpStar.SetData(CurrentSelect);

            if (IsMap)
            {
                starCurrencyBar.Hide();
            }
            else
            {
                var starCost = ArtifactObject.GetStarUpCost(CurrentSelect);
                if (starCost != null)
                {
                    starCurrencyBar.gameObject.SetActiveEx(true);
                    starCurrencyBar.SetType(MoneyType.Item, null, starCost.Id);
                }
                else
                {
                    starCurrencyBar.gameObject.SetActiveEx(false);
                }
            }
        }

        public ArtifactView SetPage(ArtifactObject selectArt, PageTypeEnum pageType)
        {
            ArtifactItemBar_ArtifactView_ArtifactItemBar.CurrentSelect = selectArt;
            switch (pageType)
            {
                case PageTypeEnum.Enhance:
                    EnhanceToggle_Toggle.isOn = true; break;
                case PageTypeEnum.StarUp:
                    StarUpToggle_Toggle.isOn = true; break;
            }

            return this;
        }

        public enum PageTypeEnum
        {
            StarUp, Enhance
        }

        public static void ShowArtifactMap(int artifactId)
        {
            MapArtifactId = artifactId;
            GameDocument.Instance.UIManager.ShowUI<ArtifactView>();
        }

        public void SetMap(bool isMap)
        {
            if (isMap)
            {
                ArtifactItemBar_ArtifactView_ArtifactItemBar.Hide();
                comRedPoint_enhance.gameObject.SetActive(false);
                comRedPoint_star.gameObject.SetActive(false);
                diamondCurrencyBar.Hide();
            }
            else
            {
                ArtifactItemBar_ArtifactView_ArtifactItemBar.Show();
                comRedPoint_enhance.gameObject.SetActive(true);
                comRedPoint_star.gameObject.SetActive(true);
                diamondCurrencyBar.Show();
            }
            foreach (var control in mapControlList)
            {
                //control.SetMap(isMap);//都显示出来
            }
        }
    }
}
