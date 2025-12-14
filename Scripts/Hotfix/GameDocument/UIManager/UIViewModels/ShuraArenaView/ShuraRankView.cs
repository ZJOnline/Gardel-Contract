using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ShuraRankView", EnumUIType.Window)]
    public partial class ShuraRankView : UIViewModelBase
    {

        ShuraArenaManager manager => GameDocument.Instance.ShuraArenaManager;

        private List<MagicThronRank> CurrentList = new List<MagicThronRank>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {

        }

        protected override void OnHide()
        {
            CurrentList.Clear();
        }

        public void InitTab(int areaId = -1)
        {
            //toggle处理
            ToggleGroup_UIControlPool.ReleaseAll();
            CommTab tab = null;
            //tab = ToggleGroup_UIControlPool.GetItem<CommTab>();
            //tab.SetChangeCall(OnToggleChange, 0, areaId == -1);
            //tab.SetLabel(GameDocument.Instance.StrLib[1871028], "#9D9089", "#FFC17F");
            //if (manager.SpecialData.ArenaInfo != null)
            //{
            //    tab = ToggleGroup_UIControlPool.GetItem<CommTab>();
            //    tab.SetChangeCall(OnToggleChange, manager.SpecialData.Floor, areaId == -1 ? true : manager.SpecialData.Floor == areaId);
            //    tab.SetLabel(manager.GetAreaName(manager.SpecialData.Floor), "#9D9089", "#FFC17F");
            //}
            //else if (areaId == -1)
            //{
            //    areaId = 2;
            //}
            //var datadic = manager.DataDic;
            //foreach (var item in datadic)
            //{
            //    tab = ToggleGroup_UIControlPool.GetItem<CommTab>();
            //    tab.SetChangeCall(OnToggleChange, item.Value.Floor, item.Value.Floor == areaId);
            //    tab.SetLabel(manager.GetAreaName(item.Value.Floor), "#9D9089", "#FFC17F");
            //}
            //设置默认UI
            ScrollView_LoopListView.UpdateList<MagicThronRank, ShuraRankItem>(this, CurrentList);
            SelfRank.SetData(null);
        }

        private void OnToggleChange(CommTab tab)
        {
            if (tab.IsOn && tab.CurIn != -1)
            {
                Debug.Log("选择了区域:" + tab.CurIn);
                //请求数据
                ShowRankData(tab.CurIn);
            }
        }

        private async void ShowRankData(int area)
        {
            var request = await manager.Send_CS_MagicThronRank(area);
            CurrentList = request.Rank.ToList();
            ScrollView_LoopListView.UpdateList<MagicThronRank, ShuraRankItem>(this, CurrentList, (item) =>
            {
                item.ShowAwards(area);
            });
            //SelfRank.SetData(request.MyRank);
            SelfRank.ShowAwards(area);
        }
    }
}
