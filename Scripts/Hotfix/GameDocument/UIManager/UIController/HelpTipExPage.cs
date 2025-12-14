using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System.Collections.Generic;
using GPCommon;
namespace ETHotfix
{
    public class HelpTipExPage : UIControllerBase, ILoopListItem<List<int>>
    {
        private List<int> pageData;
        private List<HelpTipExContent> controllerCache = new List<HelpTipExContent>();

        public void SetData(List<int> data)
        {
            this.pageData = data;
            this.controllerCache.ForEach(ctr => ctr.gameObject.SetActiveEx(false));

            for (int i = 0; i < data.Count; i++)
            {
                int cacheCount = this.controllerCache.Count;
                HelpTipExContent controller;
                if(cacheCount - 1 < i)
                {
                    //若缓存中所存ctr比需求少，则创建新的
                    controller = this.CreateChildController<HelpTipExContent>(AssetList.HelpTipExContent, this.gameObject.transform);
                    this.controllerCache.Add(controller);
                    controller.ResizeWidth(this.gameObject.GetComponent<RectTransform>().rect.width);
                }
                else
                {
                    controller = this.controllerCache[i];
                }
                controller.gameObject.SetActiveEx(true);
                controller.SetData(data[i]);
            }
        }

    }
}
