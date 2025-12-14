using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TheWarItemTip", EnumUIType.Window)]
    public partial class TheWarItemTip : UIViewModelBase
    {
        public TheWarItem DataContext { get; private set; }
        public ItemTechSet CurrentTechSet { get; private set; }

        /// <summary>   
        /// <para>-1:无法合成</para>
        /// <para>0:可直接合成</para>
        /// <para>1:可使用mergeTask合成</para>
        /// </summary>
        private int mergeState = 0;
        int m_mergeGoldCost = 0;
        private List<TheWarItem.MergeTask> mergeTask = new List<TheWarItem.MergeTask>();
        private List<EquipPage_PropertyAddItem> m_runtimePropertyItem = new List<EquipPage_PropertyAddItem>();
        private List<TheWarItemTip_MergeStuffItem> m_runtimeStuffItem = new List<TheWarItemTip_MergeStuffItem>();
        private List<TheWarItem.MergeStuffForUI> stuffList = new List<ETModel.TheWarItem.MergeStuffForUI>();

        protected override void OnAwake()
        {
            MERGEDETAIL_Image.gameObject.SetActive(false);
            PropertyItemTemplate_EquipPage_PropertyAddItem.gameObject.SetActive(false);
            MergeStuffTemplate.gameObject.SetActive(false);
            Btn_Equip_ButtonEx.onClick.Add(OnClickEquip);
            Btn_Merge_ButtonEx.onClick.Add(OnClickMerge);
            expandBtn_ButtonEx.onClick.Add(OnClickMergeDetail);
        }

        private void OnClickMergeDetail()
        {
            MERGEDETAIL_Image.gameObject.SetActive(!MERGEDETAIL_Image.gameObject.activeSelf);
        }

        private async void OnClickMerge()
        {
            Btn_Merge_ButtonEx.interactable = false;
            switch (mergeState)
            {
                case -1: break;
                case 0:
                    {
                        var request = new CS_ComposeNewItem();
                        request.ComposeItemCfgId = DataContext.CfgId;
                        request.ComposeNum = 1;
                        var response = await MessageSendHelper.CsComposenewitem(request);
                        if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
                        {
                            TipsView.ShowTipsView(response.RetCode);
                            Btn_Merge_ButtonEx.interactable = true;
                            Hide();
                            return;
                        }
                        else
                        {
                            foreach (var removedItemIdx in response.RemovedItemList)
                            {
                                GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.RemoveItem(removedItemIdx);
                            }

                            GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.UpdateRedNoticeState_CanMerge();
                        }
                    }
                    break;
                case 1:
                    {
                        //for (int i = mergeTask.Count - 1; i >= 0; i--)
                        for (int i = 0; i < mergeTask.Count; i++)
                        {
                            var task = mergeTask[i];
                            var stepRequest = new CS_ComposeNewItem();

                            stepRequest.ComposeItemCfgId = task.RequestMergeCfgId;
                            stepRequest.ComposeNum = task.RequestCount;
                            stepRequest.UseWarGold = task.UseGold;
                            var response = await MessageSendHelper.CsComposenewitem(stepRequest);
                            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
                            {
                                TipsView.ShowTipsView(response.RetCode);
                                Btn_Merge_ButtonEx.interactable = true;
                                Hide();
                                return;
                            }
                            else
                            {
                                foreach (var removedItemIdx in response.RemovedItemList)
                                {
                                    GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.RemoveItem(removedItemIdx);
                                }

                                GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.UpdateRedNoticeState_CanMerge();
                            }
                        }
                    }
                    break;
            }
            Btn_Merge_ButtonEx.interactable = true;
            AudioManager.PlaySound(36);

            var fixItem = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(DataContext.ProDefine).GetFixItem(DataContext.PosDefine);
            if (fixItem != null && !fixItem.IsVirtualItem)
            {
                DataContext = fixItem;
                OnClickEquip();
            }
            Hide();
        }

        private async void OnClickEquip()
        {
            await DataContext.BeginEquip(DataContext.ProDefine);
            Hide();
        }

        public void SetData(TheWarItem dataContext, ItemTechSet techSet, Vector3 popPosition)
        {
            DataContext = dataContext;
            CurrentTechSet = techSet;
            MERGEDETAIL_Image.gameObject.SetActiveEx(false);
            MergeTipTxt.gameObject.SetActiveEx(false);
            //设置弹出位置
            Root_Image.transform.position = popPosition;
            //设置布局元素(合成或装备)
            PROPERTY.gameObject.SetActiveEx(true);
            MERGE.gameObject.SetActiveEx(dataContext.IsVirtualItem);
            EQUIPBUTTON.gameObject.SetActiveEx(!dataContext.IsVirtualItem && !dataContext.IsEquiped && CurrentTechSet != null);
            MERGEBUTTON.gameObject.SetActiveEx(dataContext.IsVirtualItem);
            //设置通用信息
            UpdateUI_Common();

            if (dataContext.IsVirtualItem)
                UpdateUI_MergeMode();

            UpdateUI_EquipMode();

            FloatTipView.ClampToScreenRect(VisualRoot, Root_Image.rectTransform);

            MERGEDETAIL_Image.transform.position = Root_Image.transform.position;
            MERGEDETAIL_Image.rectTransform.anchoredPosition += new Vector2(337, 0);
            FloatTipView.ClampToScreenRect(VisualRoot, MERGEDETAIL_Image.rectTransform);
        }

        public void HideEquipButton()
        {
            EQUIPBUTTON.gameObject.SetActiveEx(false);
        }

        protected override void OnWillShow() { }



        private void UpdateUI_MergeMode()
        {
            mergeTask.Clear();

            //设置合成材料UI
            foreach (var itemUi in m_runtimeStuffItem)
                itemUi.gameObject.SetActive(false);

            var mergeStuffs = TheWarUtils.GetMergeStuffItems(DataContext.CfgId);
            if (mergeStuffs.Count == 0) //如果没有合成材料,则直接生成一个消耗金币的合成任务
            {
                TheWarItem.MergeStuffData data = new TheWarItem.MergeStuffData { CfgId = DataContext.CfgId, NeedCount = 1 };
                TheWarUtils.GetMergeTask(data, ref mergeTask);
            }
            else
            {
                //生成合成任务
                foreach (var stuff in mergeStuffs)
                {
                    TheWarUtils.GetMergeTask(stuff, ref mergeTask);
                }
            }
            if (mergeTask.Count == 0) mergeState = 0;

            //推算合成任务可行性
            CalcMergeTaskFeasible(ref mergeState, ref m_mergeGoldCost, mergeTask);

            if (mergeState == 1)
            {
                Btn_Merge_ButtonEx.interactable = true;
                if (m_mergeGoldCost > 0)
                {
                    consumeBar_Image.gameObject.SetActiveEx(true);
                    consumeBarValue_RollNumberText.text = m_mergeGoldCost.TargetColorByConCom(GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.WarGold_Amount);
                }
                else
                {
                    consumeBar_Image.gameObject.SetActiveEx(false);
                }

                if (mergeStuffs.Count > 0)
                {
                    //在所有合成任务最后加上本身的直接合成
                    TheWarItem.MergeStuffData data = new TheWarItem.MergeStuffData { CfgId = DataContext.CfgId, NeedCount = 1 };
                    mergeTask.Add(new TheWarItem.MergeTask(DataContext.CfgId, data.GetPrice(), new List<TheWarItem.MergeStuffData>(), 1));
                }
            }
            else
            {
                consumeBar_Image.gameObject.SetActiveEx(false);
                if (mergeState == 0)
                    Btn_Merge_ButtonEx.interactable = true;
                else
                    Btn_Merge_ButtonEx.interactable = false;
            }

            updateMergeItemUI();
        }

        private void updateMergeItemUI()
        {
            stuffList.Clear();
            TheWarUtils.GetMergeStuffDeep(DataContext.CfgId, ref stuffList);

            if (stuffList.Count > 0)
            {
                var stuffItem = stuffList[0];
                if (m_runtimeStuffItem.Count - 1 < 0)
                {
                    var go = GameObject.Instantiate(MergeStuffTemplate.gameObject, MergeStuffTemplate.gameObject.transform.parent);
                    var itemUI = AddMissingController<TheWarItemTip_MergeStuffItem>(go);
                    m_runtimeStuffItem.Add(itemUI);
                }

                m_runtimeStuffItem[0].gameObject.SetActiveEx(true);
                m_runtimeStuffItem[0].SetData(stuffItem);
            }

            //合成路径深度只有1时不显示展开按钮
            if (CurrentTechSet != null && stuffList.Count > 1)
            {
                expandBtn_ButtonEx.gameObject.SetActiveEx(!stuffList[0].IsEnough());

                if (expandBtn_ButtonEx.gameObject.activeSelf)
                {
                    MERGEDETAIL_Image.gameObject.SetActive(true);
                    MergeTipTxt.gameObject.SetActiveEx(true);
                    
                }
            }
            else
                expandBtn_ButtonEx.gameObject.SetActiveEx(false);
            MERGE.gameObject.SetActiveEx(stuffList.Count > 0);
            MERGEDETAIL_TheWarItemTip_MergeStuffItemComboPanel.SetData(stuffList);
        }

        public static void CalcMergeTaskFeasible(ref int mergeState, ref int mergeGoldCost, List<TheWarItem.MergeTask> mergeTask)
        {
            if (mergeTask.Count == 0) return;

            int goldTotal = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo.ExtraInfo.WarGold_Amount;
            Dictionary<int, int> itemCountTotal = new Dictionary<int, int>();
            foreach (var item in GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetAllItems())
            {
                if (!itemCountTotal.ContainsKey(item.CfgId)) itemCountTotal[item.CfgId] = 0;
                itemCountTotal[item.CfgId] += item.IsEquiped ? 0 : 1;
            }
            foreach (var task in mergeTask)
            {
                if (task.CostItemList.Count == 0)
                {
                    //合成道具不足,判断是否可以用金币代替
                    if (goldTotal >= task.CostGold)
                    {
                        task.UseGold = true;
                        goldTotal -= task.CostGold;
                    }
                    else //不可行
                    {
                        mergeState = -1;
                        return;
                    }
                }
                else
                {
                    foreach (var item in task.CostItemList)
                    {
                        var remainCount = itemCountTotal.ContainsKey(item.CfgId) ? itemCountTotal[item.CfgId] : 0;
                        if (remainCount < item.NeedCount)
                        {
                            //合成道具不足,判断是否可以用金币代替
                            if (goldTotal >= task.CostGold)
                            {
                                task.UseGold = true;
                                goldTotal -= task.CostGold;
                            }
                            else //不可行
                            {
                                mergeState = -1;
                                return;
                            }
                        }
                        else
                        {
                            itemCountTotal[item.CfgId] -= item.NeedCount;
                        }
                    }
                }

                //通过测试,模拟合成
                if (!itemCountTotal.ContainsKey(task.RequestMergeCfgId)) itemCountTotal[task.RequestMergeCfgId] = 0;
                itemCountTotal[task.RequestMergeCfgId] += task.RequestCount;
            }

            mergeState = 1;
            mergeGoldCost = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.SelfInfo.ExtraInfo.WarGold_Amount - goldTotal;
        }

        private void UpdateUI_Common()
        {
            ItemIcon.SetData(new RewardView(DataContext));
            ItemName_Text.text = GameDocument.Instance.StrLib[DataContext.Name].SetNameByQuality(DataContext.Quality);

            int amount = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetItemCountByCfgId(DataContext.CfgId);

            LevelValue_Text.text = DataContext.Level.ToString();

            OwnValue_Text.text = amount.ToString();
            OwnItem_ContentSizeFitter.gameObject.SetActiveEx(!DataContext.IsEquiped);

            describTxt.text = GameDocument.Instance.StrLib[DataContext.Describ];
        }

        private void UpdateUI_EquipMode()
        {
            //设置属性UI
            foreach (var itemUi in m_runtimePropertyItem)
                itemUi.gameObject.SetActive(false);

            var buffList = TheWarItem.BuffDescribtor.MergeBuff(DataContext.BuffDescribtorList);
            for (int i = 0; i < buffList.Count; i++)
            {
                var buffDescribtor = buffList[i];
                if (m_runtimePropertyItem.Count <= i)
                {
                    var go = GameObject.Instantiate(PropertyItemTemplate_EquipPage_PropertyAddItem.gameObject, PropertyItemTemplate_EquipPage_PropertyAddItem.gameObject.transform.parent);
                    var itemUI = AddMissingController<EquipPage_PropertyAddItem>(go);
                    m_runtimePropertyItem.Add(itemUI);
                }

                m_runtimePropertyItem[i].gameObject.SetActiveEx(true);
                m_runtimePropertyItem[i].SetBuffData(buffDescribtor);
            }
        }
    }
}
