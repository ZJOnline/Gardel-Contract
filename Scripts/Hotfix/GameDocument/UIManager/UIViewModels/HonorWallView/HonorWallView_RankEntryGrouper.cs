using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Excel;
using System;
using System.Collections.Generic;
using SuperScrollView;
using System.Collections;

namespace ETHotfix
{
    public class HonorWallView_RankEntryGrouper : UIControllerBase, ILoopListResizableItem<HonorWallManager.RankEntrySeasonGroupData>
    {
        [UIFieldInit("ItemPool")]
        public UnityEngine.UI.GridLayoutGroup ItemPool_GridLayoutGroup;
        [UIFieldInit("ItemPool")]
        public ETHotfix.UIControlPool ItemPool_UIControlPool;
        [UIFieldInit("SeasonGroupName")]
        public UnityEngine.UI.Text SeasonGroupName_Text;
        [UIFieldInit("SeasonGroupState")]
        public UnityEngine.UI.Text SeasonGroupState;
        [UIFieldInit("SeasonInfoNode")]
        public UnityEngine.UI.HorizontalLayoutGroup SeasonInfoNode;
        [UIFieldInit("TitleAnim")]
        public UnityEngine.Animation TitleAnim_Animation;


        public event Action OnSizeChanged;
        private HonorWallManager.RankEntrySeasonGroupData data;
        private static int animOrderIndex;
        private GPCommon.Timer titleTimer;
        private bool isInit = false;
        public void SetData(HonorWallManager.RankEntrySeasonGroupData data)
        {
            this.data = data;
            if (!isInit)
            {
                EnterPlay();
                isInit = true;
            }
            else
            {
                EnterShow(true);
            }

            //isInit = true;
        }
        private void EnterPlay()
        {
            ItemPool_UIControlPool.gameObject.SetActive(false);
            SeasonInfoNode.gameObject.SetActive(false);
            var list = data.RankInstanceList;
            titleTimer?.TryKill();
            titleTimer = GPCommon.Timer.DelayAction(animOrderIndex * HonorWallView.ENTER_ANIM_TIME, OnTitleDelayAction);
            animOrderIndex++;
            int row = (int)Mathf.Ceil(data.RankInstanceList.Count / 2.0f);//1 - N

            for (int i = 0; i < row; i++)
            {
                StartCoroutine(OnAnimCoroutine(i, animOrderIndex));
                animOrderIndex++;
            }
        }
        private void EnterShow(bool isShowAll=false)
        {
            ItemPool_UIControlPool.gameObject.SetActive(true);
            SeasonInfoNode.gameObject.SetActive(true);

            SeasonGroupName_Text.text = data.GroupName;
            SeasonGroupState.text = GameDocument.Instance.StrLib[data.IsSeasonOutOfTime ? 1936 : 1935];
            ItemPool_UIControlPool.UpdateList<RankInstance, HonorWallView_RankEntryItem>(data.RankInstanceList);

            Canvas.ForceUpdateCanvases();
            OnSizeChanged?.Invoke();

            for (int i = 0; i < data.RankInstanceList.Count; i++)
            {
                var item = ItemPool_UIControlPool.GetItemByIndex<HonorWallView_RankEntryItem>(i);
                item?.Anim.gameObject.SetActiveEx(isShowAll);
            }
        }
        #region 处理入场动画
        //private void EnterAnim()
        //{
        //    if (data != null)
        //    {
        //        SetData(data);
        //    }
        //}
        private IEnumerator OnAnimCoroutine(int idx,int animOrder)
        {
            yield return new WaitForSeconds(animOrder * HonorWallView.ENTER_ANIM_TIME);
            var item1 = ItemPool_UIControlPool.GetItemByIndex<HonorWallView_RankEntryItem>(idx*2);// 0(0,1) 1(2,3)
            var item2 = ItemPool_UIControlPool.GetItemByIndex<HonorWallView_RankEntryItem>(idx*2 + 1);
            if (item1 != null)
            {
                item1.Anim.gameObject.SetActiveEx(true);
                item1.Anim.Play();
            }
            if (item2 != null)
            {
                item2.Anim.gameObject.SetActiveEx(true);
                item2.Anim.Play();
            }
        }

        private void OnTitleDelayAction()
        {
            //if (UIState == EnumViewState.Disposed)
            //{
            //    return;
            //}
            EnterShow();
            TitleAnim_Animation.Play();
        }

        protected override void OnHide()
        {
            base.OnHide();
            titleTimer?.TryKill();
            titleTimer = null;
            isInit = false;
            animOrderIndex = 0;
        }
        #endregion
    }


}
