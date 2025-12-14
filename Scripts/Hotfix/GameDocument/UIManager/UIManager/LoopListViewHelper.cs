using SuperScrollView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public static class LoopListViewHelper
    {
        public static int GetLoopIndex(int index, int dataSourceCount)
        {
            if (dataSourceCount == 0)
                return default;
            int val = 0;
            if (index >= 0)
            {
                val = index % dataSourceCount;
            }
            else
            {
                val = dataSourceCount + ((index + 1) % dataSourceCount) - 1;
            }
            return val;
        }
        private static List<object> LoadingStateData = new List<object>();
        /// <summary>
        /// 循环列表
        /// </summary>
        /// <typeparam name="TData"></typeparam>
        /// <typeparam name="TController"></typeparam>
        /// <param name="listView"></param>
        /// <param name="uiHost"></param>
        /// <param name="dataSource"></param>
        /// <param name="OnSetData"></param>
        /// <param name="resetPos"></param>
        /// <param name="initParam"></param>
        /// <returns></returns>
        public static LoopListOption LoopUpdateList<TData, TController>
           (this LoopListView listView,
           UIObject uiHost,
           IList<TData> dataSource,
           Action<TController> OnSetData = null,
           bool resetPos = true,
           LoopListViewInitParam initParam = null
           )
           where TController : UIControllerBase, ILoopListItem<TData>, new()
        {
            int dataSourceCount = dataSource == null ? 0 : dataSource.Count;

            //设置消息回调
            Func<LoopListView, int, LoopListViewItem> getItemByIndex = (looplist, index) =>
            {
                if (dataSourceCount == 0)
                    return default;
                int val = GetLoopIndex(index, dataSourceCount);

                TController controller = null;
                var item = listView.NewListViewItem();
                //当item带有分组功能时
                if (item.GroupItems.Count > 0)
                {
                    var itemCount = item.GroupItems.Count;
                    for (int i = 0; i < itemCount; ++i)
                    {
                        int itemIndex = val * itemCount + i;
                        if (itemIndex >= dataSourceCount)
                        {
                            item.GroupItems[i].SetActive(false);
                            continue;
                        }
                        var targetData = dataSource[itemIndex];
                        var groupItem = item.GroupItems[i];

                        groupItem.SetActive(true);
                        controller = groupItem.GetController<TController>(uiHost);
                        controller.SetData(targetData);
                        OnSetData?.Invoke(controller);
                    }
                }
                else
                {
                    var targetData = dataSource[val];
                    controller = item.gameObject.GetController<TController>(uiHost);
                    controller.SetData(targetData);
                    OnSetData?.Invoke(controller);
                }

                //如果Item是尺寸可变Item
                if (controller is ILoopListResizableItem<TData> resizeItem)
                {
                    resizeItem.OnSizeChanged += () =>
                    {
                        listView.OnItemSizeChanged(item.ItemIndex);
                    };
                }
                if (controller is ILoopListLoadingSupportUI<TData> loadingableItem)
                {
                    if (index == dataSourceCount - 1)
                    {
                        loadingableItem.IsLoadingProxy(true);

                        var lastData = dataSource[index];
                        if (!LoadingStateData.Contains(lastData))
                        {
                            LoadingStateData.Add(lastData);

                            loadingableItem.OnLoading(() =>
                            {
                                listView.SetListItemCount(dataSourceCount, false);
                                listView.RefreshAllShownItem();
                                LoadingStateData.Remove(lastData);
                            });
                        }
                    }
                    else
                    {
                        loadingableItem.IsLoadingProxy(false);
                    }
                }


                return item;
            };


            if (!listView.IsInited)
            {
                listView.InitListView(-1, getItemByIndex, initParam);
            }
            else
            {
                listView.mOnGetItemByIndex = getItemByIndex;

                listView.SetListItemCount(-1, resetPos);

                listView.RefreshAllShownItem();
            }

            return new LoopListOption(listView);
        }
        public static LoopListOption UpdateList<TData, TController>
            (this LoopListView listView,
            UIObject uiHost,
            IList<TData> dataSource,
            Action<TController> OnSetData = null,
            bool resetPos = true,
            LoopListViewInitParam initParam = null
            )
            where TController : UIControllerBase, ILoopListItem<TData>, new()
        {
            int dataSourceCount = dataSource == null ? 0 : dataSource.Count;

            //设置消息回调
            Func<LoopListView, int, LoopListViewItem> getItemByIndex = (looplist, index) =>
              {
                  if (index < 0 || index >= dataSourceCount)
                  {
                      return null;
                  }

                  TController controller = null;
                  var item = listView.NewListViewItem();
                  //当item带有分组功能时
                  if (item.GroupItems.Count > 0)
                  {
                      var itemCount = item.GroupItems.Count;
                      for (int i = 0; i < itemCount; ++i)
                      {
                          int itemIndex = index * itemCount + i;
                          if (itemIndex >= dataSourceCount)
                          {
                              item.GroupItems[i].SetActive(false);
                              continue;
                          }
                          var targetData = dataSource[itemIndex];
                          var groupItem = item.GroupItems[i];

                          groupItem.SetActive(true);
                          controller = groupItem.GetController<TController>(uiHost);
                          controller.SetData(targetData);
                          OnSetData?.Invoke(controller);
                      }
                  }
                  else
                  {
                      var targetData = dataSource[index];
                      controller = item.gameObject.GetController<TController>(uiHost);
                      controller.SetData(targetData);
                      OnSetData?.Invoke(controller);
                  }

                  //如果Item是尺寸可变Item
                  if (controller is ILoopListResizableItem<TData> resizeItem)
                  {
                      resizeItem.OnSizeChanged += () =>
                      {
                          listView.OnItemSizeChanged(item.ItemIndex);
                      };
                  }
                  if (controller is ILoopListLoadingSupportUI<TData> loadingableItem)
                  {
                      if (index == dataSourceCount - 1)
                      {
                          loadingableItem.IsLoadingProxy(true);

                          var lastData = dataSource[index];
                          if (!LoadingStateData.Contains(lastData))
                          {
                              LoadingStateData.Add(lastData);

                              loadingableItem.OnLoading(() =>
                              {
                                  listView.SetListItemCount(dataSourceCount, false);
                                  listView.RefreshAllShownItem();
                                  LoadingStateData.Remove(lastData);
                              });
                          }
                      }
                      else
                      {
                          loadingableItem.IsLoadingProxy(false);
                      }
                  }


                  return item;
              };


            if (!listView.IsInited)
            {
                listView.InitListView(dataSourceCount, getItemByIndex, initParam);
            }
            else
            {
                listView.mOnGetItemByIndex = getItemByIndex;

                listView.SetListItemCount(dataSourceCount, resetPos);

                listView.RefreshAllShownItem();
            }

            return new LoopListOption(listView);
        }

        public static void ForEach<TController>
           (this LoopListView listView,
           UIObject uiHost,
           Action<TController> OnSetData = null
           ) where TController : UIControllerBase, new()
        {
            for (int i = 0; i < listView.ShownItemCount; i++)
            {
                var item = listView.GetShownItemByIndex(i);
                if (item.GroupItems.Count > 0)
                {
                    var itemCount = item.GroupItems.Count;
                    for (int j = 0; j < itemCount; ++j)
                    {
                        var groupItem = item.GroupItems[i];
                        if (groupItem != null && groupItem.gameObject.activeSelf)
                        {
                            TController controller = groupItem.GetController<TController>(uiHost);
                            OnSetData?.Invoke(controller);
                        }
                    }
                }
                else
                {
                    TController controller = item.gameObject.GetController<TController>(uiHost);
                    OnSetData?.Invoke(controller);
                }
            }
        }


        public struct LoopListOption
        {
            LoopListView m_optionObject;

            private Action<int> _onPageChanged;
            public Action<int> OnPageChanged
            {
                set
                {
                    _onPageChanged = value;
                    m_optionObject.mOnSnapNearestChanged -= OnSnapNearestChanged;
                    m_optionObject.mOnSnapNearestChanged += OnSnapNearestChanged;
                }
                get => _onPageChanged;
            }
            internal LoopListOption(LoopListView option)
            {
                m_optionObject = option;
                _onPageChanged = null;
                OnPageChanged = null;
            }

            private void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
            {
                OnPageChanged?.Invoke(item.ItemIndex);
            }

            public void SetPageMode()
            {
                m_optionObject.ItemSnapEnable = true;
                m_optionObject.mOnEndDragAction = OnEndDrag;
            }

            public void CancelPageMode()
            {
                m_optionObject.ItemSnapEnable = false;
                m_optionObject.mOnEndDragAction = null;
            }

            public void RollToLastPage()
            {
                int curNearestItemIndex = m_optionObject.CurSnapNearestItemIndex;
                RoleToPage(curNearestItemIndex - 1);
            }

            public void RollToNextPage()
            {
                int curNearestItemIndex = m_optionObject.CurSnapNearestItemIndex;
                RoleToPage(curNearestItemIndex + 1);
            }

            void RoleToPage(int pageIndex)
            {
                int curNearestItemIndex = m_optionObject.CurSnapNearestItemIndex;
                if (curNearestItemIndex < 0 || curNearestItemIndex >= m_optionObject.ItemTotalCount)
                {
                    return;
                }

                if (pageIndex == curNearestItemIndex)
                {
                    return;
                }
                if (pageIndex > curNearestItemIndex)
                {
                    //不支持一次滑多页
                    m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex + 1);
                }
                else
                {
                    //不支持一次滑多页
                    m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex - 1);
                }
            }

            private void OnEndDrag()
            {
                float vec = m_optionObject.ScrollRect.velocity.x;
                int curNearestItemIndex = m_optionObject.CurSnapNearestItemIndex;
                LoopListViewItem item = m_optionObject.GetShownItemByItemIndex(curNearestItemIndex);
                if (item == null)
                {
                    m_optionObject.ClearSnapData();
                    return;
                }
                if (Mathf.Abs(vec) < 800)
                {
                    m_optionObject.ScrollRect.velocity = Vector2.zero;
                    m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex);
                    return;
                }
                m_optionObject.ScrollRect.velocity = Vector2.zero;
                Vector3 pos = m_optionObject.GetItemCornerPosInViewPort(item, ItemCornerEnum.LeftTop);
                if (pos.x > 0)
                {
                    if (vec > 0)
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex - 1);
                    }
                    else
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex);
                    }
                }
                else if (pos.x < 0)
                {
                    if (vec > 0)
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex);
                    }
                    else
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex + 1);
                    }
                }
                else
                {
                    if (vec > 0)
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex - 1);
                    }
                    else
                    {
                        m_optionObject.SetSnapTargetItemIndex(curNearestItemIndex + 1);
                    }
                }
            }
        }

        //--------------以下是重新扩展的到底部加载更多方法--------------//
        enum LoadingTipStatus
        {
            None,
            WaitRelease,
            WaitLoad,
            Loaded,
        }

        public static void UpdateListLoadMore<TData, TController>(this LoopListView listView, UIObject uiHost, List<TData> dataList,
            string loadItemName, Action<Action<List<TData>>> loadMoreCall, RectTransform.Axis axis = RectTransform.Axis.Horizontal, bool repos = true)
            where TController : UIControllerBase, ILoopListItem<TData>, new()
        {
            LoadingTipStatus mLoadingTipStatus = LoadingTipStatus.None;
            float mLoadingTipItemHeight = 100;

            Func<LoopListView, int, LoopListViewItem> onGetItemByIndex = (looplist, index) =>
            {
                if (index < 0)
                {
                    return null;
                }
                LoopListViewItem item = null;
                if (index == dataList.Count)
                {
                    item = listView.NewListViewItem(loadItemName);
                    UpdateLoadingTip(item);
                    return item;
                }

                item = listView.NewListViewItem();
                if (index == dataList.Count - 1)
                {
                    item.Padding = 0;
                }
                TController controller = item.gameObject.GetController<TController>(uiHost);
                controller.SetData(dataList[index]);
                return item;
            };

            listView.mOnBeginDragAction = OnBeginDrag;
            listView.mOnDragingAction = OnDraging;
            listView.mOnEndDragAction = OnEndDrag;
            if (!listView.IsInited)
            {
                listView.InitListView(dataList.Count + 1, onGetItemByIndex);
            }
            else
            {
                listView.mOnGetItemByIndex = onGetItemByIndex;
                listView.SetListItemCount(dataList.Count + 1, repos);
                listView.RefreshAllShownItem();
            }

            void UpdateLoadingTip(LoopListViewItem item)
            {
                if (item == null)
                {
                    return;
                }
                LoadMoreItem loadController = item.gameObject.GetController<LoadMoreItem>(uiHost);
                if (loadController == null)
                {
                    return;
                }
                if (mLoadingTipStatus == LoadingTipStatus.None)
                {
                    loadController.root.gameObject.SetActive(false);
                    item.CachedRectTransform.SetSizeWithCurrentAnchors(axis, 0);
                }
                else if (mLoadingTipStatus == LoadingTipStatus.WaitRelease)
                {
                    loadController.root.gameObject.SetActive(true);
                    loadController.Text.text = GameDocument.Instance.StrLib[7823];/*"Release to Load More";*/
                    loadController.arrow.gameObject.SetActive(true);
                    loadController.waiticon_Image.gameObject.SetActive(false);
                    item.CachedRectTransform.SetSizeWithCurrentAnchors(axis, mLoadingTipItemHeight);
                }
                else if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
                {
                    loadController.root.gameObject.SetActive(true);
                    loadController.arrow.gameObject.SetActive(false);
                    loadController.waiticon_Image.gameObject.SetActive(true);
                    loadController.Text.text = GameDocument.Instance.StrLib[7824];/*"Loading ...";*/
                    item.CachedRectTransform.SetSizeWithCurrentAnchors(axis, mLoadingTipItemHeight);
                }
            }

            void OnBeginDrag()
            {

            }

            void OnDraging()
            {
                if (listView.ShownItemCount == 0)
                {
                    return;
                }
                if (mLoadingTipStatus != LoadingTipStatus.None && mLoadingTipStatus != LoadingTipStatus.WaitRelease)
                {
                    return;
                }
                LoopListViewItem item = listView.GetShownItemByItemIndex(dataList.Count);
                if (item == null)
                {
                    return;
                }
                LoopListViewItem item1 = listView.GetShownItemByItemIndex(dataList.Count - 1);
                if (item1 == null)
                {
                    return;
                }
                float y = listView.GetItemCornerPosInViewPort(item1, ItemCornerEnum.LeftBottom).y;
                if (y + listView.ViewPortSize >= mLoadingTipItemHeight)
                {
                    if (mLoadingTipStatus != LoadingTipStatus.None)
                    {
                        return;
                    }
                    mLoadingTipStatus = LoadingTipStatus.WaitRelease;
                    UpdateLoadingTip(item);
                }
                else
                {
                    if (mLoadingTipStatus != LoadingTipStatus.WaitRelease)
                    {
                        return;
                    }
                    mLoadingTipStatus = LoadingTipStatus.None;
                    UpdateLoadingTip(item);
                }
            }

            void OnEndDrag()
            {
                if (listView.ShownItemCount == 0)
                {
                    return;
                }
                if (mLoadingTipStatus != LoadingTipStatus.None && mLoadingTipStatus != LoadingTipStatus.WaitRelease)
                {
                    return;
                }
                LoopListViewItem item = listView.GetShownItemByItemIndex(dataList.Count);
                if (item == null)
                {
                    return;
                }
                listView.OnItemSizeChanged(item.ItemIndex);
                if (mLoadingTipStatus != LoadingTipStatus.WaitRelease)
                {
                    return;
                }
                mLoadingTipStatus = LoadingTipStatus.WaitLoad;
                UpdateLoadingTip(item);
                //搞个回调
                loadMoreCall?.Invoke(OnDataSourceLoadMoreFinished);
            }

            void OnDataSourceLoadMoreFinished(List<TData> list)
            {
                dataList = list;
                if (listView.ShownItemCount == 0)
                {
                    return;
                }
                if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
                {
                    mLoadingTipStatus = LoadingTipStatus.None;
                    listView.SetListItemCount(dataList.Count + 1, false);
                    listView.RefreshAllShownItem();
                }
            }
        }
        //--------------end--------------//
    }

    public interface ILoopListItem<T>
    {
        void SetData(T data);
        GameObject gameObject { get; }
    }

    /// <summary>
    /// 支持尺寸可变的ListViewItem接口,在尺寸变化后Invoke OnSizeChanged事件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ILoopListResizableItem<T> : ILoopListItem<T>
    {
        event Action OnSizeChanged;
    }

    /// <summary>
    /// 支持下拉到低触发Loading行为的接口
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ILoopListLoadingSupportUI<T> : ILoopListResizableItem<T>
    {
        void IsLoadingProxy(bool isLoadingProxy);
        /// <summary>
        /// 触发Loading行为时调用
        /// </summary>
        /// <param name="itemHeight">传出当前Item高度</param>
        /// <param name="loadCallback">参数为当前Item高度</param>
        void OnLoading(Action loadCallback);
    }
}
