using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MainLinePlotTaskViewPlotReviewItem : UIControllerBase,ILoopListResizableItem<string>
    {

        [UIFieldInit("Item")]
        public RectTransform ItemRect;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("Image")]
        public CImage Image;
        [UIFieldInit("Node")]
        public UnityEngine.UI.VerticalLayoutGroup Node_VerticalLayoutGroup;
        [UIFieldInit("Node")]
        public UnityEngine.UI.ContentSizeFitter Node_ContentSizeFitter;

        public event Action OnSizeChanged;

        public void SetData(string data)
        {
            var isImage = data.EndsWith(".png");
            Image.gameObject.SetActive(isImage);
            Text.gameObject.SetActive(!isImage);
            if (isImage)
            {
                data= data.Replace(".png",string.Empty);
                Image.SetSprite(data);
            }
            else
            {
                Text.text = data;
            }
            Canvas.ForceUpdateCanvases();
            var rect = (Node_VerticalLayoutGroup.transform as RectTransform);
            ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rect.rect.height);
            OnSizeChanged?.Invoke();
        }
        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {

        }
    }
}
