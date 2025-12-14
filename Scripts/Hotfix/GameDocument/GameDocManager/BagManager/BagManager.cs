using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class BagManager : GameDocManagerBase
    {
        public List<BagItem> BagItems;

        Dictionary<int, BagItem> BagDic = new Dictionary<int, BagItem>();
        private MultiKeyDictionary<Item> bagConfigItems => GameDocument.Instance.ExcelLoader.GetExcelData<Item>();

        public BlindBoxManul BBManul { get; private set; } = new BlindBoxManul();

        private Dictionary<int, int> m_itemLimitUseCount = new Dictionary<int, int>();
        public delegate void OnBagUpdateHandle();
        public event OnBagUpdateHandle OnBagUpdate;

        public System.Action BagInitAction;
        public delegate void OnBagAddUpdateHandle(BagItem bag);
        public event OnBagAddUpdateHandle OnBagAddUpdate;
        public event System.Action<List<int>> BagItemsUpdate;
        /// <summary>
        /// 宝箱字典
        /// </summary>
        Dictionary<int, TreasureChestItem> TreasureChestItemDic = new Dictionary<int, TreasureChestItem>();
        protected override void OnInit()
        {
            BagItems = new List<BagItem>();
            InitTreasureChestItem();
        }
        public void InitTreasureChestItem()
        {

            foreach (Item it in bagConfigItems)
            {
                if (it.isshowtreasurechest)
                {
                    TreasureChestItemDic.Add(it.id, new TreasureChestItem(it));
                }
            }
        }
        public override void Reset()
        {
            BagItems.Clear();
            BBManul.Reset();
            m_itemLimitUseCount.Clear();
            BagDic.Clear();
        }
        public TreasureChestItem GetTreasureChestItem(int itemId)
        {
            TreasureChestItem chestItem = null;
            TreasureChestItemDic.TryGetValue(itemId, out chestItem);
            return chestItem;
        }
        public Item GetBagItemConfigById(int id)
        {
            return bagConfigItems["ID"][id];
        }
        public long GetItemNumber(int cfgId)
        {
            BagItem item = GetItemByCfgId(cfgId);
            return item == null ? 0 : item.Num;
        }
        public BagItem GetItemByCfgId(int cfgId)
        {
            BagItem item = null;
            BagDic.TryGetValue(cfgId, out item);
            return item;
            //BagItem item = null;
            //for (int i = 0; i < BagItems.Count; i++)
            //{
            //    var s = BagItems[i];
            //    if (s.ConfigItem.id == cfgId)
            //    {
            //        item = s;
            //        break;
            //    }
            //}
            //return item;
        }

        /// <summary> 获取一个道具的每日使用次数限制,如果无限制,返回Int.MaxVlaue </summary>
        /// <param name="itemCfgId"></param>
        /// <returns></returns>
        public int GetItemUseChance(int itemCfgId)
        {
            var itemCfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Item>()["id"][itemCfgId];
            //if (BagItem.CheckMistTreasureBox(itemCfg))
            //{
            //    return GameDoc.MistBattleManager.GetTreasureBoxOpenTimeRemain(itemCfg.specialtype);
            //}
            //else
            {
                int dailyLimit = -1;
                dailyLimit = itemCfg.dailyusetimeslimit <= 0 ? -1 : itemCfg.dailyusetimeslimit;

                if (dailyLimit == -1)
                {
                    return int.MaxValue;
                }
                else
                {
                    m_itemLimitUseCount.TryGetValue(itemCfgId, out int usedTime);
                    return dailyLimit - usedTime;
                }
            }
        }

        public async ETTask GetBagInfo()
        {
            var response = await MessageSendHelper.CsClaimitembaginfo(new CS_ClaimItemBagInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                BagItems.Clear();
                BagDic.Clear();
                foreach (var item in response.Items)
                {
                    var itemConfig = GetBagItemConfigById(item.ItemCfgId);
                    if (itemConfig != null)
                    {
                        var bagInfo = new BagItem(itemConfig, item.NewItemCount);
                        BagItems.Add(bagInfo);
                        BagDic.Add(item.ItemCfgId, bagInfo);
                    }
                    else
                    {
                        Debug.LogError($"Item表未找到对应的Id：{item.ItemCfgId}！");
                    }
                }
                BagItems = BagItems.Where(s => s == null || s != null && s.Num != 0).ToList();
                OnBagUpdate?.Invoke();
                BagInitAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public async void UseItem(int cfgId, int num, int index = 0)
        {
            var response = await MessageSendHelper.CsUseitem(new CS_UseItem() { ItemCfgId = cfgId, UseCount = num, Params = new Google.Protobuf.Collections.RepeatedField<int> { index } });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                AudioManager.PlaySound(7);
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                AudioManager.PlaySound(14);
            }

        }


        public async void SellItem(int cfgId, int num)
        {
            var response = await MessageSendHelper.CsSellitem(new CS_SellItem() { ItemCfgId = cfgId, SellCount = num });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_ItemDailyLimitUseCount)]
        private void UpdateItemDailyLimitUseCount(SC_ItemDailyLimitUseCount msg)
        {
            for (int i = 0; i < msg.ItemCfgId.Count; i++)
            {
                m_itemLimitUseCount[msg.ItemCfgId[i]] = msg.UseCount[i];
            }
        }

        [MessageHandler(MessageId.SC_RefreashItem)]
        private void scRefreashItem(SC_RefreashItem response)
        {
            if (response != null)
            {
                List<int> items = new List<int>();

                foreach (var item in response.ItemInfo)
                {
                    bool flag = false;
                    foreach (var bag in BagItems)
                    {
                        if (bag != null && item.ItemCfgId == bag.ConfigItem.id)
                        {
                            // if (bag.Num < item.NewItemCount)
                            bag.Num = item.NewItemCount;
                            flag = true;
                            OnBagAddUpdate?.Invoke(bag);
                            break;
                        }
                    }
                    if (flag == false)
                    {
                        var config = GetBagItemConfigById(item.ItemCfgId);
                        if (config != null)
                        {
                            var additem = new BagItem(config, item.NewItemCount);
                            BagItems.Add(additem);
                            if (BagDic.ContainsKey(item.ItemCfgId))
                            {
                                BagDic[item.ItemCfgId] = additem;
                            }
                            else
                            {
                                BagDic.Add(item.ItemCfgId, additem);
                            }
                            OnBagAddUpdate?.Invoke(additem);
                        }
                        else
                        {
                            Debug.Log($"Item config id {item.ItemCfgId} not find!");
                        }
                    }
                    items.Add(item.ItemCfgId);
                }
                BagItems = BagItems.Where(s => s == null || s != null && s.Num != 0).ToList();
                BagItemsUpdate?.Invoke(items);
            }
            OnBagUpdate?.Invoke();
        }
    }

}