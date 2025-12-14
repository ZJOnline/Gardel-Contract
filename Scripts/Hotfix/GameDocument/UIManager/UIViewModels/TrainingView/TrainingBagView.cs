using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("TrainingBagView", EnumUIType.Window)]
    public partial class TrainingBagView : UIViewModelBase
    {
        private TrainingManager mgr;

        private List<TrainingBuffData> buffDataList = new List<TrainingBuffData>();
        /// <summary>
        /// {pettype:[属性加成]}
        /// </summary>
        private Dictionary<PetType, List<TrainingBuffData>> buffPetTypes = new Dictionary<PetType, List<TrainingBuffData>>();
        // List<TrainBagItemData> sourceDataList = new List<TrainBagItemData>();
        // private Dictionary<int, TrainingBuffData> buffDictByPropId = new Dictionary<int, TrainingBuffData>();
        private TrainBagItemData currentItemData;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            Btn_Close.onClick.AddListener(Hide);
            Btn_OK_ButtonEx.onClick.AddListener(Hide);
        }

        protected override void OnShow()
        {
            mgr.OnTrainBagInfo += OnTrainBagInfo;
            
            mgr.ReqTrainBagInfo();
        }
        
        // private void RefreshBuff()
        // {
        //     // buffDataList.Clear();
        //     // buffDictByPropId.Clear();
        //     buffPetTypes.Clear();
        //     foreach (var useBuff in mgr.GetUseItems())
        //     {
        //         foreach (var buffData in useBuff.Value.BuffDatas)
        //         {
        //             // TrainingBuffData data = null;
        //             // if (!buffDictByPropId.TryGetValue(buffData.PropId, out data))
        //             // {
        //             //     data = new TrainingBuffData();
        //             //     data.PropId = buffData.PropId;
        //             //     data.IsPer = buffData.IsPer;
        //             //     data.Value = 0.0f;
        //             //     buffDictByPropId.Add(buffData.PropId,data);
        //             // }
        //             //
        //             // data.UseCount += 1;
        //             // data.Value += buffData.Value;
        //
        //             List<TrainingBuffData> buffProps;
        //             if (!buffPetTypes.TryGetValue(useBuff.Value.BuffPetType, out buffProps))
        //             {
        //                 buffProps = new List<TrainingBuffData>();
        //                 buffPetTypes.Add(useBuff.Value.BuffPetType,buffProps);
        //             }
        //
        //             bool merged = false;
        //             for (int i = 0; i < buffProps.Count; i++)
        //             {
        //                 var prop = buffProps[i];
        //                 if (prop.PropId == buffData.PropId && prop.IsPer == buffData.IsPer)
        //                 {
        //                     prop.Value += buffData.Value;
        //                     prop.UseCount += 1;
        //                     merged = true;
        //                 }
        //             }
        //
        //             if (!merged)
        //             {
        //                 var newClone = buffData.Clone();
        //                 newClone.UseCount = 1;
        //                 newClone.BuffPetType = useBuff.Value.BuffPetType;
        //                 buffProps.Add(newClone);
        //             }
        //         }
        //     }
        //
        //     // foreach (var buffData in buffDictByPropId)
        //     // {
        //     //     buffDataList.Add(buffData.Value);
        //     // }
        //
        //     // buffDataList.Clear();;
        //     // foreach (var buff in buffPetTypes)
        //     // {
        //     //     for (int i = 0; i < buff.Value.Count; i++)
        //     //     {
        //     //         var data = buff.Value[i];
        //     //         buffDataList.Add(data);
        //     //     }
        //     // }
        //     // buffDataList = buffDictByPropId.Values.ToList();
        //
        //     // ScrollView_LoopListView.UpdateList<TrainingBuffData, TrainingBagViewBuffItem>(this, buffDataList);
        //     // TopBuffs_UIControlPool.UpdateList<TrainingBuffData,TrainingBagViewBuffItem>(buffDataList);
        //     
        //     // EmptyBuffTip.gameObject.SetActiveEx(buffDataList.Count == 0);
        // }

        private void RefreshBag()
        {
            // var sourceDataList = mgr.TrainBagInfo.Bag.Item.ToList();
            Content_UIControlPool.UpdateList<TrainBagItemData,TrainingBagViewBagItem>(mgr.TrainBagItemList,(
                item =>
                {
                    item.OnUseItem = OnUseItem;
                    item.OnCancelItem = OnCancelItem;
                } ));
            
            EmptyItemTip.gameObject.SetActiveEx(mgr.TrainBagItemList.Count == 0);
        }

        private void OnCancelItem(TrainingBagViewBagItem bagItem, TrainBagItemData itemData)
        {
            // 0buff 1魔灵 2宝箱
            switch (itemData.ItemData.Type)
            {
                case 0:
                    if (!mgr.CancelUseItemOfBag(itemData.ItemData.ItemId))
                    {
                        return;
                    }
                    RefreshAll();
                    break;
            }
        }

        private void OnUseItem(TrainingBagViewBagItem bagItem, TrainBagItemData itemData)
        {
            currentItemData = itemData;
            // 0buff 1魔灵 2宝箱
            switch (itemData.ItemData.Type)
            {
                case 0:
                    if (!mgr.UseItemOfBag(itemData.ItemData.ItemId,itemData.Id))
                    {
                        bagItem.SetUseStatus(false);
                        return;
                    }
                    RefreshAll();
                    break;
                case 1:
                    mgr.ReqTrainHelpPetInfos(0,itemData.ItemData.ItemId,OnHelpPetInfos);
                    break;
                default:
                    mgr.ReqTrainUseItem(itemData.ItemData.ItemId);
                    break;
            }
        }

        private void RefreshAll()
        {
            RefreshBag();
            // RefreshBuff();            
        }
        
        private void OnTrainBagInfo()
        {
            RefreshAll();
        }

        private void OnHelpPetInfos(PatrolChamber petInfo)
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PatrolGetPetView>();
            view.SetPetInfos(petInfo);
            view.ClickSureCallback = (eventIdx) => { mgr.ReqTrainUseItem(currentItemData.ItemData.ItemId, (int) eventIdx); };
        }
        
        protected override void OnHide()
        {
            mgr.OnTrainBagInfo -= OnTrainBagInfo;
            mgr.ReqTrainUseBuff();
        }
    }
}