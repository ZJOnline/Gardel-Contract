using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using SuperScrollView;
using Excel;

namespace ETHotfix
{
    [UIViewModel("TrainingReportAllView", EnumUIType.Window)]
    public partial class TrainingReportAllView : UIViewModelBase
    {
        TrainingManager manager => GameDocument.Instance.TrainingManager;
        List<object> currentList = null;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            manager.action_UpdateReprotAll += OnUpdateUI;
            UpdateList(true);
        }

        protected override void OnHide()
        {
            manager.action_UpdateReprotAll -= OnUpdateUI;
        }

        private void OnUpdateUI()
        {
            UpdateList(false);
        }

        private void UpdateList(bool repos)
        {
            currentList = manager.ReportDataList;
            if (!ScrollView_LoopListView.IsInited)
            {
                ScrollView_LoopListView.InitListView(currentList.Count, OnGetItemByIndex);
            }
            else
            {
                ScrollView_LoopListView.SetListItemCount(currentList.Count, repos);
                ScrollView_LoopListView.RefreshAllShownItem();
            }
        }

        LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
        {
            if (index < 0 || index >= currentList.Count)
            {
                return null;
            }
            var data = currentList[index];
            if(data == null)
            {
                return null;
            }
            else if(data is TrainingReportData reportdata)
            {
                LoopListViewItem item = listView.NewListViewItem("TRAItem");
                TRAItem controller = item.gameObject.GetController<TRAItem>(this);
                controller.SetData(reportdata);
                return item;
            }
            else if(data is TrainingMap map)
            {
                LoopListViewItem item = listView.NewListViewItem("TRAItemDetial");
                TRAItemDetail controller = item.gameObject.GetController<TRAItemDetail>(this);
                controller.SetData(map);
                return item;
            }
            else
            {
                return null;
            }
        }
    }
}
