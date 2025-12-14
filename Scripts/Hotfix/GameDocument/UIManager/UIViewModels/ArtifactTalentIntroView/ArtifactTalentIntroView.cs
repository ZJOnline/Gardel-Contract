using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ArtifactTalentIntroView", EnumUIType.Window)]
    public partial class ArtifactTalentIntroView : UIViewModelBase
    {
        private List<ArtifactTalentItem> m_runtimeItemUI = new List<ArtifactTalentItem>();

        protected override void OnAwake()
        {
            TalentItemTemplate.gameObject.SetActiveEx(false);
        }

        public void SetData(ArtifactObject dataContext)
        {
            TitleTxt_Text.text = string.Format(GameDocument.Instance.StrLib[3546], dataContext.EnhanceLevel);

            foreach (var itemUI in m_runtimeItemUI)
                itemUI.gameObject.SetActiveEx(false);

            var talentList = dataContext.GetAllTalents();
            for (int i = 0; i < talentList.Count; i++)
            {
                if (m_runtimeItemUI.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(TalentItemTemplate.gameObject, TalentItemTemplate.transform.parent);
                    var itemUI = AddMissingController<ArtifactTalentItem>(go);
                    m_runtimeItemUI.Add(itemUI);
                }

                m_runtimeItemUI[i].gameObject.SetActiveEx(true);
                m_runtimeItemUI[i].SetData(talentList[i]);
            }
        }
    }
}
