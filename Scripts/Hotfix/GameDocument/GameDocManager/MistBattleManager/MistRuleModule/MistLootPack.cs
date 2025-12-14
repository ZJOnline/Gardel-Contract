using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary> 迷雾森林战利品背包 </summary>
    public class MistLootPack
    {
        /// <summary> 携带信息 </summary>
        private Dictionary<int, LootCarryInfo> m_carryInfoDict = new Dictionary<int, LootCarryInfo>();
        /// <summary> 背包信息 </summary>
        private Dictionary<int, LootItem> m_packItemDict = new Dictionary<int, LootItem>();

        /// <summary> 获得携带信息 </summary>
        public IEnumerable<LootCarryInfo> GetCarryInfos()
        {
            return m_carryInfoDict.Values;
        }

        /// <summary> 获得背包道具 </summary>
        public IEnumerable<LootItem> GetAllItems()
        {
            return m_packItemDict.Values;
        }

        /// <summary> 获取背包道具数量 </summary>
        public int GetItemCount(int carryId)
        {
            m_packItemDict.TryGetValue(carryId, out LootItem value);
            return value == null ? default : value.Amount;
        }

        /// <summary> 检查指定道具是否已经达到携带上限 </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public bool CheckLimited(int carryId)
        {
            m_carryInfoDict.TryGetValue(carryId, out LootCarryInfo value);

            return value != null ? value.CarriedAmount == value.CarryLimit : false;
        }

        /// <summary> 修改道具在背包中的数量 </summary>
        public void SetItemCount(int carryId, int newCount, bool raiseEvent)
        {
            int oldCount = 0;
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][carryId];
            if (conf != null)
            {
                if (m_packItemDict.TryGetValue(carryId, out LootItem value))
                {
                    oldCount = value.Amount;
                    value.Amount = newCount;

                    if (newCount == 0)
                    {
                        m_packItemDict.Remove(carryId);
                    }
                }
                else if (newCount > 0)
                {
                    m_packItemDict[carryId] = new LootItem(carryId,conf.rewardtype, conf.rewardid, newCount);
                }

                if (raiseEvent && oldCount < newCount)
                    GameDocument.Instance.MistBattleManager.RaiseDisplayReward(
                        new List<Proto.Reward> {
                        new Proto.Reward {
                        Count = newCount - oldCount,
                            Id = conf.rewardid,
                            RewardType = (RewardTypeEnum)conf.rewardtype
                        }
                        });

            }

        }


        /// <summary> 缓存最近一次服务器推送的丢失道具消息 </summary>
        public static List<RewardView> CachedDropedItem { get; private set; } = new List<RewardView>();
        /// <summary> 发起道具丢失通知 </summary>
        public static void RaiseItemDroped(List<RewardView> dropedItems)
        {
            if (CachedDropedItem.Count > 0) CachedDropedItem.Clear();

            CachedDropedItem.AddRange(dropedItems);

            EventManager.Dispatch(ETModel.EventId.OnMistDropedItemInfo);
        }

        /// <summary> 缓存战斗新增战利品数据 </summary>
        public static List<RewardView> CachedFightTreasure;
        /// <summary> 发起获得道具通知 </summary>
        public static void RaiseItemAdd(List<RewardView> addItems)
        {
            CachedFightTreasure = addItems;
        }

        private HashSet<int> NeedRemoveItem = new HashSet<int>();
        public void FullUpdateItemInfo(MistLootPackItemDict packData)
        {
            if (NeedRemoveItem.Count > 0) NeedRemoveItem.Clear();

            NeedRemoveItem.UnionWith(m_packItemDict.Keys);
            if (packData != null)
            {
                for (int i = 0; i < packData.CarryRewardId.Count; i++)
                {
                    var carryId = packData.CarryRewardId[i];
                    var newCount = packData.Count[i];
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][carryId];
                    if (conf != null)
                    {
                        //Vector2Int key = new Vector2Int(conf.rewardtype, conf.rewardid);
                        SetItemCount(carryId, newCount, false);
                        NeedRemoveItem.Remove(carryId);
                    }
                }
            }

            foreach (var item in NeedRemoveItem)
            {
                SetItemCount(item, 0, false);
            }
        }

        public void UpdateItemInfo(MistLootPackItemDict packData)
        {
            if (packData != null)
            {
                List<RewardView> dropedItems = new List<RewardView>();
                List<RewardView> addItems = new List<RewardView>();

                for (int i = 0; i < packData.CarryRewardId.Count; i++)
                {
                    var carryId = packData.CarryRewardId[i];
                    var newCount = packData.Count[i];
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][carryId];
                    if (conf != null)
                    {
                        //Vector2Int key = new Vector2Int(conf.rewardtype, conf.rewardid);
                        var oldCount = GetItemCount(carryId);
                        SetItemCount(carryId, newCount, true);

                        if (oldCount > newCount)
                        {
                            dropedItems.Add(new RewardView(conf.rewardtype, conf.rewardid, oldCount - newCount));
                        }
                        else if (newCount > oldCount)
                        {
                            addItems.Add(new RewardView(conf.rewardtype, conf.rewardid, newCount - oldCount));
                        }
                    }
                }

                if (dropedItems.Count > 0)
                    RaiseItemDroped(dropedItems);
                if (addItems.Count > 0)
                    RaiseItemAdd(addItems);
            }
        }

        public void FullUpdateCarryInfo(MistCarryInfoDict carryDict)
        {
            m_carryInfoDict.Clear();

            if (carryDict == null) return;

            for (int i = 0; i < carryDict.CarryRewardId.Count; i++)
            {
                var confId = carryDict.CarryRewardId[i];
                var carryLimit = carryDict.CarryLimit[i];
                var carryCount = carryDict.CarryCount[i];

                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][confId];
                LootCarryInfo carryInfo = new LootCarryInfo(conf.rewardtype, conf.rewardid, carryLimit);
                carryInfo.UpdateCarriedAmount(carryCount);
                m_carryInfoDict.Add(confId, carryInfo);
            }
        }

        public void UpdateCarryInfo(MistCarryInfoDict carryDict)
        {
            if (carryDict == null) return;

            for (int i = 0; i < carryDict.CarryRewardId.Count; i++)
            {
                var confId = carryDict.CarryRewardId[i];
                var carryLimit = carryDict.CarryLimit[i];
                var carryCount = carryDict.CarryCount[i];

                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][confId];
                if (conf!=null)
                {
                    if (!m_carryInfoDict.ContainsKey(confId))
                    {
                        LootCarryInfo carryInfo = new LootCarryInfo(conf.rewardtype, conf.rewardid, carryLimit);
                        carryInfo.UpdateCarriedAmount(carryCount);
                        m_carryInfoDict.Add(confId, carryInfo);
                    }
                    else
                    {
                        m_carryInfoDict[confId].UpdateCarryLimit(carryLimit);
                        m_carryInfoDict[confId].UpdateCarriedAmount(carryCount);
                    }
                }
            }
        }


        public void Reset()
        {
            m_packItemDict.Clear();
            m_carryInfoDict.Clear();
        }

        /// <summary> 战利品对象 </summary>
        public class LootItem
        {
            /// <summary> MistLootPackCarryConfig id</summary>
            public int CarryId { get; internal set; }
            public int RewardType { get; internal set; }
            /// <summary> 战利品ID </summary>
            public int RewardId { get; internal set; }
            /// <summary> 战利品数量 </summary>
            public int Amount { get; internal set; }

            public LootItem(int carryId,  int rewardtype, int id, int amount)
            {
                RewardType = rewardtype;
                RewardId = id;
                Amount = amount;
                CarryId = carryId;
            }
        }

        /// <summary> 战利品携带限制 </summary>
        public class LootCarryInfo
        {
            public LootCarryInfo(int rewardType, int rewardId, int carryLimit)
            {
                RewardType = rewardType;
                RewardId = rewardId;
                UpdateCarryLimit(carryLimit);
            }

            public void UpdateCarryLimit(int carryLimit)
            {
                CarryLimit = carryLimit;
            }

            public void UpdateCarriedAmount(int carriedAmount)
            {
                CarriedAmount = carriedAmount;
            }
            /// <summary> 战利品类型 </summary>
            public int RewardType { get; }
            /// <summary> 战利品ID </summary>
            public int RewardId { get; }
            /// <summary> 携带上限 </summary>
            public int CarryLimit { get; private set; }

            /// <summary> 当前携带数量 </summary>
            public int CarriedAmount { get; private set; }
        }

        public struct DropItemInfo
        {
            public int RewardType;
            public int RewrdId;
            public int Amount;
        }


    }
}
