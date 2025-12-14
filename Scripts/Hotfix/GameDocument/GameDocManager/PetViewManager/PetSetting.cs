/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/22 19:50:19
* 文件名：PetSetting
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetAdvanceResources
    {

        public static PetAdvanceResources Empty
        {
            get
            {
                if (empty == null)
                    empty = new PetAdvanceResources();
                return empty;
            }
        }
        static PetAdvanceResources empty;
        private static readonly string FORMAT = "{0}|{1}";
        public string PetId;
        public int ItemId;
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
        public static bool operator ==(PetAdvanceResources a, PetAdvanceResources b)
        {
            if (object.ReferenceEquals(a, null))
            {
                if (object.ReferenceEquals(b, null))
                    return true;
                return false;
            }
            return a.Equals(b);
        }
        public static bool operator !=(PetAdvanceResources a, PetAdvanceResources b)
        {
            if (object.ReferenceEquals(a, null))
            {
                if (object.ReferenceEquals(b, null))
                    return false;
                return true;
            }
            return !a.Equals(b);
        }
        public override bool Equals(object obj)
        {
            if (obj is PetAdvanceResources data)
            {
                return PetId == data.PetId && ItemId == data.ItemId;
            }
            return false;
        }
        public override string ToString()
        {
            return string.Format(FORMAT, PetId, ItemId);
        }
        public bool IsEmpty => string.IsNullOrEmpty(PetId) && ItemId == 0;
        public bool IsPet => !string.IsNullOrEmpty(PetId) && ItemId == 0;
        public void SetEmpty()
        {
            PetId = string.Empty;
            ItemId = 0;
        }
        public PetAdvanceResources()
        {

        }
        public PetAdvanceResources(string petId)
        {
            PetId = petId;
        }
        public PetAdvanceResources(int itemId = 0)
        {
            ItemId = itemId;
        }
        public bool IsCondition(List<int> condition)
        {
            if (IsPet)
            {
                PetInfo petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(PetId);
                return petInfo.IsPetCondtion(condition);
            }
            else
            {
                return PetAdvanceUtil.IsPetCondtionByItem(ItemId, condition);
            }
        }
    }
    public enum AdvanceCode
    {
        /// <summary>
        /// 未知错误
        /// </summary>
        UnknownError,
        Success,
        /// <summary>
        /// 该宠物品质过低不能进阶
        /// </summary>
        PetRariryLowError,
        /// <summary>
        /// 该宠物不满足当材料的配置需求
        /// </summary>
        PetNotCondCfgError,
        /// <summary>
        /// 宠物已被锁
        /// </summary>
        PetLockError,
        /// <summary>
        /// 该宠物有觉醒
        /// </summary>
        UpLvlWarning,
        /// <summary>
        /// 该宠物等级高
        /// </summary>
        HightLvlWarning,
        /// <summary>
        /// 该宠物是核心魔灵
        /// </summary>
        PetCoreWarning,
        /// <summary>
        /// 材料宠物已满
        /// </summary>
        PetCountIsFull,
        /// <summary>
        /// 未选中宠物
        /// </summary>
        NotChoesPet,
        /// <summary>
        /// 在转化中
        /// </summary>
        InChange
    }
    public class PetSetting
    {
        /// <summary>
        /// 选中宠物id
        /// </summary>
        public string choesIdx;
        /// <summary>
        /// 当前选择排序方法
        /// </summary>
        public SortPetEnum sortType = SortPetEnum.Level;
        /// <summary>
        /// 当前筛选的类型
        /// </summary>
        public PetType filterType = PetType.All;
        /// <summary>
        /// 背包界面的分页
        /// </summary>
        public PetBagPage petBagPage = PetBagPage.PetBag;
        /// <summary>
        /// 宠物详情界面分页
        /// </summary>
        public PetInfoPageType petInfoPageType = PetInfoPageType.Property;
        public PetAdvanceData PetAdvance { get; private set; }
        public class PetAdvanceData
        {
            public bool IsInit => !string.IsNullOrEmpty(AdvancedPetId);
            /// <summary>
            /// 被进阶的宠物
            /// </summary>
            public string AdvancedPetId { get; private set; }
            /// <summary>
            /// 进阶材料
            /// </summary>
            public List<PetAdvanceResources> AdvanceResourcesList { get; private set; } = new List<PetAdvanceResources>();
            public List<List<int>> Consumes { get; private set; }
            public AdvanceCode TryPushRes(PetAdvanceResources advanceRes)
            {
                if (advanceRes.IsPet)
                {
                    return TryPushPet(advanceRes);
                }
                else
                {
                    return TryPushItem(advanceRes);
                }
                return AdvanceCode.UnknownError;
            }
            private AdvanceCode TryPushPet(PetAdvanceResources advanceRes)
            {
                var petId = advanceRes.PetId;
                if (AdvancedPetId == petId)//取消选择进阶的宠物
                {
                    ClearData();
                    return AdvanceCode.Success;
                }
                else
                {
                    PetInfo petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
                    if (petInfo != null)
                    {
                        if (petInfo.petProto.PetChangeStatus == 1)
                        {
                            return AdvanceCode.InChange;
                        }
                        if (!IsInit)//未选择进化宠物时
                        {
                            if (petInfo.Rarity >= petInfo.PetConfig.maxrarity)
                            {
                                return AdvanceCode.PetRariryLowError;
                            }
                            Init(petId);
                            return AdvanceCode.Success;
                        }
                        else
                        {

                            //开始选择进阶材料
                            int findIndex = -1;
                            for (int i = 0; i < AdvanceResourcesList.Count; i++)
                            {
                                if (AdvanceResourcesList[i].PetId == petId)
                                {
                                    findIndex = i;
                                    break;
                                }
                            }
                            if (findIndex >= 0)//取消选中某个宠物材料
                            {
                                AdvanceResourcesList[findIndex] = PetAdvanceResources.Empty;
                                return AdvanceCode.Success;
                            }
                            else//
                            {
                                int index = AdvanceResourcesList.FindIndexEx(s => s.IsEmpty);
                                if (index >= 0)//还有空位
                                {
                                    bool ifMaterails = IfMaterials(advanceRes);

                                    if (!ifMaterails)
                                    {
                                        return AdvanceCode.PetNotCondCfgError;
                                    }
                                    if (petInfo.petProto.PetLockStatus == 1)//被锁定了不能被用作进阶材料
                                    {
                                        return AdvanceCode.PetLockError;
                                    }
                                    if (petInfo.PetConfig.IsPetCore())
                                    {
                                        return AdvanceCode.PetCoreWarning;
                                    }
                                    else if (petInfo.UpLvl >= 1)
                                    {
                                        return AdvanceCode.UpLvlWarning;
                                    }
                                    else if (petInfo.Level > GameDocument.Instance.GameConfig.petasawakereslvlgettip)
                                    {
                                        return AdvanceCode.HightLvlWarning;
                                    }
                                    else
                                    {
                                        PushRes(advanceRes);
                                        return AdvanceCode.Success;
                                    }
                                }
                                else
                                {
                                    return AdvanceCode.PetCountIsFull;
                                }
                            }
                        }
                    }
                    else
                    {
                        Debug.LogError($"宠物背包中未找到宠物idx：{petId}");
                    }
                }

                return AdvanceCode.UnknownError;
            }
            private AdvanceCode TryPushItem(PetAdvanceResources advanceRes)
            {
                int itemId = advanceRes.ItemId;
                if (!IsInit)
                {
                    return AdvanceCode.NotChoesPet;
                }

                //开始选择进阶材料
                //int findIndex = -1;
                //for (int i = 0; i < AdvanceResourcesList.Count; i++)
                //{
                //    if (AdvanceResourcesList[i].ItemId == itemId)
                //    {
                //        findIndex = i;
                //        break;
                //    }
                //}
                //if (findIndex >= 0)//取消选中某个宠物材料
                //{
                //    AdvanceResourcesList[findIndex] = PetAdvanceResources.Empty;
                //    return AdvanceCode.Success;
                //}
                //else//
                {
                    int index = AdvanceResourcesList.FindIndexEx(s => s.IsEmpty);
                    if (index >= 0)//还有空位
                    {
                        bool ifMaterails = IfMaterials(advanceRes);

                        if (!ifMaterails)
                        {
                            return AdvanceCode.PetNotCondCfgError;
                        }
                        PushRes(advanceRes);
                        return AdvanceCode.Success;
                    }
                    else
                    {
                        return AdvanceCode.PetCountIsFull;
                    }
                }

                return AdvanceCode.UnknownError;
            }
            public void PushRes(PetAdvanceResources advanceRes)
            {
                for (int i = 0; i < AdvanceResourcesList.Count; i++)
                {
                    if (AdvanceResourcesList[i].IsEmpty && advanceRes.IsCondition(Consumes[i]))
                    {
                        AdvanceResourcesList[i] = advanceRes;
                        return;
                    }
                }
            }

            public void RemoveRes(PetAdvanceResources resources)
            {
                if (resources.IsEmpty)
                {
                    Debug.LogError("resources is null");
                    return;
                }
                for (int i = 0; i < AdvanceResourcesList.Count; i++)
                {
                    if (resources == AdvanceResourcesList[i])
                    {
                        RemoveResByIndex(i);
                        return;
                    }
                }
            }
            public void RemoveResByIndex(int index)
            {
                AdvanceResourcesList[index] = PetAdvanceResources.Empty;
            }
            public void ClearData()
            {
                AdvancedPetId = string.Empty;
                AdvanceResourcesList.Clear();
                Consumes = null;
            }
            public void Init(string petId)
            {
                AdvanceResourcesList.Clear();
                var currentPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
                if (currentPetInfo != null)
                {
                    Consumes = PetTools.GetPetUpConsume(PetUpType.rarity, currentPetInfo);
                    AdvancedPetId = petId;
                    for (int i = 0; i < Consumes.Count; i++)
                    {
                        AdvanceResourcesList.Add(PetAdvanceResources.Empty);
                    }
                }
            }
            public bool IfMaterials(PetAdvanceResources petAdvance)
            {
                if (petAdvance.IsEmpty)
                {
                    Debug.LogError("petIdx is null");
                    return false;
                }
                if (!IsInit)
                    return false;
                if (AdvancedPetId == petAdvance.PetId)
                    return false;
                var length = Consumes.Count;
                for (int i = 0; i < length; i++)
                {
                    var item = AdvanceResourcesList[i];
                    if (item.IsEmpty)
                    {
                        if (petAdvance.IsCondition(Consumes[i]))
                        {
                            return true;
                        }
                    }
                    //else if (item == petAdvance)
                    //{
                    //    return false;
                    //}
                }
                return false;
            }
        }
        public PetSetting()
        {
            PetAdvance = new PetAdvanceData();
        }
        public void CleaAdvance()
        {
            PetAdvance.ClearData();
        }
        public void SetPetInfoPageType(PetInfoPageType type)
        {
            petInfoPageType = type;
        }
        /// <summary>
        /// 是不是解除契约模式
        /// </summary>
        public DischargeMode DischargeMode = DischargeMode.Remove;
        /// <summary>
        /// 设置重订契约模式
        /// </summary>
        public void SetPetRestore(DischargeMode mode)
        {
            petBagPage = PetBagPage.Leave;
            DischargeMode = mode;
        }
        public void RestPetRestore()
        {
            DischargeMode = DischargeMode.PetBack;
            petBagPage = PetBagPage.PetBag;
        }
    }
}