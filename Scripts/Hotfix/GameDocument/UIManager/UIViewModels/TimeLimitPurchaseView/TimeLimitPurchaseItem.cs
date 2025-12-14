using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class TimeLimitPurchaseItem : UIControllerBase, ILoopListItem<DirectPurchaseGiftInfo>
    {
        [UIFieldInit("Name1")]
        public UnityEngine.UI.Text Name1;
        [UIFieldInit("Name2")]
        public UnityEngine.UI.Text Name2;
        [UIFieldInit("Select")]
        public UnityEngine.UI.Image Select;
        [UIFieldInit("Item")]
        public UnityEngine.UI.Button Item_Button;
        [UIFieldInit("Item")]
        public SimpleRaycast Item_SimpleRaycast;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;


        public Action<TimeLimitPurchaseItem> clickAction;

        public DirectPurchaseGiftInfo curPurchaseGiftInfo;
        public void SetData(DirectPurchaseGiftInfo data)
        {
            comRedPoint.SetPoint(RedTreeNodeName.DIRECTPURCHASEGIFTITEM_LEAF, data.Idx.ToString());
            curPurchaseGiftInfo = data;
            Name1.text = data.Name;
            Name2.text = data.Name;
        }

        protected override void OnAwake()
        {
            Item_Button.onClick.Add(() =>
            {
                clickAction?.Invoke(this);
            });

            var view = GameDocument.Instance.UIManager.GetUIViewModel<TimeLimitPurchaseView>();
            if (view != null)
            {
                view.OnSelectItemChanged += OnRefreshSelection;
            }
        }

        public void OnRefreshSelection(DirectPurchaseGiftInfo directPurchaseGiftInfo)
        {
            if (directPurchaseGiftInfo != null)
            {
                Select.gameObject.SetActive(directPurchaseGiftInfo.Idx == curPurchaseGiftInfo.Idx);
            }

        }
    }
}
