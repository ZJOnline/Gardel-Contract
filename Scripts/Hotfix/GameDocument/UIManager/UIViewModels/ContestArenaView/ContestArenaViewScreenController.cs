using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using SuperScrollView;
using UnityEngine;
using GPCommon;

namespace ETHotfix
{
    /// <summary>
    /// 擂台赛-屏幕滑动
    /// </summary>
    public class ContestArenaViewScreenController : UIControllerBase
    {
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;
        [UIFieldInit("BgGO")]
        public UnityEngine.GameObject BgGO;
        [UIFieldInit("NextPageBtn")]
        public CImage NextPageBtn_Image;
        [UIFieldInit("NextPageBtn")]
        public ButtonEx NextPageBtn_ButtonEx;
        [UIFieldInit("LastPageBtn")]
        public CImage LastPageBtn_Image;
        [UIFieldInit("LastPageBtn")]
        public ButtonEx LastPageBtn_ButtonEx;
        [UIFieldInit("OneScreen")]
        public ETHotfix.ContestArenaViewScreen OneScreen;


        private ContestArenaManager mgr;
        
        // LoadingTipStatus mLoadingTipStatus = LoadingTipStatus.None;
        float mLoadingTipItemWidth = 150;
        float mDataLoadedTipShowLeftTime = 0;

        System.Action mOnRefreshFinished = null;
        // System.Action mOnLoadMoreFinished = null;
        // int mLoadMoreCount = 20;
        // float mDataLoadLeftTime = 0;
        // bool mIsWaittingRefreshData = false;
        // private bool mIsWaitLoadingMoreData;
        /// <summary>
        /// 加载擂台数据完成
        /// </summary>
        // private bool mIsLoadedMoreData;

        // private bool mIsLoadedPlayerMoreData;
        // private List<ContestArenaScreenData> dataSources = new List<ContestArenaScreenData>();
        private List<ContestArenaScreenData> dataSources => mgr.ScreenDataList;

        private UIEffectObject bgObj;
        private int currBgSceneId;
        private int currPage;
        private int GetInitDataSourceCount()
        {
            return dataSources.Count;// > 1 ? dataSources.Count : 2;
        }
        private Dictionary<int, ContestArenaViewScreen>
            cacheViewScreens = new Dictionary<int, ContestArenaViewScreen>();
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            CreateBg();
#if CA_SCROLL_VIEW_TABLE
            await Awaiters.NextFrame; //初始太早需要延时
            // DoRefreshDataSource();

            ScrollView_LoopListView.InitListView(GetInitDataSourceCount() + 1, OnGetItemByIndex);
            ScrollView_LoopListView.mOnDragingAction +=OnDraging;
            ScrollView_LoopListView.mOnEndDragAction = OnEndDrag;
#endif
            LastPageBtn_ButtonEx.onClick.AddListener(OnClickLastPage);
            NextPageBtn_ButtonEx.onClick.AddListener(OnClickNextPage);
        }
        
