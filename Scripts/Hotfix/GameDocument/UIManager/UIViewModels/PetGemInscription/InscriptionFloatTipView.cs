using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("InscriptionFloatTipView", EnumUIType.Window)]
    public partial class InscriptionFloatTipView : UIViewModelBase, IUIUpdator
    {
        private int popupFrame;
        public override bool Topmonst => true;
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
            Mask.Visible = false;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public static InscriptionFloatTipView PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            var view= GameDocument.Instance.UIManager.ShowUI<InscriptionFloatTipView>();
            view.PopTip(screenPos, pivot, offset, id);
            return view;
        }
        private void SetData(int id)
        {
            var cfg = GameDocument.Instance.PetGemInscriptionManager.FindPetGemInscriptionCfgById(id);
            TitleTxt.text = GameDocument.Instance.StrLib[cfg.name];
            baseProperty_UIControlPool.gameObject.SetActive(cfg.property.Count > 0);
            baseProperty_UIControlPool.UpdateList<List<int>, PropertyItem>(cfg.property);
            for (int i = 0; i < propertyItem_InscriptionFloatTipViewItem.Count; i++)
            {
                propertyItem_InscriptionFloatTipViewItem[i].gameObject.SetActive(i < cfg.buffdata.Count);
                if (i<cfg.buffdata.Count)
                {
                    propertyItem_InscriptionFloatTipViewItem[i].setData(cfg.buffdata[i]);
                }
            }
        }

        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, int tipId)
        {
            var contentRect = Node.gameObject.transform as RectTransform;
            SetData(tipId);
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);
            popupFrame = Time.frameCount;
            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
        }

        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    Hide();
                }
            }
        }
    }
}
