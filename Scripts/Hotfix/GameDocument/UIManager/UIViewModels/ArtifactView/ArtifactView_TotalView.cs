using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class ArtifactView_TotalView : UIControllerBase,IMapModeView
    {
        [UIFieldInit("StarNode")]
        public ArtifactView_StarBar StarBar;
        [UIFieldInit("ArtifactBigPrefabRoot")]
        public RectTransform ArtPrefabRoot;
        [UIFieldInit("Btn_ToSkillEquip")]
        public Button Btn_ToSkillEquip;
        [UIFieldInit("StarUpEffect")]
        public GameObject StarUpEffectNode;


        UIEffectObject m_artEffect;

        public ArtifactObject DataContext { get; private set; }

        protected override void OnAwake()
        {
            Btn_ToSkillEquip.onClick.Add(OnJumpToSkillView);
        }

        private void OnJumpToSkillView()
        {
            var hostView = GameDocument.Instance.UIManager.GetUIViewModel<ArtifactView>();
            if (hostView == null)
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(hostView.BattleSubType, TeamTypeEnum.TteCommon);
            }
            else if (hostView.TeamType == TeamTypeEnum.TtePatrol)
            {
                GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(hostView.BattleSubType);
            }
            else
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(hostView.BattleSubType, hostView.TeamType);
        }

        public void SetData(ArtifactObject currentSelect)
        {
            if (DataContext != currentSelect)
            {
                if (m_artEffect != null)
                {
                    ReleaseUIEffect(m_artEffect);
                }
                if (!string.IsNullOrEmpty(currentSelect.Conf.artprefabname))
                    m_artEffect = CreateUIEffect(currentSelect.Conf.artprefabname, ArtPrefabRoot);
            }

            DataContext = currentSelect;
            StarBar.SetStar(currentSelect.StarLevel, currentSelect.MaxStarLevel - 1);
        }

        protected override void OnShow()
        {
            StarUpEffectNode.gameObject.SetActiveEx(false);

            EventManager.Regist(HotfixEventId.OnArtifactStarLevelChanged, OnStarLevelChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnArtifactStarLevelChanged, OnStarLevelChanged);
            if (m_artEffect != null)
            {
                ReleaseUIEffect(m_artEffect);
                m_artEffect = null;
            }
            DataContext = null;
        }

        public async void PlayStarUpEffect()
        {
            StarUpEffectNode.gameObject.SetActiveEx(true);
            AudioManager.PlaySound(42);
            await 1f;
            if (StarUpEffectNode.gameObject != null)
                StarUpEffectNode.gameObject.SetActiveEx(false);
        }

        private void OnStarLevelChanged(object obj_artifact)
        {
            if (obj_artifact == DataContext)
            {
                SetData(DataContext);

            }
        }
        public void SetMap(bool isMap)
        {
            Btn_ToSkillEquip.gameObject.SetActive(!isMap);
        }
    }
}