        protected override void OnShow()
        {
            mgr.OnCrossArenaMove += OnCrossArenaMove;
            mgr.OnCrossArenaRefreshPlayer += OnCrossArenaRefreshPlayer;
            mgr.OnCrossArenaTableInfo += OnCrossArenaTableInfo;
            mgr.OnCrossArenaTableDetail += OnCrossArenaTableDetail;
            mgr.OnCrossArenaChangeLevel += OnCrossArenaChangeLevel;
            mgr.OnCrossArenaTablePage += OnCrossArenaTablePage;
            GameDocument.Instance.ChatManager.OnMessageUpdate += OnMessageUpdate;
            
            EventManager.Regist(HotfixEventId.ContestArenaAddOrUpdatePlayer,OnEventAddOrUpdatePlayer);
            EventManager.Regist(HotfixEventId.ContestArenaRemovePlayer,OnEventRemovePlayer);         
            EventManager.Regist(HotfixEventId.ContestArenaPlayerChat,OnEventPlayerChat);
            EventManager.Regist(HotfixEventId.ContestArenaRemoveTable,OnEventRemoveTable);
            
            mgr.ReqCrossArenaTablePage(currPage);
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaMove -= OnCrossArenaMove;
            mgr.OnCrossArenaRefreshPlayer -= OnCrossArenaRefreshPlayer;
            mgr.OnCrossArenaTableInfo -= OnCrossArenaTableInfo;
            mgr.OnCrossArenaTableDetail -= OnCrossArenaTableDetail;
            mgr.OnCrossArenaChangeLevel -= OnCrossArenaChangeLevel;
            mgr.OnCrossArenaTablePage -= OnCrossArenaTablePage;
            GameDocument.Instance.ChatManager.OnMessageUpdate -= OnMessageUpdate;

            EventManager.UnRegist(HotfixEventId.ContestArenaAddOrUpdatePlayer,OnEventAddOrUpdatePlayer);
            EventManager.UnRegist(HotfixEventId.ContestArenaRemovePlayer,OnEventRemovePlayer);  
            EventManager.UnRegist(HotfixEventId.ContestArenaPlayerChat,OnEventPlayerChat);
            EventManager.UnRegist(HotfixEventId.ContestArenaRemoveTable,OnEventRemoveTable);

            cacheViewScreens.Clear();
            // StopRobotChat();
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            ReleaseUIEffect(bgObj);
            bgObj = null;
        }

        private void CreateBg()
        {
            if (currBgSceneId == mgr.CrossArenaInfo.SceneId)
            {
                return;
            }
            ReleaseUIEffect(bgObj);
            currBgSceneId = mgr.CrossArenaInfo.SceneId;
            var sceneCfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];

