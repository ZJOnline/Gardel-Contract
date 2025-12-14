using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class SRV_MessageItem : UIControllerBase, ILoopListLoadingSupportUI<StoneRiftMsg>
    {
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("TextMsg")]
        public GameClass.UI.LocalizationTextEx TextMsg;

        RectTransform mRect;

        public event Action OnSizeChanged;

        private SRV_MessageInfo parent;

        protected override void OnAwake()
        {
            mRect = gameObject.transform as RectTransform;
        }

        protected override void OnShow()
        {
        }

        public void SetData(StoneRiftMsg data)
        {
            DateTime dt = CommonTools.TimestampToDateTime(data.Time);
            TextTime.text = dt.ToString("yyyy/MM/dd");
            TextMsg.text = data.Msg;
            Canvas.ForceUpdateCanvases();
            float mheight = Mathf.Max(34, TextMsg.rectTransform.rect.height + 10);
            mRect.sizeDelta = new Vector2(mRect.sizeDelta.x, mheight);
            OnSizeChanged?.Invoke();
        }

        public void SetParent(SRV_MessageInfo _parent)
        {
            parent = _parent;
        }

        public void IsLoadingProxy(bool isLoadingProxy)
        {
            Debug.Log("IsLoadingProxy " + isLoadingProxy);
        }

        public async void OnLoading(Action loadCallback)
        {
            Debug.Log("OnLoading " + loadCallback);
            if(parent != null)
            {
                parent.LoadMore();
            }
        }
    }
}
