using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ArtifactView_StarBar : UIControllerBase
    {
        [UIFieldInit("starItemTemplate")]
        public Image StarItemTemplate;

        private List<Image> m_runtimeStarItem = new List<Image>();

        protected override void OnAwake()
        {
            StarItemTemplate.gameObject.SetActiveEx(false);
        }

        public void SetStar(int starLv, int maxLv)
        {
            foreach (var starItem in m_runtimeStarItem)
            {
                starItem.gameObject.SetActiveEx(false);
            }

            for (int i = 0; i < maxLv; i++)
            {
                if (m_runtimeStarItem.Count - 1 < i)
                {
                    var starItem = GameObject.Instantiate(StarItemTemplate, StarItemTemplate.transform.parent).GetComponent<Image>();
                    m_runtimeStarItem.Add(starItem);
                }

                m_runtimeStarItem[i].gameObject.SetActiveEx(true);
                if (i <= starLv - 1)
                {
                    m_runtimeStarItem[i].Recovery();
                }
                else
                {
                    m_runtimeStarItem[i].SetUIGray();
                }
            }
        }
    }
}
