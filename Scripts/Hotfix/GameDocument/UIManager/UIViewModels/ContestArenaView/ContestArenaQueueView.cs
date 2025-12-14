using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ContestArenaQueueView", EnumUIType.Window)]
    public partial class ContestArenaQueueView : UIViewModelBase
    {
        // private List<int> dataSource = new List<int>();
        // private List
        private ContestArenaManager mgr;
        private int currTablePage;
        private IList<CrossArenaOneInfo> queueTables;

        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            QueueExitBtn_ButtonEx.onClick.AddListener(OnClickQueueExit);
            QueueJoinBtn_ButtonEx.onClick.AddListener(OnClickQuick);
            Content1LastPageBtn_ButtonEx.onClick.AddListener(OnClickLastPage);
            Content1NextPageBtn_ButtonEx.onClick.AddListener(OnClickNextPage);
            
            Toggle1_Toggle.onValueChanged.AddListener(OnToggleChanged);
            Toggle2_Toggle.onValueChanged.AddListener(OnToggleChanged);
            Content1NotFullToggle.onValueChanged.AddListener(OnToggleNotFullChanged);
            mgr = GameDocument.Instance.ContestArenaManager;
            
            if (mgr.QueueTableTempDataSource == null)
            {
                mgr.QueueTableTempDataSource = new List<CrossArenaOneInfo>();
            }            
        }

        protected override void OnShow()
        {
            mgr.OnCrossArenaTableInfo += OnCrossArenaTableInfo;
            mgr.OnCrossArenaQueueAll += OnCrossArenaQueueAll;
            mgr.OnCrossArenaInfo += OnCrossArenaInfo;
            mgr.OnCrossArenaQueuePage += OnCrossArenaQueuePage;
            Toggle1_Toggle.isOn = true;
            OnToggleChanged(true);
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaTableInfo -= OnCrossArenaTableInfo;
            mgr.OnCrossArenaQueueAll -= OnCrossArenaQueueAll;
            mgr.OnCrossArenaInfo -= OnCrossArenaInfo;
            mgr.OnCrossArenaQueuePage -= OnCrossArenaQueuePage;

            mgr.ReqCrossArenaLeaveQueuePanel();
        }
        
        private void RefreshTableData()
        {
            if (queueTables == null)
            {
                return;
            }
            
            mgr.QueueTableTempDataSource.Clear();
            for (int i = 0; i < queueTables.Count; i++)
            {
                var tableInfo = queueTables[i];
                if (Content1NotFullToggle.isOn && tableInfo.IsQueueFull())
                {
                    continue;
                }

                mgr.QueueTableTempDataSource.Add(tableInfo);
            }
        }
        private void RefreshTableUI(bool restPos=true)
        {
            // RefreshTableData();
            RefreshWaitingStatusUI();
            
            Content1ScrollView_LoopListView.UpdateList<CrossArenaOneInfo, ContestArenaQueueViewTableItem>(this,
                mgr.QueueTableTempDataSource,null,restPos);
        }

        private void RefreshQueueUI()
        {
            RefreshWaitingStatusUI();
            
            Content2ScrollView_LoopListView.UpdateList<CrossArenaQueue, ContestArenaQueueViewQueueItem>(this,
                mgr.SceneFightPlayer);            
        }
        private void OnCrossArenaTableInfo(IList<CrossArenaOneInfo> infos)
        {
            if (Toggle1_Toggle.isOn)
            {
                for (int i = 0; i < mgr.QueueTableTempDataSource.Count; i++)
                {
                    var tableInfo = mgr.QueueTableTempDataSource[i];
                    if (mgr.TempTableInfos.TryGetValue(tableInfo.TableId,out var ti))
                    {
                        mgr.QueueTableTempDataSource[i] = ti;
                    }
                }
                RefreshTableUI(false);
            }
            RefreshWaitingStatusUI();
        }

        private void OnCrossArenaQueueAll()
        {
            RefreshQueueUI();          
        }

        private void OnCrossArenaInfo()
        {
            RefreshWaitingStatusUI();
        }
        
        private void OnCrossArenaQueuePage(SC_CrossArenaQueuePanel msg)
        {
            currTablePage = msg.TotalPage;
            queueTables = msg.Tables;
            RefreshTableData();
            RefreshTableUI();
        }
        
        private void RefreshWaitingStatusUI()
        {
            if (mgr.CrossArenaInfo.QueId > 0 || mgr.CrossArenaInfo.TableId > 0)
            {
                WaitingStatus.gameObject.SetActiveEx(true);
                QueueExitBtn_ButtonEx.gameObject.SetActiveEx(true);
                QueueJoinBtn_ButtonEx.gameObject.SetActiveEx(false);
                // var round = mgr.GetMatchingRound();
                var time = mgr.GetMatchingTime();
                // WaitingRoundText.text = round.ToString();
                WaitingTimeText.text = GameDocument.Instance.StrLib[3491].Format(time);
            }
            else
            {
                QueueExitBtn_ButtonEx.gameObject.SetActiveEx(false);
                QueueJoinBtn_ButtonEx.gameObject.SetActiveEx(true);
                WaitingStatus.gameObject.SetActiveEx(false);
            }

        }

        private void OnClickQueueExit()
        {
            mgr.ReqCrossArenaAttack(-1,OnExitSuccess);
        }
        
        private void OnToggleChanged(bool isOn)
        {
            if(isOn == false) return;
            
            RefreshWaitingStatusUI();
            
            if (Toggle1_Toggle.isOn)
            {
                mgr.ReqCrossArenaQueuePage(currTablePage);
            }else if (Toggle2_Toggle.isOn)
            {
                mgr.ReqCrossArenaQueAll();
                // RefreshQueueUI();
            }
        }

        private void OnToggleNotFullChanged(bool isOn)
        {
            RefreshTableUI();
        }

        private void OnClickQuick()
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneMatchArenaLeiTai1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队
                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
                });
                return;
            }

            mgr.ReqCrossArenaAttack(0, OnQuickSuccess);            
        }

        private void OnClickLastPage()
        {
            if (currTablePage == 0)
            {
                return;
            }

            mgr.ReqCrossArenaQueuePage(currTablePage - 1);
        }

        private void OnClickNextPage()
        {
            mgr.ReqCrossArenaQueuePage(currTablePage + 1);
        }

        private void OnExitSuccess()
        {
            TipsView.ShowTipsView(82014);
            RefreshWaitingStatusUI();            
        }
        private void OnQuickSuccess()
        {
            TipsView.ShowTipsView(8884);
            // RefreshWaitingStatusUI();
        }        
    }
}