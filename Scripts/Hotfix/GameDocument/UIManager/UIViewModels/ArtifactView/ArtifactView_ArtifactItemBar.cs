using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using Google.ProtobufIM.WellKnownTypes;

namespace ETHotfix
{
    public class ArtifactView_ArtifactItemBar : UIControllerBase
    {
        [UIFieldInit("ArtifactItemTemplate")]
        public GameObject ArtifactItemTemplate;

        private ArtifactObject m_currentSelect;
        public ArtifactObject CurrentSelect
        {
            get => m_currentSelect;
            set
            {
                if (m_currentSelect == value) return;

                m_currentSelect = value;
                OnArtifactObjectSelected?.Invoke();
            }
        }

        public event Action OnArtifactObjectSelected;

        protected override void OnAwake()
        {
            ArtifactItemTemplate.SetActiveEx(false);
        }

        public void InitArtifactIcon()
        {
            //默认选中第一个神器
            var artifactList = GameDocument.Instance.ArtifactManager.GetAllArtifact();
            CurrentSelect = artifactList[0];
            foreach (var artifact in artifactList)
            {
                var go = GameObject.Instantiate(ArtifactItemTemplate, ArtifactItemTemplate.transform.parent);
                AddMissingController<ArtifactView_BarItem>(go).SetData(artifact, this);
                go.SetActive(true);
            }
        }
    }
}
