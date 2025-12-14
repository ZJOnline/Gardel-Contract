using System.Collections.Generic;
using DG.Tweening;
using ETHotfix.GameManager;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using SuperScrollView;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaViewLevelController : UIControllerBase, IUILateUpdator
    {
        [UIFieldInit("SelectScrollView")]
        public UnityEngine.UI.ScrollRect SelectScrollView_ScrollRect;
        [UIFieldInit("SelectScrollView")]
        public SuperScrollView.LoopListView SelectScrollView_LoopListView;
        [UIFieldInit("ArrowLevelBtn")]
        public CImage ArrowLevelBtn_Image;
        [UIFieldInit("ArrowLevelBtn")]
        public ButtonEx ArrowLevelBtn_ButtonEx;
        [UIFieldInit("ArrowLevelImg")]
        public CImage ArrowLevelImg;
        [UIFieldInit("ContestLevelMask")]
        public SimpleRaycast ContestLevelMask_SimpleRaycast;
        [UIFieldInit("ContestLevelMask")]
        public ButtonEx ContestLevelMask_ButtonEx;


        private ContestArenaManager mgr = GameDocument.Instance.ContestArenaManager;
        private float HIDE_LEVEL_Y = -190;
        private bool isLevelSelect;
        
        private List<int> dataSources = new List<int>();
        private List<LoopListViewItem> items = new List<LoopListViewItem>();
        private UIObject mainUI;
        private RectTransform rectTransform;
        protected override void OnAwake()
        {
            rectTransform = gameObject.GetComponent<RectTransform>();

            HIDE_LEVEL_Y = -rectTransform.rect.height;
            ArrowLevelBtn_ButtonEx.onClick.AddListener(OnClickArrow);
            ContestLevelMask_ButtonEx.onClick.AddListener(OnClickLevelMask);
            ContestLevelMask_ButtonEx.gameObject.SetActiveEx(isLevelSelect);
            
            mainUI = GameDocument.Instance.UIManager.GetUIViewModel<ContestArenaView>();

            var cfgs = mgr.CrossArenaSceneCfgs;

            for (int i = 0; i < cfgs.Count; i++)
            {
                dataSources.Add(cfgs[i].id);
            }
            dataSources.Insert(0,-1);
            dataSources.Add(-1);
            SelectScrollView_LoopListView.InitListView(dataSources.Count, OnGetItemByIndex);
        }


        private void OnClickLevelMask()
        {
            OnClickArrow();
        }
        
        private void OnClickArrow()
        {
            if (isLevelSelect)
            {
                gameObject.transform.DOLocalMoveY(HIDE_LEVEL_Y, 0.3f).OnComplete(OnCompletedLevel);
            }
            else
            {
                SetCurrLevel();
                gameObject.transform.DOLocalMoveY(0,0.3f).OnComplete(OnCompletedLevel);
            }
        }

        private void OnCompletedLevel()
        {
            isLevelSelect = !isLevelSelect;
            ContestLevelMask_ButtonEx.gameObject.SetActiveEx(isLevelSelect);
            ArrowLevelImg.gameObject.transform.DOLocalRotate(
                Vector3.zero.SetZ(isLevelSelect ? 0 : 180), 0.2f);
        }

        public int GetItemDataByIndex(int index)
        {
            if (index < 0 || index >= dataSources.Count)
            {
                return 0;
            }
            return dataSources[index];
        }
        LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
        {
            if (index < 0 || index >= dataSources.Count)
            {
                return null;
            }

            int itemData = GetItemDataByIndex(index);
            if (itemData == 0)
            {
                return null;
            }

            LoopListViewItem item = null;

            if (itemData > 0)
            {
                item = listView.NewListViewItem("LevelItem");     
                ContestArenaViewLevelItem itemScript = item.gameObject.GetController<ContestArenaViewLevelItem>(this);
                itemScript.OnClickItem = OnClickItem;
                itemScript.SetItemIndex(index);
                itemScript.SetData(itemData);
            }
            else
            {
                item = listView.NewListViewItem("PlaceholderItem");                
            }
            
            return item;
        }

        private void OnClickItem(int itemIndex, int sceneLevel)
        {
            var itemData = GetItemDataByIndex(itemIndex);
            if (itemData < 0)
            {
                return;
            }

            ScrollToItemIndex(itemIndex);
            
            int curNearestItemIndex = SelectScrollView_LoopListView.CurSnapNearestItemIndex;
            if (curNearestItemIndex != itemIndex)
            {
                return;
            }

            if (sceneLevel > mgr.SceneLevel)
            {
                TipsView.ShowTipsView(3003);
                return;
            }

            if (mgr.CurrSceneLevel == sceneLevel)
            {
                return;
            }
            
            if (mgr.IsQueuing() )
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], 
                    GameDocument.Instance.StrLib[4503],
                    MessageBox.MessageBoxStyleFlag.BTN_OK|MessageBox.MessageBoxStyleFlag.BTN_CANCEL, 
                    style =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            mgr.ReqCrossArenaAttack(-1, () =>
                            {
                                mgr.ReqCrossArenaChoose(sceneLevel);
                                OnClickArrow();
                            });
                        }
                    },
                    GameDocument.Instance.StrLib[1],
                    GameDocument.Instance.StrLib[2]);
                return;
            }
            mgr.ReqCrossArenaChoose(sceneLevel);
            OnClickArrow();
        }
        
        public void SetCurrLevel()
        {
            var currLevel = mgr.CurrSceneLevel;
            for (int i = 0; i < dataSources.Count; i++)
            {
                var sceneId = dataSources[i];
                if (sceneId == currLevel)
                {
                    SelectScrollView_LoopListView.MovePanelToItemIndex(i, 0);
                    SelectScrollView_LoopListView.FinishSnapImmediately();
                    break;
                }
            }
            
        }
        void ScrollToItemIndex(int index,bool immediate=false)
        {
            int curNearestItemIndex = SelectScrollView_LoopListView.CurSnapNearestItemIndex;
            if (curNearestItemIndex < 0 || curNearestItemIndex >= dataSources.Count)
            {
                return;
            }
            if (index == curNearestItemIndex)
            {
                return;
            }
            if (index > curNearestItemIndex)
            {
                SelectScrollView_LoopListView.SetSnapTargetItemIndex(curNearestItemIndex + 1);
            }
            else
            {
                SelectScrollView_LoopListView.SetSnapTargetItemIndex(curNearestItemIndex - 1);
            }

            if (immediate)
            {
                SelectScrollView_LoopListView.FinishSnapImmediately();
            }
        }
        public void OnLateUpdate()
        {
            if (!isLevelSelect)
            {
                return;
            }
            
            SelectScrollView_LoopListView.UpdateAllShownItemSnapData();
            int count = SelectScrollView_LoopListView.ShownItemCount;
            items.Clear();
            for (int i = 0; i < count; ++i)
            {
                LoopListViewItem item = SelectScrollView_LoopListView.GetShownItemByIndex(i);
                items.Add(item);
                var itemData = GetItemDataByIndex(item.ItemIndex);
                if (itemData < 0)
                {
                    continue;
                }
                ContestArenaViewLevelItem itemScript = item.gameObject.GetController<ContestArenaViewLevelItem>(this);
                float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 500f;
                scale = Mathf.Clamp(scale,0.7f,1);
                itemScript.SetRootScale(scale, scale);
            }

            items.Sort(SortLevelComparison);

            for (int i = 0; i < items.Count; i++)
            {
                LoopListViewItem item = items[i];
                item.gameObject.transform.SetSiblingIndex(i);
            }
        }

        private int SortLevelComparison(LoopListViewItem item1, LoopListViewItem item2)
        {
            var itemData1 = GetItemDataByIndex(item1.ItemIndex);
            var itemData2 = GetItemDataByIndex(item2.ItemIndex);
            var distance1 = itemData1 > 0 ? Mathf.Abs(item1.DistanceWithViewPortSnapCenter) : 10000;
            var distance2 = itemData2 > 0 ? Mathf.Abs(item2.DistanceWithViewPortSnapCenter) : 10000;
            return distance2.CompareTo(distance1);
        }
    }
}