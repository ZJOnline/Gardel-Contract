using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using static GPPlatform.ServerList;
using System.Linq;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("ServerListView", EnumUIType.Window)]
    public partial class ServerListView : UIViewModelBase
    {
        private enum ServerTab
        {
            My,
            Recommend,
            All,
        }

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => Hide());
            MyToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(MyToggle_Toggle);
                }
            });
            ReToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(ReToggle_Toggle);
                }
            });
            AllToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(AllToggle_Toggle);
                }
            });
        }

        protected override void OnShow()
        {
            MyToggle_Toggle.isOn = true;
            onValueChanged(MyToggle_Toggle);
            UpdataListView(ServerTab.My);
        }

        private void UpdataListView(ServerTab serverTab)
        {
            IEnumerable<ServerInfo> list = null;
            switch (serverTab)
            {
                case ServerTab.My:
                    if (!LoginManager.ServerIndex.Equals(string.Empty))
                    {
                        list = GameDocument.Instance.LoginManager.serverLists.Where(s => s.serverIndex == LoginManager.ServerIndex);
                    }
                    break;
                case ServerTab.Recommend:
                    list = GameDocument.Instance.LoginManager.serverLists.Where(s =>
                    {
                        int recommend = 0;
                        if (int.TryParse(s.recommend, out recommend))
                        {
                            return (recommend & 2) == 2;
                        }
                        else
                        {
                            return false;
                        }
                    }).ToList();
                    break;
                default:
                    list = GameDocument.Instance.LoginManager.serverLists;
                    break;
            }

            List<ServerInfo> serverList = list == null ? new List<ServerInfo>() : list.OrderByDescending(s => s.GetServerListW()).ToList();

            ScrollView_LoopListView.UpdateList<ServerInfo, ServerInfoItem>(this, serverList, (item) =>
            {
                item.action = ServerInfoItemOnClick;
            });

        }

        private void ServerInfoItemOnClick(ServerInfoItem serverInfoItem)
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<LoginView>();
            if (view != null)
            {
                view.RefreshServerInfo(serverInfoItem.CurData);
            }
            Hide();
        }

        private void onValueChanged(Toggle toggle)
        {
            MyLabel.gameObject.SetActive(toggle == MyToggle_Toggle);
            if (toggle == MyToggle_Toggle)
            {
                UpdataListView(ServerTab.My);
            }
            ReLabel.gameObject.SetActive(toggle == ReToggle_Toggle);
            if (toggle == ReToggle_Toggle)
            {
                UpdataListView(ServerTab.Recommend);
            }
            AllLabel.gameObject.SetActive(toggle == AllToggle_Toggle);
            if (toggle == AllToggle_Toggle)
            {
                UpdataListView(ServerTab.All);
            }
        }
    }

}

