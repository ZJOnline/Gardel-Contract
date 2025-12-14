using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    public class JobTilePreview_RewardItem : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("JobtileName")]
        public Text JobtileName;
        [UIFieldInit("CommItemTemplate")]
        public GameObject CommItemTemplate;

        private List<CommItem> m_runtimeCommItems = new List<CommItem>();

        protected override void OnAwake()
        {
            CommItemTemplate.gameObject.SetActive(false);
        }

        public void SetData(int data)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>()["id"][data];
            JobtileName.text = GameDocument.Instance.StrLib[conf.jobtilename];
            var rewards = GameDocument.Instance.TheWarManager.JobTilesRewards[data];
            foreach (var item in m_runtimeCommItems)
                item.gameObject.SetActive(false);

            for (int i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                if (m_runtimeCommItems.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(CommItemTemplate, CommItemTemplate.transform.parent);
                    var itemUI = AddMissingController<CommItem>(go);
                    m_runtimeCommItems.Add(itemUI);
                }

                m_runtimeCommItems[i].gameObject.SetActiveEx(true);
                m_runtimeCommItems[i].SetData(reward);
            }
        }
    }
}
