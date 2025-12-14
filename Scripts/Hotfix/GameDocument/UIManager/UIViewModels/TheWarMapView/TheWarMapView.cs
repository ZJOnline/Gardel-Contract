using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TheWarMapView", EnumUIType.Window)]
    public partial class TheWarMapView : UIViewModelBase
    {
        private List<TheWarView_Minimap> m_runtimeMiniMapController = new List<TheWarView_Minimap>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);

            InitMinimapView(TheWarMapController.Instance);

            toggle_occ_Toggle.onValueChanged.Add(OnCellListToggleChanged);
            toggle_mark_Toggle.onValueChanged.Add(OnCellListToggleChanged);
            toggle_player_Toggle.onValueChanged.Add(OnCellListToggleChanged);
        }

        private void OnCellListToggleChanged(bool state)
        {
            if (state)
            {
                UpdateCellList();
                UpdatePlayerList();
            }
        }

        void InitMinimapView(TheWarMapController controller)
        {
            if (controller == null) return;

            MinimapTemplate.gameObject.SetActive(false);
            toggleTemplate_Toggle.gameObject.SetActive(false);

            foreach (var miniMapUI in m_runtimeMiniMapController)
            {
                miniMapUI.Dispose();
            }
            m_runtimeMiniMapController.Clear();

            foreach (var toggle in miniMapToggles_Toggle) toggle.gameObject.SetActiveEx(false);
            for (int i = 0; i < controller.miniMapDrawConfigList.Count; i++)
            {
                var conf = controller.miniMapDrawConfigList[i];
                if (miniMapToggles_Toggle.Count - 1 >= i)
                {
                    var toggle = miniMapToggles_Toggle[i];
                    toggle.gameObject.SetActiveEx(true);
                    //生成地图控件
                    var go = GameObject.Instantiate(MinimapTemplate.gameObject, MinimapTemplate.gameObject.transform.parent);
                    var miniUI = AddMissingController<TheWarView_Minimap>(go);
                    miniUI.InitMap(conf);
                    m_runtimeMiniMapController.Add(miniUI);

                    //生成地图切换Toggle
                    var rc = toggle.gameObject.GetComponent<ReferenceCollector>();
                    rc.Get<GameObject>("txtSelect").GetText().text = GameDocument.Instance.StrLib[conf.MapName];
                    rc.Get<GameObject>("txtNormal").GetText().text = GameDocument.Instance.StrLib[conf.MapName];
                    toggle.onValueChanged.Add((state) =>
                    {
                        miniUI.gameObject.SetActive(state);
                    });
                }
            }
        }

        protected override void OnShow()
        {
            if (TheWarMapController.Instance == null) return;

            ShowCurrentMapLayerMinimap();

            UpdateCellList();
            UpdatePlayerList();

            EventManager.Regist(ETModel.EventId.OnTheWarNewPlayerJoin, OnNewPlayerJoin);
            EventManager.Regist(ETModel.EventId.OnCameraSeeMapLayerChanged, ShowCurrentMapLayerMinimap);
            EventManager.Regist(EventId.SelfPlayerOccCellChanged, UpdateCellList);

        }

        private void ShowCurrentMapLayerMinimap()
        {
            for (int i = 0; i < m_runtimeMiniMapController.Count; i++)
            {
                var miniUI = m_runtimeMiniMapController[i];
                if (TheWarMapController.Instance.CurrentMiniMap == miniUI.Config)
                {
                    miniMapToggles_Toggle[i].isOn = true;
                    break;
                }
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnTheWarNewPlayerJoin, OnNewPlayerJoin);
            EventManager.UnRegist(ETModel.EventId.OnCameraSeeMapLayerChanged, ShowCurrentMapLayerMinimap);
            EventManager.UnRegist(EventId.SelfPlayerOccCellChanged, UpdateCellList);
        }

        private void OnNewPlayerJoin()
        {
            UpdatePlayerList();
        }

        private void UpdatePlayerList()
        {
            List<TheWarPlayerInfo> playerInfos = null;
            if (toggle_player_Toggle.isOn)
            {
                playerInfos = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetAllPlayerInfo();
            }

            if (playerInfos == null)
            {
                PlayerListView_LoopListView.gameObject.SetActiveEx(false);
            }
            else
            {
                PlayerListView_LoopListView.gameObject.SetActiveEx(true);
                PlayerListView_LoopListView.UpdateList<TheWarPlayerInfo, TheWarMapView_PlayerItem>(this, playerInfos);
            }
        }

        private void UpdateCellList()
        {
            List<UnityEngine.Vector2Int> cellList = null;
            if (toggle_occ_Toggle.isOn)
            {
                cellList = GameDocument.Instance.TheWarManager.Environment.SelfInfo.OwnedCells.ToList();
            }
            else if (toggle_mark_Toggle.isOn)
            {
                var env = GameDocument.Instance.TheWarManager.Environment;
                HashSet<Vector2Int> temp = new HashSet<Vector2Int>(GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.MarkedCellPos);
                temp.UnionWith(GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.DefaultMarkPos);
                cellList = temp.OrderBy(
                    pos =>
                    {
                        var cell = env.GetLogicCell(pos);
                        if (GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.IsDefaultMarkPos(pos))
                            return 0;
                        else return cell.CellLevel;
                    }).ToList();
            }

            if (cellList == null)
            {
                CellListView_LoopListView.gameObject.SetActiveEx(false);
            }
            else
            {
                CellListView_LoopListView.gameObject.SetActiveEx(true);
                CellListView_LoopListView.UpdateList(this, cellList,
                    (TheWarMapView_CellItem itemUI) =>
                    {
                        itemUI.CellType = toggle_mark_Toggle.isOn ? TheWarMapView_CellItem.CellTypeEnum.Mark : TheWarMapView_CellItem.CellTypeEnum.Occ;
                        itemUI.OnClickRemoveHandle = OnClickRemove;
                    });
            }
        }

        private async void OnClickRemove(TheWarMapView_CellItem sender)
        {
            if (sender.CellType == TheWarMapView_CellItem.CellTypeEnum.Mark)
            {
                if (await GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.RemoveMarkPos(sender.Pos))
                    UpdateCellList();
            }
            else if (sender.CellType == TheWarMapView_CellItem.CellTypeEnum.Occ)
            {
                var fh = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(sender.Pos) as LogicCell_FootHold;
                if (fh.IsRemoving)
                {
                    if (await fh.CancelGiveOcc())
                        UpdateCellList();
                }
                else
                {
                    if (await fh.GiveOcc())
                        UpdateCellList();
                }
            }
        }
    }
}
