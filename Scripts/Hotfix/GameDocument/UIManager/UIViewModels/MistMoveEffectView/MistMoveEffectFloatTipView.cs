using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("MistMoveEffectFloatTipView", EnumUIType.Window)]
    public partial class MistMoveEffectFloatTipView : UIViewModelBase
    {
        private MistMoveEffectManager manager;
        public override bool Topmonst => true;
        //取消弹出关闭的动画，警惕5倍坐标陷阱
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.MistMoveEffectManager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="screenPos">（鼠标）点击时的坐标</param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="id"></param>
        public static void PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            Vector2 newAligment = FloatTipView.AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<MistMoveEffectFloatTipView>().PopTip(screenPos, newAligment, offset, id);
        }

        private void PopTip(Vector3 screenPos, Vector2 aligment, Vector2 offset, int id)
        {
            this.SetData(id);
            RectTransform contentRect = node_Image.gameObject.transform as RectTransform;
            Vector3 pointerPos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);
            Vector2 pivot = new Vector2(1 - aligment.x, 1 - aligment.y);
            contentRect.pivot = pivot;
            contentRect.position = pointerPos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
        }

        private void SetData(int id)
        {
            var config = this.manager.GetEffectById(id);
            if (config == null)
                return;

            this.MistMoveEffectMark.SetData(config);
            this.TitleName.text = GameDocument.Instance.StrLib[config.name];
            this.content.text = GameDocument.Instance.StrLib[config.description];

            this.propertys_UIControlPool.UpdateList<List<int>, PropertyItem>(config.showadditionamount);
        }

    }
}
