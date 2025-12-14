using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using ETModel.Proto;
using Excel;

namespace ETHotfix
{
    public class TheWarBuffPlusDescribtor : UIControllerBase
    {
        [UIFieldInit("PoolControl")]
        public ETHotfix.UIControlPool PoolControl;

        public void SetData(LogicCell_FootHold dataContext, WarPetData stationPet = null)
        {
            List<TheWarStationBuffItem.BuffData> list = new List<TheWarStationBuffItem.BuffData>();
            Excel.TheWarGridStationConfig conf = null;
            int petId = 0;
            if (stationPet == null)
            {
                conf = dataContext.GetStationConfig();
                if (dataContext.StationTroopPet != null)
                {
                    petId = dataContext.StationTroopPet.Id;
                }
            }
            else
            {
                conf = GameDocument.Instance.TheWarManager.Environment.GetStationConfig(dataContext.StationConfigID, stationPet.PetQuality);
                petId = stationPet.PetCfgId;
            }

            if (conf != null)
            {
                //添加公共buff
                var buffData = new TheWarStationBuffItem.BuffData
                { PlusValue = conf.buffplusparam, RaceType = PetType.All, BuffDesStr = conf.buffdescrib };
                list.Add(buffData);

                //添加种族buff
                var petConf = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petId];
                if (petConf != null)
                {
                    var stationPetType = petConf.pettype;
                    var raceBuffData = new TheWarStationBuffItem.BuffData
                    { RaceType = (PetType)stationPetType, BuffDesStr = conf.buffdescrib };
                    foreach (var buffInfo in conf.racebuffplusparam)
                    {
                        if (buffInfo[0] == stationPetType)
                        {
                            raceBuffData.PlusValue = buffInfo[1];
                            break;
                        }
                    }
                    list.Add(raceBuffData);
                }

            }
            PoolControl.UpdateList<TheWarStationBuffItem.BuffData, TheWarStationBuffItem>(list);
        }

    }
}
