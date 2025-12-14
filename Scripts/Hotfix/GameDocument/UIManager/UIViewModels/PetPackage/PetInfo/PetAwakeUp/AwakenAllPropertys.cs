using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    /// <summary>
    /// 查看觉醒的所有属性
    /// </summary>
    [UIViewModel("AwakenAllPropertys", EnumUIType.Window)]
    public partial class AwakenAllPropertys : UIViewModelBase
    {
        PetViewManager manager;
        List<PetProperty> needShowProperts = new List<PetProperty> { PetProperty.Attack, PetProperty.Defensive, PetProperty.Health };
        Dictionary<int, int> basepropertDic = new Dictionary<int, int>();
        List<AwakeChangeData> awakeChangeDatas = new List<AwakeChangeData>();
        Dictionary<int, int> propertyDic = new Dictionary<int, int>();
        protected override void OnAwake()
        {
            foreach (var it in needShowProperts)
            {
                basepropertDic.Add((int)it, 0);
            }
            manager = GameDocument.Instance.PetViewManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(PetInfo petInfo)
        {
            bool isAwaken = false;//是否觉醒
            foreach (var it in needShowProperts)
            {
                int value = PetAwakeUpCalculator.GetAwakeBaseProperty(petInfo.petProto, it);
                basepropertDic[(int)it] = value;
                if (value > 0)
                    isAwaken = true;
            }
            awakeChangeDatas.Clear();
            propertyDic.Clear();
            layout_UIControlPool.gameObject.SetActive(isAwaken);
            if (!isAwaken)
            {
                return;
            }

            foreach (var it in manager.PetAwakenLogic.PetAwakeUpProperties)
            {
                if (it.Key.x == (int)PetProperty.AllMainProp && it.Key.y == petInfo.PetConfig.propertymodel && it.Key.z <= petInfo.UpLvl)
                {
                    foreach (var property in it.Value.addpercentage)
                    {
                        var key = property[0];
                        if (!propertyDic.ContainsKey(key))
                        {
                            propertyDic.Add(key, 0);
                        }
                        propertyDic[key] += property[1];
                    }

                }
            }
            var cfg = manager.PetAwakenLogic.GetAwakeCfg((int)PetProperty.AllMainProp, petInfo.UpLvl, petInfo.PetConfig.propertymodel);
            foreach (var type in needShowProperts)
            {
                int key = (int)type;
                int baseNumber = basepropertDic[key];

                int singleLvl = petInfo.petProto.GetPetAwakeLvl(key);

                int precentageType = 0;
                switch (type)
                {
                    case PetProperty.Attack:
                        precentageType = (int)PetProperty.ExtendAttackRate;
                        break;
                    case PetProperty.Defensive:
                        precentageType = (int)PetProperty.ExtendDefenceRate;
                        break;
                    case PetProperty.Health:
                        precentageType = (int)PetProperty.ExtendHealthRate;
                        break;
                }
                int percenttage = propertyDic.ContainsKey(precentageType) ? propertyDic[precentageType] : 0;
                int fixAddtion = propertyDic.ContainsKey(key) ? propertyDic[key] : 0;
                
                AwakeChangeData data = new AwakeChangeData() { AwakeLvl = singleLvl,FixAddtion = fixAddtion, PercentageAddtion = percenttage,AwakeType = key,BaseProperty = baseNumber, UpLvl = petInfo.UpLvl };
                awakeChangeDatas.Add(data);
            }
            layout_UIControlPool.UpdateList<AwakeChangeData, AwakeChangeItem>(awakeChangeDatas);
        }
    }
}