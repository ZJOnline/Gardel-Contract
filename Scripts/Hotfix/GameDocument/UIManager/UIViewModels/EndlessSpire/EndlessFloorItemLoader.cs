using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class EndlessFloorItemLoader : UIControllerBase, ILoopListResizableItem<EndlessFloorItemData>
    {
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;
        public event Action OnSizeChanged;
        EndlessFloorItem floorItem;
        EndlessFloorItemData data;
        private UIPoolItem poolItem;
        RectTransform rectTransform;
        protected override void OnAwake()
        {
            rectTransform = gameObject.transform as RectTransform;
            EndlessSpireView view = GameDocument.Instance.UIManager.GetUIViewModel<EndlessSpireView>();
            if (view != null)
                poolItem = view.UIPoolItem;
        }
        protected override void OnShow()
        {
            RecoveryCommItem();
        }
        protected override void OnHide()
        {
            HardReleaseItems();
        }
        public void RecoveryCommItem()
        {
            if (data != null && data != null)
            {
                floorItem.SetData(data);
            }
        }
        public void HardReleaseItems()
        {
            data = null;
            if (poolItem != null)
            {
                poolItem.ReleaseChildren(target.transform, this);
            }
        }
        public void SetData(EndlessFloorItemData data)
        {
            HardReleaseItems();

            floorItem = poolItem.CreateItem<EndlessFloorItem>(this, target.transform, data.floorIndex);
            floorItem.SetData(data);
            var s = floorItem.gameObject.transform as RectTransform;
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, s.sizeDelta.y);
            OnSizeChanged?.Invoke();
        }

        public void PlayOpenDoor(int floorIndex)
        {
            floorItem?.PlayOpenDoor(floorIndex);
        }
    }
}