            bgObj = CreateUIEffect(sceneCfg.bgres, BgGO.transform);
        }
        
        private void OnClickNextPage()
        {
            mgr.ReqCrossArenaTablePage(currPage + 1);
        }

        private void OnClickLastPage()
        {
            if (currPage == 0)
            {
                return;
            }

            mgr.ReqCrossArenaTablePage(currPage - 1);
        }
        
        private void OnCrossArenaTableInfo(IList<CrossArenaOneInfo> infos)
        {
            // mIsLoadedMoreData = true;
            var detailView = GameDocument.Instance.UIManager.GetUIViewShowing<ContestArenaTableDetailView>();
            for (int i = 0; i < infos.Count; i++)
            {
                var tableInfo = infos[i];
                var sceneId = tableInfo.GetSceneId();
#if CA_SCROLL_VIEW_TABLE
                var screenId = tableInfo.GetScreenId();
                var viewScreen = GetShownViewScreenByItemIndex(screenId - 1);
#else
                var viewScreen = OneScreen;
#endif
                if (viewScreen != null && mgr.CurrSceneLevel == sceneId)
                {
                    viewScreen.AddOrUpdateTableInfo(tableInfo);
                }
                
                if (detailView != null && detailView.TableId == tableInfo.TableId)//擂台详情打开时刷新
                {
                    detailView.SetTableInfo(tableInfo);
                    detailView = null;
                }
            }
        }

        private void OnCrossArenaTableDetail(SC_CrossArenaTableOneInfo msg)
        {
            GameDocument.Instance.UIManager.ShowUI<ContestArenaTableDetailView>().SetData(msg);
        }

        private void OnCrossArenaChangeLevel()
        {
#if CA_SCROLL_VIEW_TABLE
            mgr.SetScreenDataLength(2);
            ScrollView_LoopListView.SetListItemCount(GetInitDataSourceCount()+1);
            RequestLoadMoreDataList(1);
            ScrollView_LoopListView.MovePanelToItemIndex(0,0);
#endif
            // await Awaiters.NextFrame;

            currPage = 0;
            mgr.ReqCrossArenaTablePage(currPage);
            CreateBg();
        }

        private void OnCrossArenaTablePage(SC_CrossArenaTablePage msg)
        {
            // TipsView.ShowTipsView(8884);
            currPage = msg.TotalPage;
            OneScreen.SetData(currPage + 1);

            RefreshTableArrow();
        }
        
        private void OnCrossArenaRefreshPlayer()
        {
            // mgr.GetPlayerInfos()
        }

        private void OnCrossArenaMove()
        {
#if CA_SCROLL_VIEW_TABLE
            OnDataSourceLoadMoreFinished();
#endif

            // StopRobotChat();
            // RobotRandomChat();
        }

        private void OnEventRemovePlayer(object obj)
        {
#if CA_SCROLL_VIEW_TABLE
            var playerId = obj.ToString();
            var count = ScrollView_LoopListView.ShownItemCount;
            for (int i = 0; i < count; i++)
            {
                var itemIndex = ScrollView_LoopListView.GetShownItemByIndex(i).ItemIndex;
                var screenView = GetShownViewScreenByItemIndex(itemIndex);
                if (screenView != null && screenView.RemovePlayer(playerId))
                {
                    break;
                }
            }
#endif
        }

        private void OnEventRemoveTable(object obj)
        {
            var tableId = (int)obj;
            OneScreen.RemoveTable(tableId);
        }
        
        private void OnEventAddOrUpdatePlayer(object obj)
        {
#if CA_SCROLL_VIEW_TABLE
            ContestArenaPlayerData playerData = (ContestArenaPlayerData)obj;
            var screenView = GetShownViewScreenByItemIndex(playerData.ScreenId - 1);
            if (screenView == null)
            {
                return;
            }
            screenView.AddOrUpdatePlayer(playerData);
#endif
        }
        
        private void OnEventPlayerChat(object obj)
        {
#if CA_SCROLL_VIEW_TABLE
            var robotChat = obj as ContestArenaRobotChat;
            var screenView = GetShownViewScreenByItemIndex(robotChat.ScreenId - 1);
            if (screenView == null)
            {
                return;
            }

            var viewPlayer = screenView.GetViewPlyerById(robotChat.PlayerId);
            if (viewPlayer == null)
            {
                return;
            }
            
            viewPlayer.ShowChatBubble(screenView.ChatBubble, robotChat);
#endif
        }

