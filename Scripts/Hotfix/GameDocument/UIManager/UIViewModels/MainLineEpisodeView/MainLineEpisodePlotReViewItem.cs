using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MainLineEpisodePlotReViewItem : UIControllerBase, ILoopListResizableItem<EpisodePlotReviewData>
    {
        [UIFieldInit("Item")]
        public RectTransform ItemRect;
        [UIFieldInit("Node")]
        public UnityEngine.UI.VerticalLayoutGroup Node_VerticalLayoutGroup;
        [UIFieldInit("Node")]
        public UnityEngine.UI.ContentSizeFitter Node_ContentSizeFitter;
        [UIFieldInit("Node")]
        public ETHotfix.UIControlPool Node_UIControlPool;
        [UIFieldInit("OneText")]
        public UnityEngine.UI.Text OneText_Text;
        [UIFieldInit("OneText")]
        public UnityEngine.UI.ContentSizeFitter OneText_ContentSizeFitter;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public UnityEngine.UI.LayoutElement Name_LayoutElement;

        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;

        public event Action OnSizeChanged;

        public void SetData(EpisodePlotReviewData data)
        {
           var config= GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodePlotReviewId(data.Plot);
            OneText_Text.gameObject.SetActive(config.sayname == 0);
            Node_UIControlPool.gameObject.SetActive(config.sayname != 0);
            Text.text = config.descid.ToString();

            if (config.sayname==0)
            {
                OneText_Text.text = GameDocument.Instance.StrLib[config.descid];
            }
            if (config.sayname != 0)
            {
                Name_Text.text = GameDocument.Instance.StrLib[config.sayname].Replace("#PlayerName", GameDocument.Instance.PlayerManager.PlayerName);

                if (config.branchlist.Count>0)
                {
                    Node_UIControlPool.UpdateList<int, MainLineEpisodePlotReViewPoolItem>(config.branchlist, (item) =>
                      {
                          item.SetTextColor(data.EpisodeInfo);
                      });
                }
                else 
                {
                    Node_UIControlPool.UpdateList<int, MainLineEpisodePlotReViewPoolItem>(new List<int> { config.id }, (item) =>
                    {
                        item.SetTextColor(data.EpisodeInfo);
                    });
                }
            }
            var rect = config.sayname != 0?(Node_VerticalLayoutGroup.transform as RectTransform):(OneText_Text.rectTransform);
            Canvas.ForceUpdateCanvases();
            var height = 40.0f;
            if (config.sayname != 0)
            {
                height = rect.rect.height + 10;
            }
            else if (config.sayname == 0 && OneText_Text.rectTransform.rect.height > height)
            {
                height = OneText_Text.rectTransform.rect.height + 10f;
            }
            //var height= config.sayname != 0?rect.rect.height+10: oneHeight;
            if (config.sayname == 0 && config.descid== 81111111)
            {
                height = 0;
            }
            ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            OnSizeChanged?.Invoke();
        }
    }
}
