using ETHotfix;
using ETHotfix.GameManager;
using ETModel;
using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarItemTip_MergeStuffItemComboPanel : UIControllerBase
    {
        [UIFieldInit("MergeDetailItemTemplate")]
        public TheWarItemTip_MergeStuffItemCombo ItemUITemplate;

        List<TheWarItemTip_MergeStuffItemCombo> m_runtimeItemUIList = new List<TheWarItemTip_MergeStuffItemCombo>();

        protected override void OnAwake()
        {
            ItemUITemplate.gameObject.SetActiveEx(false);
        }

        public void SetData(List<TheWarItem.MergeStuffForUI> stuffList)
        {
            foreach (var itemUI in m_runtimeItemUIList) itemUI.gameObject.SetActiveEx(false);
            if (stuffList.Count <= 1)
            {
                Hide();
                return;
            }

            for (int i = 0; i < stuffList.Count - 1; i++)
            {
                var left = stuffList[i];
                var right = stuffList[i + 1];

                TheWarItemTip_MergeStuffItemCombo itemUI = null;
                if (m_runtimeItemUIList.Count <= i)
                {
                    var go = GameObject.Instantiate(ItemUITemplate.gameObject, ItemUITemplate.gameObject.transform.parent);
                    itemUI = AddMissingController<TheWarItemTip_MergeStuffItemCombo>(go);
                    m_runtimeItemUIList.Add(itemUI);
                }
                else
                    itemUI = m_runtimeItemUIList[i];

                itemUI.gameObject.SetActiveEx(true);
                //right.NeedCount *= left.GetLackCount();
                itemUI.SetData(left, right);
            }

            //不超出屏幕
            Canvas.ForceUpdateCanvases();
            var gap = Screen.height / 2 - (gameObject.transform as RectTransform).rect.height;
            var pos = (gameObject.transform as RectTransform).anchoredPosition;
            pos.y = gap < 0 ? gap : 0;
            (gameObject.transform as RectTransform).anchoredPosition = pos;
        }
    }
}
