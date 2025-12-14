using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MainTaskChapterDescItem : UIControllerBase, ILoopListResizableItem<ChapterDesc>
    {
        [UIFieldInit("Item")]
        public RectTransform ItemRect;
        [UIFieldInit("TitleText")]
        public Text titleText;
        [UIFieldInit("ContentText")]
        public Text ContentText;
        public event Action OnSizeChanged;
        public void SetData(ChapterDesc data)
        {
            titleText.gameObject.SetActive(data.isTitle);
            ContentText.gameObject.SetActive(!data.isTitle);
            if (data.isTitle)
            {
                titleText.text = data.content;
                ContentText.text = string.Empty;
            }
            else
            {
                if (data.isEnd)
                {
                    //ContentText.text = data.content;
                    ContentText.text = data.content + GameDocument.Instance.StrLib[68];
                }
                else
                {
                    ContentText.text = data.content;
                }
            }
            Canvas.ForceUpdateCanvases();
            if (data.isTitle)
            {
                ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,30f);
            }
            else
            {
                var rect = ContentText.transform as RectTransform;
                ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rect.rect.height+2);
            }
            OnSizeChanged?.Invoke();
        }
    }

}