#if CA_SCROLL_VIEW_TABLE
        #region 滑动处理

        public void RequestLoadMoreDataList(int loadCount)
        {
            // Debug.Log("RequestLoadMoreDataList cdataSources:" + dataSources.Count);
            
            mLoadingTipStatus = LoadingTipStatus.WaitLoad;
            mgr.ReqCrossArenaMove(dataSources.Count + loadCount, 0, true);
            // mIsWaitLoadingMoreData = true;
            // mIsLoadedMoreData = false;
        }
        
        ContestArenaScreenData GetItemDataByIndex(int index)
        {
            if (index < 0 || index >= dataSources.Count)
            {
                return null;
            }
            return dataSources[index];            
        }

        void AddCacheViewScreen(int itemIndex, ContestArenaViewScreen viewScreen)
        {
            cacheViewScreens[itemIndex] = viewScreen;
        }
        
        ContestArenaViewScreen GetShownViewScreenByIndex(int index)
        {
            var shownItem = ScrollView_LoopListView.GetShownItemByIndex(index);
            if (shownItem == null)
            {
                return null;
            }

            return GetShownViewScreenByItemIndex(shownItem.ItemIndex);
        }
        
        ContestArenaViewScreen GetShownViewScreenByItemIndex(int itemIndex)
        {
            // var shownItem = ScrollView_LoopListView.GetShownItemByIndex(index);
            // if (shownItem == null)
            // {
            //     return null;
            // }

            if (!cacheViewScreens.TryGetValue(itemIndex, out ContestArenaViewScreen viewScreen))
            {
                return null;
            }
            return viewScreen;
        }
        
        LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
        {
            Debug.Log("OnGetItemByIndex " + index);
            if (index < 0)
            {
                return null;
            }
            LoopListViewItem item = null;
            if (index == GetInitDataSourceCount())
            {
                item = listView.NewListViewItem("Loading");
                UpdateLoadingTip(item);
                return item;
            }


            // var showItem = listView.GetShownItemByIndex(index);
            // if (showItem != null)
            // {
            //     return null;
            // }
            ContestArenaScreenData itemData = GetItemDataByIndex(index);
            if (itemData == null)
            {
                return null;
            }
            item = listView.NewListViewItem("OneScreen");

            ContestArenaViewScreen itemScript = item.gameObject.GetController<ContestArenaViewScreen>(this);
            if(index == GetInitDataSourceCount() -1)
            {
                item.Padding = 0;
            }
            itemScript.SetData(itemData);
            AddCacheViewScreen(index, itemScript);
            return item;
        }
        
        void OnDraging()
        {
            if (ScrollView_LoopListView.ShownItemCount == 0)
            {
                return;
            }
            
            if (mLoadingTipStatus != LoadingTipStatus.None)
            {
                return;
            }
            LoopListViewItem item = ScrollView_LoopListView.GetShownItemByItemIndex(dataSources.Count);
            if (item == null)
            {
                return;
            }
            LoopListViewItem item1 = ScrollView_LoopListView.GetShownItemByItemIndex(dataSources.Count-1);
            if (item1 == null)
            {
                return;
            }
            
            float x  = ScrollView_LoopListView.GetItemCornerPosInViewPort(item1,ItemCornerEnum.LeftBottom).x;
            if(x + ScrollView_LoopListView.ViewPortSize >= mLoadingTipItemWidth)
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
            if (ScrollView_LoopListView.ShownItemCount == 0)
            {
                return;
            }
            if (mLoadingTipStatus != LoadingTipStatus.None && mLoadingTipStatus != LoadingTipStatus.WaitRelease)
            {
                return;
            }
            LoopListViewItem item = ScrollView_LoopListView.GetShownItemByItemIndex(dataSources.Count);
            if (item == null)
            {
                return;
            }
            ScrollView_LoopListView.OnItemSizeChanged(item.ItemIndex);
            if (mLoadingTipStatus != LoadingTipStatus.WaitRelease)
            {
                return;
            }
            mLoadingTipStatus = LoadingTipStatus.WaitLoad;
            UpdateLoadingTip(item);
            RequestLoadMoreDataList(1);
        }        
        void UpdateLoadingTip(LoopListViewItem item)
        {
            if (item == null)
            {
                return;
            }
            ContestArenaViewChallengeLoading itemScript0 = item.gameObject.GetController<ContestArenaViewChallengeLoading>(this);
            if(itemScript0 == null)
            {
                return;
            }
            if (mLoadingTipStatus == LoadingTipStatus.None)
            {
                itemScript0.gameObject.SetActive(false);
                item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0);
            }
            else if (mLoadingTipStatus == LoadingTipStatus.WaitRelease)
            {
                itemScript0.gameObject.SetActive(true);
                itemScript0.IndexText.text = GameDocument.Instance.StrLib[7823];
                item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, mLoadingTipItemWidth);
            }
            else if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
            {
                itemScript0.gameObject.SetActive(true);
                itemScript0.IndexText.text = GameDocument.Instance.StrLib[7824];
                item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, mLoadingTipItemWidth);
            }
            else if (mLoadingTipStatus == LoadingTipStatus.Loaded)
            {
                itemScript0.gameObject.SetActive(true);
                itemScript0.IndexText.text = GameDocument.Instance.StrLib[8884];
                item.CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, mLoadingTipItemWidth);
            }
        }
        
        void OnDataSourceLoadMoreFinished()
        {
            if (ScrollView_LoopListView.ShownItemCount == 0)
            {
                return;
            }
            if (mLoadingTipStatus == LoadingTipStatus.WaitLoad)
            {
                mLoadingTipStatus = LoadingTipStatus.None;
                ScrollView_LoopListView.SetListItemCount(dataSources.Count + 1, false);
                ScrollView_LoopListView.RefreshAllShownItem();
            }
        }        
        
        enum LoadingTipStatus
        {
            None,
            WaitRelease,
            WaitLoad,
            Loaded,
        }
        #endregion   

