using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("StoneRiftWorldView", EnumUIType.Page)]
    public partial class StoneRiftWorldView : UIViewModelBase
    {

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;



        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(OnClick_Back);
            ButtonRefresh_ButtonEx.onClick.Add(OnClick_Refresh);
        }

        protected override void OnShow()
        {
            InitUI();
        }

        private void InitUI()
        {
            var mapcfg = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMap>()["id"][manager.WorldMapId];
            TextArea_LocalizationTextEx.text = GameDocument.Instance.StrLib[mapcfg.worldname];
            TextStealNum.text = string.Format(GameDocument.Instance.StrLib[1001853]/*"今日偷取次数  <color=#ffe99e>{0}</color>/{1}"*/, manager.StoneConfig.canstealtime - manager.StealTime_Free, manager.StoneConfig.canstealtime);
            StoneNodes.SetPosMode(manager.WorldMapId, manager.WorldMapDic.Values.ToList());
        }

        private void OnClick_Back()
        {
            manager.QuitWorldMap();
            Hide();
            GameDocument.Instance.UIManager.ShowUI<StoneRiftView>();
        }

        private async void OnClick_Refresh()
        {
            var vipconfig = manager.VipConfig;
            if (manager.RefreshTime_Free < manager.StoneConfig.worldmaprefreshtime + manager.RefreshTime_Buy)
            {
                var b = await manager.Send_CS_RefreshStoneRiftWorldMap();
                if (b)
                {
                    InitUI();
                }
            }
            else if (manager.RefreshTime_Buy < vipconfig.stonrriftrefreshlimitbuy)
            {
                int buytime = vipconfig.stonrriftrefreshlimitbuy - manager.RefreshTime_Buy;
                //可购买
                MessageBox.Invoke(GameDocument.Instance.StrLib[1001856]/*"购买刷新次数"*/, string.Format(GameDocument.Instance.StrLib[1001857]/*"今日矿区免费刷新次数已用完，还可以购买{0}次刷新次数，是否购买?"*/, buytime),
                    MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, async (result) =>
                {
                    if (result == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        var b = await manager.Send_CS_BuyWorldMapRefreshTime();
                        if (b)
                        {
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[898]);
                        }
                    }
                });
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001858]/*"今日刷新次数已用完"*/);
            }
        }
    }
}
