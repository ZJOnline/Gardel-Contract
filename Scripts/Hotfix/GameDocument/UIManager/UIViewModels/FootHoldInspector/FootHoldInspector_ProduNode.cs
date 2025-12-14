using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class FootHoldInspector_ProduNode : UIControllerBase
    {
        [UIFieldInit("ItemLootTxt")]
        public Text ItemLootTxt;
        [UIFieldInit("ProduItemNode")]
        public UIControlPool produItemList;

        public void SetData(LogicCell_FootHold footHold)
        {
            _updateDropEquipUI(footHold);
            _updateProduItemUI(footHold);
        }

        private void _updateProduItemUI(LogicCell_FootHold footHold)
        {
            List<ProduDataStruct> list = new List<ProduDataStruct>();
            _addProduItemData(list, SupportIncomingTypeEnum.DoorPoint, footHold);
            _addProduItemData(list, SupportIncomingTypeEnum.HolyWater, footHold);
            _addProduItemData(list, SupportIncomingTypeEnum.WarGold, footHold);

            produItemList.UpdateList<ProduDataStruct, FootHoldInspector_ProduItem>(list);
        }

        private void _addProduItemData(List<ProduDataStruct> list, SupportIncomingTypeEnum type, LogicCell_FootHold fh)
        {
            var produValue = fh.GetIncomingPerHour(type, out float plusFactor);
            if (produValue > 0)
            {
                var data = new ProduDataStruct();
                data.produPerhour = produValue;
                data.type = type;
                data.plusFactor = plusFactor;
                list.Add(data);
            }
        }

        private void _updateDropEquipUI(LogicCell_FootHold dataContext)
        {
            var footHold = dataContext;

            var dropConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarDropItemConfig>()["id"][footHold.DropItemConfigId];
            if (dropConf == null)
            {
                ItemLootTxt.gameObject.SetActiveEx(false);
            }
            else
            {
                ItemLootTxt.gameObject.SetActiveEx(true);
                ItemLootTxt.text = GameDocument.Instance.StrLib[dropConf.dropdescrib];
            }
        }
    }
}
