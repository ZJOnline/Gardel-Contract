using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using static ETHotfix.TheWarUtils;
using System;

namespace ETHotfix
{

    public class TheWarGarrisonViewItem : UIControllerBase, ILoopListItem<Vector2Int>
    {
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("pos")]
        public UnityEngine.UI.Text pos_Text;
        [UIFieldInit("SelectNode")]
        public UnityEngine.UI.Image SelectNode;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("posGrid")]
        public ButtonEx posGrid_ButtonEx;
        [UIFieldInit("TheWarGarrisonItem")]
        public TheWarGarrisonItem GarrisonItem;
        [UIFieldInit("ProduInFoNode")]
        public FootHoldInspector_ProduNode ProduNode;
        [UIFieldInit("BuffPlusNode")]
        public TheWarBuffPlusDescribtor BuffDescribtor;
        [UIFieldInit("InspectBtn")]
        public Button InspectBtn;

        private Vector2Int curData;
        private LogicCell_FootHold info;
        private TheWarStationTroopsData theWarStationTroopsData;
        private Vector2Int SelectData;

        public void SetData(Vector2Int data)
        {
            curData = data;
            info = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(data) as LogicCell_FootHold;
            Name.text = info.GetCellNameWithLevel();
            pos_Text.text = data.ToString();
            theWarStationTroopsData = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetStationTroopInfo(data);
            SetPetData();
            Select(SelectData);
        }

        private void SetPetData()
        {
            var pet = theWarStationTroopsData.GetStationPet();
            GarrisonItem.PoolSetData(pet);
            ProduNode.SetData(info);
            BuffDescribtor.SetData(info);
        }

        private void ClickItem(TheWarPetInfo petDisplay)
        {
            EventManager.Dispatch(ETModel.EventId.OnTheWarGarrisonSelectChanged, curData);
            var theWarPets = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetPoolInfo();
            var ui = GameDocument.Instance.UIManager.ShowUI<TheWarPetSelector>();
            var pets = theWarPets.Where(s => s.HasPetData).Select(s => s.ToDisplayData()).ToList();
            ui.BeginSelect(
                pets,
                async (selectPet) =>
                {
                    if (selectPet is TheWarPetDisplay warPetDisplay)
                    {
                        await theWarStationTroopsData.BeginPutPet(warPetDisplay.RawData);
                    }
                }, false, info);
            ui.SetUIReplace(false);
        }

        private void RefreshPet(object obj)
        {
            if (obj == theWarStationTroopsData)
            {
                SetPetData();
            }
        }

        public void Select(object data)
        {
            if (data != null)
            {
                SelectData = (Vector2Int)data;
                SelectNode.gameObject.SetActive(SelectData == curData);
            }
        }

        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(() =>
            {
                EventManager.Dispatch(ETModel.EventId.OnTheWarGarrisonSelectChanged, curData);
            });
            EventManager.Regist(ETModel.EventId.StationTroopsInfoChanged, RefreshPet);
            EventManager.Regist(ETModel.EventId.OnTheWarGarrisonSelectChanged, Select);

            posGrid_ButtonEx.onClick.Add(() =>
            {
                TheWarMapController.Instance.CameraJumpToTile(curData);

            });

            GarrisonItem.action = ClickItem;
            InspectBtn.onClick.Add(OnClickInspect);
        }

        private void OnClickInspect()
        {
            GameDocument.Instance.UIManager.ShowUI<FootHoldInspector>().SetData(info);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.StationTroopsInfoChanged, RefreshPet);
            EventManager.UnRegist(ETModel.EventId.OnTheWarGarrisonSelectChanged, Select);
        }
    }
}
