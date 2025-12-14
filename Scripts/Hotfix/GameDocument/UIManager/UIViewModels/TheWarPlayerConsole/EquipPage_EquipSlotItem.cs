using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using System.Collections.Generic;
using System;
using ETModel.Proto;

namespace ETHotfix
{
    public class EquipPage_EquipSlotItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("ClickBtn")]
        public Button ClickBtn;
        [UIFieldInit("HasEquipNode")]
        public GameObject HasEquipNode;

        [UISerializable]
        public TheWarItemPos EquipPos;

        public PetClass PetClassType { get; private set; }

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClickEquip);
        }

        private void OnClickEquip()
        {
            var techData = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(PetClassType);
            var equipItem = techData.GetEquipItemByPos(EquipPos);
            if (equipItem != null)
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarItemTip>().SetData(equipItem, techData, gameObject.transform.position);
            }
            else
            {
                var fixEquipItem = techData.GetFixItem(EquipPos);
                if (fixEquipItem == null)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3478]);
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<TheWarItemTip>().SetData(fixEquipItem, techData, gameObject.transform.position);
                }
            }
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.SelfPlayerEquipStateChanged, OnEquipChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerEquipStateChanged, OnEquipChanged);
        }

        private void OnEquipChanged()
        {
            UpdateUI(PetClassType);
        }

        /// <summary>
        /// 计算指定职业的指定装备位置的是否有可合成装备(该位置已有装备返回false)
        /// </summary>
        /// <param name="petClassType"></param>
        /// <param name="equipPos"></param>
        /// <returns></returns>
        public static bool GetEquipPosCanMerge(PetClass petClassType, TheWarItemPos equipPos)
        {
            var techData = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(petClassType);
            var fixEquipItem = techData.GetFixItem(equipPos);
            if (fixEquipItem != null && fixEquipItem.IsVirtualItem)
            {
                List<TheWarItem.MergeTask> task = new List<TheWarItem.MergeTask>();
                var mergeStuffs = TheWarUtils.GetMergeStuffItems(fixEquipItem.CfgId);
                if (mergeStuffs.Count == 0) //如果没有合成材料,则直接生成一个消耗金币的合成任务
                {
                    TheWarItem.MergeStuffData data = new TheWarItem.MergeStuffData { CfgId = fixEquipItem.CfgId, NeedCount = 1 };
                    TheWarUtils.GetMergeTask(data, ref task);
                }
                else
                {
                    //生成合成任务
                    foreach (var stuff in mergeStuffs)
                    {
                        TheWarUtils.GetMergeTask(stuff, ref task);
                    }
                }

                int mergeState = 0;
                int mergeGold = 0;
                TheWarItemTip.CalcMergeTaskFeasible(ref mergeState, ref mergeGold, task);
                if (mergeState != -1)
                {
                    return true;
                }
            }

            return false;
        }

        public List<TheWarItem.BuffDescribtor> UpdateUI(PetClass petClassType)
        {
            PetClassType = petClassType;

            HasEquipNode.gameObject.SetActive(false);
            CommItem.gameObject.SetActiveEx(false);

            var equipSet = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(petClassType);
            var item = equipSet.GetEquipItemByPos(EquipPos);

            if (item != null)
            {
                CommItem.gameObject.SetActiveEx(true);
                CommItem.SetData(new RewardView(item));
                return item.BuffDescribtorList;
            }
            else
            {
                var techData = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(petClassType);
                var fixEquipItem = techData.GetFixItem(EquipPos);
                if (fixEquipItem != null && !fixEquipItem.IsVirtualItem)//有该装备则显示加号
                {
                    HasEquipNode.gameObject.SetActiveEx(true);
                }
                else
                {
                    var canMerge = GetEquipPosCanMerge(petClassType, EquipPos);
                    HasEquipNode.gameObject.SetActiveEx(canMerge);
                }

                return null;
            }
        }
    }
}
