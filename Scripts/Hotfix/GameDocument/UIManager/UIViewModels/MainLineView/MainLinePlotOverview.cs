using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("MainLinePlotOverview", EnumUIType.Window)]
    public partial class MainLinePlotOverview : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        public void SetData(List<int> KeyNodeList)
        {
            Grid_UIControlPool.UpdateList<int, MainLinePlotOverviewItem>(KeyNodeList,(item)=>
            {
                item.action = (data) =>
                {
                    //GameDocument.Instance.UIManager.ShowUI<MainLinePlotTaskView>().SetData(data);
                    Hide();
                };
            });
        }
    }
}
