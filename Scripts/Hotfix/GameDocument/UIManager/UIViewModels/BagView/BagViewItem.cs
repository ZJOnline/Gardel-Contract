using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using UnityEngine.EventSystems;
using ETHotfix.UI;

namespace ETHotfix
{
    public class BagViewItem : UIControllerBase, ILoopListItem<BagItem>, IHeedCallUI
    {
        [UIFieldInit("comRedPoint")]
        public RedPoint redPoint;
        [UIFieldInit("Select")]
        public Image SelectBg;

        [UIFieldInit("CommItem")]
        public CommItem commItem;

        [UIFieldInit("selectButton")]
        public ButtonEx Itembtn;

        public Action<BagViewItem> OnClickItem;

        public BagItem bagItem;


        protected override void OnAwake()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<BagView>();
            if (view != null)
            {
                view.OnSelectItemChanged += OnRefreshSelection;
            }
            Itembtn.onClick.Add(() => { OnClickItem?.Invoke(this); });
            //Itembg.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClick);
        }

        public void SetData(BagItem data)
        {
            bagItem = data;
            if (data != null)
            {
                redPoint.SetPoint(RedTreeNodeName.NEWCHEST_LEAF, data.ConfigItem.id.ToString());
                bagItem = data;
                commItem.gameObject.SetActive(true);
                commItem.SetData(new RewardView( Proto.RewardTypeEnum.RteItem, bagItem.ConfigItem.id,bagItem.Num));
                SelectBg.gameObject.SetActive(false);
            }
            else
            {
                commItem.gameObject.SetActive(false);
                SelectBg.gameObject.SetActive(false);
                redPoint.Rest();
            }
        }

        public void OnRefreshSelection(BagItem data)
        {
            if (bagItem != null)
            {
                var shouldSelect = bagItem == data;
                SelectBg.gameObject.SetActive(shouldSelect);
            }
        }


        private void OnClick(BaseEventData obj)
        {
            OnClickItem?.Invoke(this);
        }
        public void Select(BagItem item)
        {
            if (bagItem != null)
            {
                var shouldSelect = bagItem == item;
                SelectBg.gameObject.SetActive(shouldSelect);

                if (shouldSelect)
                {
                    OnClickItem?.Invoke(this);
                }
            }
        }
        protected override void OnDispose()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<BagView>();
            if (view != null)
            {
                view.OnSelectItemChanged -= OnRefreshSelection;
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.BagViewTreasureBox };

        public IPointerClickHandler InterableUI => Itembtn;
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (bagItem == null) return false;

            if (heedCallType == EnumHeedCallTypeFlag.BagViewTreasureBox)
            {
                return bagItem.ConfigItem.specialtype == 4;
            }

            return false;
        }
    }
}