using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GPCommon
{
    public class BaseListViewItem : MonoBehaviour, IDragHandler
    {

        public ListView mListView;
        public int LineCount;
        public int ItemWidth;
        public int ItemHeight;
        public bool drag = true;

        public virtual void SetData(object data, ListView listView)
        {
            this.mListView = listView;
            return;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!drag) return;

            //var deltaY = (delta.y / Screen.height) * RootActiveHeight;
            var delta = eventData.delta.y > 0 ? eventData.delta.magnitude : eventData.delta.magnitude * -1;
            if (mListView != null) mListView.OnScroll(delta * 0.8f);
        }
    }
}
