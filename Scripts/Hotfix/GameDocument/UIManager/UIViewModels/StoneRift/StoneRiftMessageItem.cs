using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class StoneRiftMessageItem : UIControllerBase, ILoopListResizableItem<StoneRiftMsg>
    {
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("TextMsg")]
        public GameClass.UI.LocalizationTextEx TextMsg;
        [UIFieldInit("MsgParent")]
        public UnityEngine.UI.HorizontalLayoutGroup MsgParent_HorizontalLayoutGroup;
        [UIFieldInit("MsgParent")]
        public UnityEngine.UI.ContentSizeFitter MsgParent_ContentSizeFitter;

        public event Action OnSizeChanged;

        RectTransform mRect;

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
            TextTime.text = dt.ToString("yyyy/MM/dd  HH:mm:ss");
            TextName.text = data.PlayerName;
            TextMsg.text = data.Msg;
            Canvas.ForceUpdateCanvases();
            RectTransform msgrect = MsgParent_HorizontalLayoutGroup.gameObject.transform as RectTransform;
            float height = Mathf.Max(100, Mathf.Abs(msgrect.anchoredPosition.y) + msgrect.rect.height + 15);
            mRect.sizeDelta = new Vector2(mRect.sizeDelta.x, height);
            OnSizeChanged?.Invoke();
        }
    }
}
