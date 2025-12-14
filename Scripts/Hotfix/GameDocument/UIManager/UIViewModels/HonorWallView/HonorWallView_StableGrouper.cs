using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Excel;
using System;

namespace ETHotfix
{
    public class HonorWallView_StableGrouper : UIControllerBase, ILoopListResizableItem<HonorWallManager.RankEntryStableGroupData>
    {
        [UIFieldInit("Anim")]
        public UnityEngine.Animation Anim;
        [UIFieldInit("UIPoolForTwoItem")]
        public ETHotfix.UIControlPool UIPoolForTwoItem_UIControlPool;
        [UIFieldInit("UIPoolForFourItem")]
        public ETHotfix.UIControlPool UIPoolForFourItem_UIControlPool;

        public event Action OnSizeChanged;

        private HonorWallManager.RankEntryStableGroupData data=null;
        private GPCommon.Timer groupTimer;
        private HonorWallManager manager = GameDocument.Instance.HonorWallManager;
        //protected override void OnShow()
        //{
        //    base.OnShow();
        //}
        public void SetData(HonorWallManager.RankEntryStableGroupData data)
        {
            this.data = data;

            if (!manager.isInit)
            {
                EnterPlay();
                //manager.isInit = true;
            }
            else
            {
                EnterShow();
            }

            //isInit = true;
        }
        private void EnterPlay()
        {
            UIPoolForTwoItem_UIControlPool.gameObject.SetActiveEx(false);
            UIPoolForFourItem_UIControlPool.gameObject.SetActiveEx(false);

            groupTimer?.TryKill();
            groupTimer = GPCommon.Timer.DelayAction(data.Index * HonorWallView.ENTER_ANIM_TIME, OnDelayAction);
        }
        private void EnterShow()
        {
            UIPoolForTwoItem_UIControlPool.gameObject.SetActiveEx(!data.ForPet);
            UIPoolForFourItem_UIControlPool.gameObject.SetActiveEx(data.ForPet);

            var rectTransform = gameObject.transform as RectTransform;

            if (UIPoolForTwoItem_UIControlPool.gameObject.activeSelf)
            {
                UIPoolForTwoItem_UIControlPool.UpdateList<RankInstance, HonorWallView_RankEntryItem>(data.RankInstanceList);
                rectTransform.SetRectTransHeightSize(156);
                OnSizeChanged?.Invoke();
            }
            if (UIPoolForFourItem_UIControlPool.gameObject.activeSelf)
            {
                UIPoolForFourItem_UIControlPool.UpdateList<RankInstance, HonorWallView_RankEntryItem>(data.RankInstanceList);
                rectTransform.SetRectTransHeightSize(205);
                OnSizeChanged?.Invoke();
            }
        }
        #region 入场动画处理
        private void OnDelayAction()
        {
            EnterShow();
            Anim.Play();
        }
        #endregion
        protected override void OnHide()
        {
            base.OnHide();
            groupTimer?.TryKill();
            groupTimer = null;
            //isInit = false;//当滑动列表，item不可见时也会调用OnHide

            
        }

        
    }
}
