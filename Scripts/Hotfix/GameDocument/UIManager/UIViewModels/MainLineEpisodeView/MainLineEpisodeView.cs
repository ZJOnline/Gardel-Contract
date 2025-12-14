using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using static ETHotfix.LoopListViewHelper;
using System.Linq;
using SuperScrollView;
using static Spine.AnimationState;
using System;

namespace ETHotfix
{
    [UIViewModel("MainLineEpisodeView", EnumUIType.Page)]
    public partial class MainLineEpisodeView : UIViewModelBase
    {
        private LoopListOption loopListOption;
        private TrackEntryDelegate ac = null;
        private int moveIndex = 0;
        List<List<EpisodeInfo>> PageData = new List<List<EpisodeInfo>>();
        protected override void OnAwake()
        {
            Item.ClickGoAction = ClickGo;
            BackBtn_ButtonEx.onClick.Add(()=>
            {
                Hide();
                GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo = null;
            });
            leftBtn_ButtonEx.onClick.Add(() =>
            {
                if (moveIndex>0)
                {
                    rightBtn_ButtonEx.gameObject.SetActive(false);
                    leftBtn_ButtonEx.gameObject.SetActive(false);
                    Item.gameObject.SetActive(false);
                       moveIndex--;
                    SkeletonGrphic.AnimationState.SetAnimation(0, "just", false);
                }
                //loopListOption.RollToLastPage();
            });
            rightBtn_ButtonEx.onClick.Add( () =>
           {
               if (moveIndex< PageData.Count-1)
               {
                   rightBtn_ButtonEx.gameObject.SetActive(false);
                   leftBtn_ButtonEx.gameObject.SetActive(false);
                   Item.gameObject.SetActive(false);
                   SkeletonGrphic.AnimationState.SetAnimation(0, "opposite", false);
                   moveIndex++;
               }

               // loopListOption.RollToNextPage();
           });
            leftBtn_ButtonEx.gameObject.SetActive(false);
            rightBtn_ButtonEx.gameObject.SetActive(false);
            //LoopListScrollView_LoopListView.mOnSnapNearestChanged += OnSnapNearestChanged;
            ac = delegate
            {
                Item.gameObject.SetActive(true);
                Item.SetData(PageData[moveIndex], 0);
                BtnState();
            };

            SkeletonGrphic.AnimationState.Complete += ac;
        }

        void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
        {
            SetLeftAndRightBtn();
        }
        public void SetLeftAndRightBtn()
        {
            int curNearestItemIndex = LoopListScrollView_LoopListView.CurSnapNearestItemIndex;
            leftBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex >= 1);
            rightBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex + 1 < LoopListScrollView_LoopListView.ItemTotalCount);
        }
        protected override void OnShow()
        {
            goldCurrencyBar.SetType(GameManager.MoneyType.Gold);
            diamondCurrencyBar.SetType(GameManager.MoneyType.Diamond);
            if (GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo!=null)
            {
                SetData(GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo.CurEpisodeNodeId);
            }

        }

        protected override void OnDispose()
        {
            SkeletonGrphic.AnimationState.Complete -= ac;
        }

        public void SetData(int iEpisodeId = 0)
        {
            var infos = GameDocument.Instance.MainLineEpisodeManager.EpisodeInfos;
            PageData.Clear();
            List<EpisodeInfo> bbb = null;
            for (int i = 0; i < infos.Count; i++)
            {
                if (i % 6 == 0)
                {
                    bbb = new List<EpisodeInfo>();
                    PageData.Add(bbb);
                }
                bbb.Add(infos[i]);
            }

            if (iEpisodeId == 0)
            {
                for (int i = 0; i < PageData.Count; i++)
                {
                    var info = PageData[i].FirstOrDefault(s => s.isFinish == false);
                    if (info != null)
                    {
                        moveIndex = i;
                        iEpisodeId = info.EpisodeId;
                        break;
                    }
                }
            }
            else
            {
                for (int i = 0; i < PageData.Count; i++)
                {
                    var info = PageData[i].FirstOrDefault(s => s.EpisodeId == iEpisodeId);
                    if (info != null)
                    {
                        moveIndex = i;
                        break;
                    }
                }
            }

            Item.gameObject.SetActive(true);
            Item.SetData(PageData[moveIndex], iEpisodeId);
            BtnState();
            //loopListOption = LoopListScrollView_LoopListView.UpdateList<List<EpisodeInfo>, MainLineEpisodeItem>(this, aaa, (item) =>
            //{
            //    item.ClickGoAction = ClickGo;
            //    item.OnSelect(iEpisodeId);
            //});
            //loopListOption.SetPageMode();
            //LoopListScrollView_LoopListView.MovePanelToItemIndex(moveIndex, 0);
        }

        private void BtnState()
        {
            rightBtn_ButtonEx.gameObject.SetActive(moveIndex < PageData.Count - 1);
            leftBtn_ButtonEx.gameObject.SetActive(moveIndex > 0);
        }

        public void ClickGo(EpisodeInfo episodeInfo)
        {
            GameDocument.Instance.MainLineEpisodeManager.ViewSelectEpisodeInfo = episodeInfo;
            GameDocument.Instance.UIManager.ShowUI<MainLineEpisodeNodeView>();
        }
    }
}
