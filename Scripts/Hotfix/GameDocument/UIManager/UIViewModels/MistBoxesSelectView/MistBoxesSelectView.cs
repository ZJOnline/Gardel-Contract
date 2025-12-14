using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using Excel;

namespace ETHotfix
{
    [UIViewModel("MistBoxesSelectView", EnumUIType.Window)]
    public partial class MistBoxesSelectView : UIViewModelBase
    {
        private long areaBoxUnitId;
        List<MistBoxesCData> datalist = new List<MistBoxesCData>();
        private bool multiSelect = false;
        List<MistBoxesSelectItem> itemList = new List<MistBoxesSelectItem>();
        List<int> selectIndexList = new List<int>();
        protected override void OnAwake()
        {
            Button_Get_ButtonEx.onClick.Add(() =>
            {
                selectIndexList.Sort();
                MistBattleEnvironment.Instance.EventInvoker.ChooseAreaRewardIndex(areaBoxUnitId, selectIndexList);
                Hide();
            });
        }

        public void SetData(long _areaBoxUnitId, int _configId, long deadTimeStampObj, List<long> _usedIds, bool multiselect = true)
        {
            itemList.Clear();
            if (areaBoxUnitId != _areaBoxUnitId)
            {
                selectIndexList.Clear();
            }
            areaBoxUnitId = _areaBoxUnitId;
            multiSelect = multiselect;

            countDownPlayer_CountDownPlayerCtrl.SetEndTime(deadTimeStampObj, (s) => TimeSpan.FromMilliseconds(s).ToAutoHourMinuteSecondString());
            MistOptionalBoxConfig config = GameDocument.Instance.ExcelLoader.GetExcelData<MistOptionalBoxConfig>()["id"][_configId];

            //----读表处理数据----//
            datalist.Clear();
            for (int i = 0; i < config.optionallist.Count; i++)
            {
                if (_usedIds != null && _usedIds.Contains(i))
                {
                    if (selectIndexList.Contains(i))
                    {
                        selectIndexList.Remove(i);
                    }
                    continue;
                }
                MistBoxesCData mbd = new MistBoxesCData(i, config.optionallist[i]);
                datalist.Add(mbd);
            }
            if (selectIndexList.Count == 0)
            {
                //默认选中第一个
                selectIndexList.Add(datalist[0].index);
            }
            //----读表处理数据end----//
            ScrollRect_LoopListView.UpdateList<MistBoxesCData, MistBoxesSelectItem>(this, datalist, (item) =>
            {
                if (!itemList.Contains(item))
                {
                    itemList.Add(item);
                }
                item.ToggleSelectedCall(OnItemSelect);
                item.SetSelected(selectIndexList.Contains(item.data.index));
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MistBattleManager.OnUnitRemoved += OnUnitRemoved;
        }

        private void OnItemSelect(MistBoxesSelectItem item, bool select)
        {
            if (multiSelect)
            {
                //多选
                if (select)
                {
                    if (!selectIndexList.Contains(item.data.index))
                    {
                        selectIndexList.Add(item.data.index);
                    }
                }
                else
                {
                    if(selectIndexList.Count > 1)
                    {
                        //至少要保留一个
                        if (selectIndexList.Contains(item.data.index))
                        {
                            selectIndexList.Remove(item.data.index);
                        }
                    }
                    else if(selectIndexList.Contains(item.data.index))
                    {
                        //刚好是最后一个，不能取消
                        item.SetSelected(true);
                    }
                }
            }
            else
            {
                //单选
                if (select)
                {
                    for (int i = 0; i < selectIndexList.Count; i++)
                    {
                        if(selectIndexList[i] != item.data.index)
                        {
                            var _item = GetItem(selectIndexList[i]);
                            selectIndexList.RemoveAt(i);
                            --i;
                            if (_item != null)
                            {
                                _item.SetSelected(false);
                            }
                        }
                    }
                    if (!selectIndexList.Contains(item.data.index))
                    {
                        selectIndexList.Add(item.data.index);
                    }
                }
                else
                {
                    if (selectIndexList.Contains(item.data.index))
                    {
                        if (selectIndexList.Count == 1)
                        {
                            //只有一个的时候不能取消
                            item.SetSelected(true);
                        }
                        else if (selectIndexList.Count > 1)
                        {
                            selectIndexList.RemoveAt(item.data.index);
                        }
                    }
                }
            }
            RewardView rv = new RewardView(RewardTypeEnum.RteMistStamina, 0, 0);
            for (int i = 0; i < selectIndexList.Count; i++)
            {
                var _data = GetData(selectIndexList[i]).staminainfo;
                if (_data != null)
                {
                    rv.Num += _data.Num;
                }
            }
            consumeBar_ConsumeBar.SetRewardView(rv, rv.Num <= GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerStamina, true);
        }

        private MistBoxesSelectItem GetItem(int index)
        {
            for (int i = 0; i < itemList.Count; i++)
            {
                if(itemList[i].data.index == index)
                {
                    return itemList[i];
                }
            }
            return null;
        }

        private MistBoxesCData GetData(int index)
        {
            for (int i = 0; i < datalist.Count; i++)
            {
                if (datalist[i].index == index)
                {
                    return datalist[i];
                }
            }
            return null;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MistBattleManager.OnUnitRemoved -= OnUnitRemoved;
            MistBattleEnvironment.Instance.EventInvoker.ClearOpeningAreaBoxId(areaBoxUnitId);
        }

        private void OnUnitRemoved(MistUnit info)
        {
            if (info.UnitId == areaBoxUnitId)
            {
                areaBoxUnitId = 0;
                TipsView.ShowTipsView(7807);
                Hide();
            }
        }
    }

    public class MistBoxesCData
    {
        public int index;
        /// <summary>
        /// 体力信息
        /// </summary>
        public RewardView staminainfo;
        /// <summary>
        /// 宝箱信息
        /// </summary>
        public RewardView boxinfo;
        public List<RewardView> rewards;
        public MistBoxesCData(int index, List<int> optional)
        {
            this.index = index;
            int lootid = optional[0];     //临时背包id
            int stamina = optional[1];    //需要消耗的体力
            staminainfo = new RewardView(RewardTypeEnum.RteMistStamina, 0, stamina);
            MistLootPackCarryConfig lootconfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistLootPackCarryConfig>()["id"][lootid];
            if (lootconfig != null)
            {
                Vector2Int key = new Vector2Int(lootconfig.rewardtype, lootconfig.rewardid);
                boxinfo = new RewardView(key.x, key.y, 1);
            }
            RewardConfig rewardconfig = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][lootconfig.rewardid];
            rewards = new List<RewardView>();
            foreach (var rewardData in rewardconfig.showreward)
            {
                rewards.Add(new RewardView(rewardData));
            }
        }
    }
}
