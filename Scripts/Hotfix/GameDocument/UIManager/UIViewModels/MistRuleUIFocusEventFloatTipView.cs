using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MistRuleUIFocusEventFloatTipView", EnumUIType.Window)]
    public partial class MistRuleUIFocusEventFloatTipView : UIViewModelBase,IUIUpdator
    {
        private int popupFrame;
        public override bool Topmonst => true;
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
            Node.gameObject.SetActive(false);
            Mask.EnableRaycast = false;
            Mask.Visible = false;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public static void PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<MistRuleUIFocusEventFloatTipView>().PopTip(screenPos, pivot, offset);
        }
        private void SetData()
        {
            Node.gameObject.SetActive(true);
        }
        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0)|| Input.GetMouseButtonDown(0))
                {
                    Node.gameObject.SetActive(false);
                }
            }
        }
        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset)
        {
            var contentRect = Node.gameObject.transform as RectTransform;
            popupFrame = Time.frameCount;
            SetData();
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);
            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
        }
    }
}
