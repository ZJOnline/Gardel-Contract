using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class LimitLessAchiView_PageContent : UIControllerBase
    {
        [UIFieldInit("ArtifactPrefabNode")]
        public Transform ArtifactPrefabNode;
        [UIFieldInit("LayerNum")]
        public Text LayerNum;
        [UIFieldInit("ArtifactNameTxt")]
        public Text ArtifactNameTxt;
        [UIFieldInit("LayerBar")]
        public LimitLessAchiView_LayerBar LayerBar;
        [UIFieldInit("KLayerReward")]
        public LimitLessAchiView_KlayerReward KLayerReward;

        public LLA_StepData DataContext { get; private set; }

        private UIEffectObject m_artifactEffectGo;

        public void SetData(LLA_StepData dataContext)
        {
            DataContext = dataContext;

            UpdateUI();
        }

        private void UpdateUI()
        {
            if(m_artifactEffectGo!=null)
            {
                ReleaseUIEffect(m_artifactEffectGo);
                m_artifactEffectGo = null;
            }

            var finalNode = DataContext.FinalNode;
            var conf=GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ArtifactConfig>()["key"][finalNode.ArtifactId];
            if (conf!=null)
            {
                m_artifactEffectGo = CreateUIEffect(conf.artprefabname, ArtifactPrefabNode);
                ArtifactNameTxt.text = GameDocument.Instance.StrLib[conf.name];
            }
            LayerNum.text = string.Format(GameDocument.Instance.StrLib[3620], finalNode.LayerCount);
            LayerBar.SetData(DataContext.StepNodeList);
            KLayerReward.SetData(finalNode);
        }
    }
}
