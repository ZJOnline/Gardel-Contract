using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    public class UGUIListView : ListView
    {
        public RectTransform Mask;
        protected override Rect GetClipRect()
        {
            return Mask.rect;
        }
    }
}