#endif

        // public void OnUpdate()
        // {
        //     if (mIsWaitLoadingMoreData && mIsLoadedMoreData)
        //     {
        //         mIsWaitLoadingMoreData = false;
        //         mIsLoadedMoreData = false;
        //         OnDataSourceLoadMoreFinished();
        //     }      
        //     
        // }

        private void OnMessageUpdate(string ChannelId, string idx, string content,string playerName)
        {
#if CA_SCROLL_VIEW_TABLE
            if (ChannelId == ChatManager.LeiTaiIdx)
            {
                for (int i = 0; i < ScrollView_LoopListView.ShownItemCount; i++)
                {
                    var view = GetShownViewScreenByIndex(i);
                    if(view != null && view.GetViewPlyerById(idx) is ContestArenaViewPlayer player)
                    {
                        player.ShowChatBubble(view.ChatBubble, content);
                        break;
                    }
                }
            }
#endif
        }

        // #region 场景机器人聊天
        // private List<ContestArenaViewPlayer> robotList = new List<ContestArenaViewPlayer>();
        // private GPCommon.Timer robotTimer;
        // private float nextTime = 2;
        // private int repeatTimes = 0;
        // private async void RobotRandomChat()
        // {
        //     await Awaiters.NextFrame;
        //     await Awaiters.NextFrame;
        //     //找出所有机器人
        //     robotList.Clear();
        //     for (int i = 0; i < ScrollView_LoopListView.ShownItemCount; i++)
        //     {
        //         var view = GetShownViewScreenByIndex(i);
        //         if (view != null)
        //         {
        //             robotList = view.ScreenPlayers.FindAll(s => s != null && s.data.PlayerIdx.StartsWith("rb"));
        //             break;
        //         }
        //     }
        //     if(robotList.Count == 0)
        //     {
        //         return;
        //     }
        //     nextTime = Random.Range(2, 8);
        //     repeatTimes = 0;
        //     robotTimer = GPCommon.Timer.EndlessRepeat(1, () =>
        //     {
        //         repeatTimes += 1;
        //         if(repeatTimes >= nextTime)
        //         {
        //             //聊天处理
        //             ShowRobotChat();
        //             //重置随机时间
        //             nextTime = Random.Range(2, 8);
        //             repeatTimes = 0;
        //         }
        //     });
        // }
        //
        // private void ShowRobotChat()
        // {
        //     List<ContestArenaViewPlayer> chatlist = new List<ContestArenaViewPlayer>();
        //     int r = Random.Range(0, 3);
        //     for (int i = 0; i < r; i++)
        //     {
        //         RANDOMROBOT:
        //         var player = robotList[Random.Range(0, robotList.Count)];
        //         if (!chatlist.Contains(player))
        //         {
        //             chatlist.Add(player);
        //         }
        //         else
        //         {
        //             goto RANDOMROBOT;
        //         }
        //     }
        //     for (int i = 0; i < chatlist.Count; i++)
        //     {
        //         chatlist[i].ShowChatBubble("机器人聊天测试");      //语言模板
        //     }
        // }
        //
        // private void StopRobotChat()
        // {
        //     robotTimer.TryKill();
        // }
        // #endregion

        private void RefreshTableArrow()
        {
            LastPageBtn_ButtonEx.gameObject.SetActiveEx(currPage > 0);
            // NextPageBtn_ButtonEx.gameObject.SetActiveEx(currPage <= 0);
        }
        
        public void RevertUI()
        {
            mgr.ReqCrossArenaTablePage(currPage);
            OnCrossArenaChangeLevel();
        }
    }
}