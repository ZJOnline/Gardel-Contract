using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ArtifactView_BarItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("UnSelectNode")]
        public GameObject UnSelectNode;
        [UIFieldInit("UnSelectNode_Icon")]
        public Image UnSelectNodeIcon;
        [UIFieldInit("SelectNode")]
        public GameObject SelectNode;
        [UIFieldInit("Icon")]
        public Image SelectNodeIcon;
        [UIFieldInit("ArtifactName")]
        public Text ArtifactName;
        [UIFieldInit("LockedFlag")]
        public GameObject LockedFlag;
        [UIFieldInit("ClickBtn")]
        public Button ClickBtn;
        [UIFieldInit("comRedPoint_enhance")]
        public RedPoint RP_Enhance;
        [UIFieldInit("comRedPoint_star")]
        public RedPoint RP_Star;

        public ArtifactView_ArtifactItemBar Host { get; private set; }
        public ArtifactObject DataContext { get; private set; }


        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.ArtifactViewSelectArtifactIdTwo };

        public IPointerClickHandler InterableUI => ClickBtn;

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClickItem);
        }

        public void SetData(ArtifactObject dataContext, ArtifactView_ArtifactItemBar host)
        {
            DataContext = dataContext;
            Host = host;
            host.OnArtifactObjectSelected += UpdateSelectState;

            UnSelectNodeIcon.SetSprite(DataContext.Conf.iconres_unselected);
            SelectNodeIcon.SetSprite(DataContext.Conf.iconres_selected);
            ArtifactName.text = GameDocument.Instance.StrLib[DataContext.Conf.name];

            UpdateUI();
            RP_Enhance.SetPoint(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, DataContext.Id.ToString());
            RP_Star.SetPoint(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, DataContext.Id.ToString());
        }

        protected override void OnShow()
        {
            UpdateUI();

            EventManager.Regist(HotfixEventId.OnArtifactStarLevelChanged, OnStarLevelChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnArtifactStarLevelChanged, OnStarLevelChanged);
        }

        private void OnStarLevelChanged(object obj_artifact)
        {
            if (obj_artifact == DataContext)
            {
                UpdateLockedState();
            }
        }

        private void OnClickItem()
        {
            if (DataContext == null || Host == null) return;
            Host.CurrentSelect = DataContext;
        }

        private void UpdateUI()
        {
            if (DataContext == null) return;

            UpdateSelectState();
            UpdateLockedState();
        }

        private void UpdateLockedState()
        {
            LockedFlag.SetActiveEx(DataContext.IsLocked);
        }

        private void UpdateSelectState()
        {
            SelectNode.gameObject.SetActiveEx(Host.CurrentSelect == DataContext);
            UnSelectNode.gameObject.SetActiveEx(Host.CurrentSelect != DataContext);
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (CanHeedtype.Contains(heedCallType))
            {
                return DataContext.Id == 2;
            }
            return false;
        }
    }
}
