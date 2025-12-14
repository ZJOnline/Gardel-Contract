using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TheWarGarrisonView", EnumUIType.Window)]
    public partial class TheWarGarrisonView : UIViewModelBase
    {
        public Vector2Int CurrentSelect { get; private set; }

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_Option_ButtonEx.onClick.Add(OnClickOption);
            EventManager.Regist(ETModel.EventId.OnTheWarGarrisonSelectChanged, OnSelectChanged);
            EventManager.Regist(ETModel.EventId.StationTroopsInfoChanged, RefreshPet);
        }

        private void RefreshPet(object station_Obj)
        {
            if (station_Obj is TheWarStationTroopsData stationTroop)
            {
                if (stationTroop.CellPos == CurrentSelect)
                {
                    OnSelectChanged(CurrentSelect);
                }
            }
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.OnTheWarGarrisonSelectChanged, OnSelectChanged);
            EventManager.UnRegist(ETModel.EventId.StationTroopsInfoChanged, RefreshPet);
        }

        private void OnSelectChanged(object cellPos_obj)
        {
            if (cellPos_obj is Vector2Int cellPos)
            {
                CurrentSelect = cellPos;
                var station = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetStationTroopInfo(CurrentSelect);
                if (station != null && station.IsAnyPetStation)
                    Btn_OptionTxt.text = GameDocument.Instance.StrLib[4122];//取消驻防
                else
                    Btn_OptionTxt.text = GameDocument.Instance.StrLib[8665];//一键驻防
            }
        }

        public async void OnClickOption()
        {
            var station = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetStationTroopInfo(CurrentSelect);
            if (station != null && station.IsAnyPetStation)
                await station.ClearStationPet();
            else
                await OneKeyStationPet();
        }

        /// <summary> 一键驻防 </summary>
        /// <returns></returns>
        private async ETTask OneKeyStationPet()
        {
            //排序筛选所有可以驻防的格子
            List<TheWarStationTroopsData> stations = new List<TheWarStationTroopsData>();
            foreach (var pos in list)
            {
                var stationData = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetStationTroopInfo(pos);
                if (stationData != null && !stationData.IsAnyPetStation)
                {
                    stations.Add(stationData);
                }
            }
            stations = stations.OrderByDescending(s => GetOneKeyStationOrderWeight(s)).ToList();
            if (stations.Count == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[8666]);
                return;
            }
            //排序筛选所有可以驻防的宠物
            var theWarPets = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetPoolInfo();
            var teamManager = GameDocument.Instance.TheWarManager.Environment.TeamManager;
            theWarPets = theWarPets.Where(s => s.HasPetData && !s.IsResident && teamManager.GetPetInTeam(s) == ETModel.Proto.WarTeamType.WttNull).OrderByDescending(p => p.Rarity).ToList();
            if (theWarPets.Count == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[8667]);
                return;
            }
            int count = Mathf.Min(stations.Count, theWarPets.Count);

            CS_StationTroops request = new CS_StationTroops();
            for (int i = 0; i < count; i++)
            {
                var station = stations[i];
                var pet = theWarPets[i];
                request.TroopsInfo.Add(
                    new StationTroopsInfo
                    {
                        CellPos = new ETModel.Proto.Position { X = station.CellPos.x, Y = station.CellPos.y },
                        PetIdx = pet.InsId
                    });
            }
            await MessageSendHelper.CsStationtroops(request);
        }

        private int GetOneKeyStationOrderWeight(TheWarStationTroopsData stationData)
        {
            int score = 0;
            var hostCell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(stationData.CellPos) as LogicCell_FootHold;
            if (hostCell == null) return score;

            if (hostCell.HasTag(ETModel.Proto.WarCellTagFlag.WctfFortress)) score += 1000;
            if (hostCell.HasTag(ETModel.Proto.WarCellTagFlag.WctfHolyWaterMine)) score += 100;
            if (hostCell.HasTag(ETModel.Proto.WarCellTagFlag.WctfOpenDoorMine)) score += 100;
            if (hostCell.HasTag(ETModel.Proto.WarCellTagFlag.WctfWarGoldMine)) score += 100;
            score += hostCell.CellLevel;

            return score;
        }

        public List<Vector2Int> list = new List<Vector2Int>();

        protected override void OnShow()
        {
            TheWarEnvironment environment = GameDocument.Instance.TheWarManager.Environment;
            list = new List<Vector2Int>();
            foreach (var item in environment.SelfInfo.OwnedCells)
            {
                if (environment.GetLogicCell(item) is LogicCell_FootHold _FootHold && _FootHold.CanStationTroop)
                {
                    list.Add(item);
                }
            }
            NoItemTip.gameObject.SetActive(list.Count == 0);
            Btn_Option_ButtonEx.gameObject.SetActiveEx(list.Count > 0);
            LoopListScrollView_LoopListView.gameObject.SetActive(list.Count > 0);
            if (list.Count > 0)
            {
                LoopListScrollView_LoopListView.UpdateList<Vector2Int, TheWarGarrisonViewItem>(this, list);
                LoopListScrollView_LoopListView.MovePanelToItemIndex(0, 0);
            }

            OnSelectChanged(CurrentSelect);
        }

        public void SetData(Vector2Int vector2Int)
        {
            var index = list.IndexOf(vector2Int);
            LoopListScrollView_LoopListView.MovePanelToItemIndex(index, 0);
            EventManager.Dispatch(ETModel.EventId.OnTheWarGarrisonSelectChanged, vector2Int);
        }
    }
}
