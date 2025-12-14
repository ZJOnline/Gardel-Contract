using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MainLineViewPlotItem : UIControllerBase, ILoopListResizableItem<string>
    {
        public event Action OnSizeChanged;

        [UIFieldInit("PlotText")]
        public LinkImageText text;
        [UIFieldInit("PlotTextGo")]
        public RectTransform PlotTextGo;
        public void SetData(string data)
        {
            text.text = data;
            Canvas.ForceUpdateCanvases();
            PlotTextGo.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight+10);
            OnSizeChanged?.Invoke();
        }
    }


}
