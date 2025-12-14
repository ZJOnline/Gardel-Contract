using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BoxCounterPanel : UIControllerBase,IMistRuleUI
    {
        [UIFieldInit("boxItemTemplate")]
        public GameObject boxItemTemplate;
        [UIFieldInit("titleGo")]
        public GameObject titleGo;

        private List<MistRuleUI_BoxCounter> m_runtimeItems = new List<MistRuleUI_BoxCounter>();

        protected override void OnAwake()
        {
            boxItemTemplate.SetActiveEx(false);
        }

        public void Refresh()
        {
            foreach (var boxItem in m_runtimeItems)
                boxItem.gameObject.SetActiveEx(false);

            var mapConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistWorldMapConfig>()["mapid"][GameDocument.Instance.MistBattleManager.MapId];
            for (int i = 0; i < mapConf.boxlootlist.Count; i++)
            {
                if (m_runtimeItems.Count <= i)
                {
                    var go = GameObject.Instantiate(boxItemTemplate, boxItemTemplate.transform.parent);
                    var itemUI = AddMissingController<MistRuleUI_BoxCounter>(go);
                    m_runtimeItems.Add(itemUI);
                }

                m_runtimeItems[i].SetBoxId(mapConf.boxlootlist[i]);
                m_runtimeItems[i].gameObject.SetActiveEx(true);
            }
            titleGo.gameObject.SetActiveEx(mapConf.boxlootlist.Count > 0);
        }
    }
}
