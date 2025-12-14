using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public class ChatBubbleItem : UIControllerBase
    {
        [UIFieldInit("ImageBg")]
        public CImage ImageBg_Image;
        [UIFieldInit("ImageBg")]
        public UnityEngine.UI.LayoutElement ImageBg_LayoutElement;
        [UIFieldInit("TextChat")]
        public GameClass.UI.LocalizationTextEx TextChat;

        const float offsetBg = 95f; //聊天气泡尖超出的长度(改成高度)

        private RectTransform mRect;
        private RectTransform mTarget;
        private Timer durationTimer;
        private int delayCloseTime;

        public Vector3 CurAnchorPos { get; private set; }

        protected override void OnAwake()
        {
            mRect = gameObject.transform as RectTransform;
        }

        protected override void OnShow()
        {
            AddDelayCloseTimer();
        }

        protected override void OnHide()
        {
            durationTimer = null;
        }

        private void AddDelayCloseTimer()
        {
            if (delayCloseTime > 0 && UIState == EnumViewState.Shown)
            {
                durationTimer?.TryKill();
                durationTimer = Timer_DelayAction(delayCloseTime, Hide);
                delayCloseTime = -1;
            }            
        }
        public void ShowChatBubble(RectTransform target, string text, int duration)
        {
            Show();
            delayCloseTime = duration;
            mTarget = target;
            if(text.Length > 15)
            {
                text = text.Substring(0, 15) + "...";
            }
            TextChat.text = text;
            // gameObject.transform.position = mTarget.gameObject.transform.position;
            SetLayout_Center();
            //设置左右
            //if (target.anchoredPosition.x < 0)
            //{
            //    SetLayout_Right();
            //}
            //else
            //{
            //    SetLayout_Left();
            //}
            CurAnchorPos = mTarget.transform.parent.parent.InverseTransformPoint(mRect.position);
            AddDelayCloseTimer();
        }

        private void SetLayout_Center()
        {
            mRect.pivot = new Vector2(0.5f, 0.5f);
            ImageBg_Image.rectTransform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));
            ImageBg_Image.rectTransform.offsetMax = new Vector2(5, 5);
            ImageBg_Image.rectTransform.offsetMin = new Vector2(-5, -15);
            Vector2 pos = new Vector2(0, offsetBg);
            mRect.anchoredPosition = pos;
        }

        private void SetLayout_Left()
        {
            mRect.pivot = new Vector2(1, 0);
            ImageBg_Image.rectTransform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));
            ImageBg_Image.rectTransform.offsetMax = new Vector2(50, 10);
            ImageBg_Image.rectTransform.offsetMin = new Vector2(-30, -10);
            Vector2 pos = new Vector2(-(mTarget.rect.width / 2 + offsetBg), mTarget.rect.height / 2);
            mRect.anchoredPosition = pos;

            // gameObject.transform.localPosition -= new Vector3(pos.x, pos.y);
        }

        private void SetLayout_Right()
        {
            mRect.pivot = new Vector2(0, 0);
            ImageBg_Image.rectTransform.localRotation = Quaternion.Euler(new Vector3(0, 180, 0));
            ImageBg_Image.rectTransform.offsetMax = new Vector2(30, 10);
            ImageBg_Image.rectTransform.offsetMin = new Vector2(-50, -10);
            Vector2 pos = new Vector2(mTarget.rect.width / 2 + offsetBg, mTarget.rect.height / 2);
            mRect.anchoredPosition = pos;
            // gameObject.transform.localPosition -= new Vector3(pos.x, pos.y);
        }
    }
}
