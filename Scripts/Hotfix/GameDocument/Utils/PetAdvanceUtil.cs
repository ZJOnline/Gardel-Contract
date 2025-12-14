using ETHotfix.GameManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public static class PetAdvanceUtil
    {
        /// <summary>
        /// 获得符合进阶条件的宠物
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        static public List<PetInfo> GetMaterialPetsInfosByCondition(RarityUpCondition condition)
        {
            List<PetInfo> petInfos = null;
            GameDocument.Instance.PetViewManager.ConditionAdvanceMap.TryGetValue(condition, out petInfos);
            return petInfos;
        }
        static public List<PetInfo> GetMaterialPetsInfosByCondition(List<int> list)
        {
            return GetMaterialPetsInfosByCondition(new RarityUpCondition(list));
        }

        #region 进阶品质
        static List<PetAdvanceResources> hasChoes = new List<PetAdvanceResources>();
        /// <summary>
        /// 宠物满足条件列表,索引为条件条件索引，满足多个条件时，不在该列表中
        /// </summary>
        static List<List<PetInfo>> MeetConditionPetList = new List<List<PetInfo>>() { new List<PetInfo>(), new List<PetInfo>(), new List<PetInfo>(), new List<PetInfo>() };
        /// <summary>
        /// 满足多个条件
        /// </summary>
        static List<List<PetInfo>> MultipleMeetConditionPetList = new List<List<PetInfo>>() { new List<PetInfo>(), new List<PetInfo>(), new List<PetInfo>(), new List<PetInfo>() };
        /// <summary>
        /// 不满足条件索引
        /// </summary>
        static List<int> DissatisfyConditionIndexs = new List<int>();
        /// <summary>
        /// 不满足条件索引临时变量
        /// </summary>
        static List<int> TempDissatisfyIndexs = new List<int>();
        /// <summary>
        /// 满足条件索引
        /// </summary>
        static List<int> MeetConditionIndexs = new List<int>();
        /// <summary>
        /// 宠物满足条件的索引
        /// </summary>
        static Dictionary<PetInfo, List<int>> PetMeetConditionIndexDic = new Dictionary<PetInfo, List<int>>();
        static Dictionary<PetInfo, List<int>> PetMultipleMeetConditionIndexDic = new Dictionary<PetInfo, List<int>>();


        static Dictionary<int, int> tempNumerDic = new Dictionary<int, int>();

        public static int TimeComplexity;
        public static void ResetTimeCoplexity()
        {
            TimeComplexity = 0;
        }
        public static void AddTimeCoplexity()
        {
            TimeComplexity++;
        }
        /// <summary>
        /// 红点使用，只需要满足一个即行
        /// </summary>
        /// <param name="hasChoes"></param>
        /// <param name="consumes"></param>
        /// <param name="tempNumerDic"></param>
        /// <returns></returns>
        public static int RedPointAddItemConsume(List<PetAdvanceResources> hasChoes, List<List<int>> consumes, Dictionary<int, int> tempNumerDic)
        {
            int hasChoseNum = 0;
            var consumesCount = consumes.Count;
            for (int i = 0; i < consumesCount; i++)
            {
                var item = consumes[i];
                var type = GetAdvanceType(item);
                if (type == RarityUpConditionType.FixedRarity)
                {
                    var vector2 = GetAdvanceCondtionRT(item);
                    int rairty = vector2.x;
                    int petType = vector2.y;
                    var itemid = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rairty, 0);
                    if (itemid <= 0)
                    {
                        itemid = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rairty, petType);
                    }
                    if (itemid > 0)
                    {
                        int useCount = tempNumerDic.ContainsKey(itemid) ? tempNumerDic[itemid] : 0;
                        long bagCount = GameDocument.Instance.BagManager.GetItemNumber(itemid);
                        if (bagCount > useCount)
                        {
                            PetAdvanceResources petResources = new PetAdvanceResources(itemid);
                            if (hasChoes.Count <= i)
                            {
                                hasChoes.Add(petResources);
                            }
                            else
                            {
                                if (hasChoes[i] == null)
                                    hasChoes[i] = petResources;
                            }
                            hasChoseNum++;
                            if (!tempNumerDic.ContainsKey(itemid))
                            {
                                tempNumerDic.Add(itemid, 1);
                            }
                            else
                            {
                                tempNumerDic[itemid]++;
                            }
                            continue;
                        }
                    }
                }
                if (hasChoes.Count <= i)
                {
                    hasChoes.Add(null);
                }
            }
            return hasChoseNum;
        }
        /// <summary>
        /// 需要找到最优解，满足多组宠物进阶
        /// </summary>
        /// <param name="isGeneral"></param>
        /// <param name="hasChoes"></param>
        /// <param name="consumes"></param>
        /// <param name="useItemNumerDic"></param>
        /// <returns></returns>
        public static List<int> AddItemConsume(bool isGeneral, List<PetAdvanceResources> hasChoes, List<List<int>> consumes, Dictionary<int, int> useItemNumerDic)
        {
            var consumesCount = consumes.Count;
            List<int> choesItems = new List<int>();
            for (int i = 0; i < consumesCount; i++)
            {
                var item = consumes[i];
                var type = GetAdvanceType(item);
                if (type == RarityUpConditionType.FixedRarity)
                {
                    var vector2 = GetAdvanceCondtionRT(item);
                    int rairty = vector2.x;
                    int petType = vector2.y;
                    var itemid = 0;
                    if (isGeneral)
                    {
                        itemid = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rairty, 0);
                    }
                    else
                    {
                        itemid = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rairty, petType);
                    }
                    if (itemid > 0)
                    {
                        int useCount = useItemNumerDic.ContainsKey(itemid) ? useItemNumerDic[itemid] : 0;
                        long bagCount = GameDocument.Instance.BagManager.GetItemNumber(itemid);
                        if (bagCount > useCount)
                        {
                            PetAdvanceResources petResources = new PetAdvanceResources(itemid);
                            if (hasChoes.Count <= i)
                            {
                                hasChoes.Add(petResources);
                                choesItems.Add(itemid);
                            }
                            else
                            {
                                if (hasChoes[i] == null)
                                {
                                    hasChoes[i] = petResources;
                                    choesItems.Add(itemid);
                                }
                                else
                                {
                                    itemid = 0;//未成功当做材料，不能增加使用数量
                                }
                            }
                            if (itemid > 0)
                            {
                                if (!useItemNumerDic.ContainsKey(itemid))
                                {
                                    useItemNumerDic.Add(itemid, 1);
                                }
                                else
                                {
                                    useItemNumerDic[itemid]++;
                                }
                            }
                            continue;
                        }
                    }
                }
                if (hasChoes.Count <= i)
                {
                    hasChoes.Add(null);
                }
            }
            return choesItems;
        }
        /// <summary>
        /// 需要自己维护advacneStateDic，主要是为了去重，减少运行次数
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="advacneStateDic"></param>
        /// <returns></returns>
        public static bool GetCanAdvance(PetInfo petInfo, Dictionary<Vector2Int, bool> advacneStateDic)
        {
            Vector2Int key = new Vector2Int(petInfo.Rarity, petInfo.Id);
            if (!petInfo.petProto.CanUse()) {
                return false;
            }
            bool canAdvance = false;
            if (advacneStateDic.TryGetValue(key, out var isAdvance))
            {
                canAdvance = isAdvance;
            }
            else
            {
                canAdvance = CanAdvance(petInfo);
                advacneStateDic.Add(key, canAdvance);
            }
            return canAdvance;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="petInfo"></param>
        /// <returns></returns>
        public static bool CanAdvance(PetInfo petInfo)
        {
            var consumes = PetTools.GetPetUpConsume(PetUpType.rarity, petInfo);
            int fixedPetCount = 0;
            foreach (var item in consumes)
            {
                if (GetAdvanceType(item) == RarityUpConditionType.FixedPetId)
                {
                    fixedPetCount++;
                }
            }
            if (!PetTools.CanDiscardPet(fixedPetCount))
            {
                return false;
            }
            var tempMeetUpRairtyConditionDic = GameDocument.Instance.PetViewManager.ConditionAdvanceMap;
            if (GameDocument.Instance.PetViewManager.PetQualitySortList.Count < 2)
                return false;
            if (tempMeetUpRairtyConditionDic.Count == 0)
                return false;
            hasChoes.Clear();
            PetMeetConditionIndexDic.Clear();
            PetMultipleMeetConditionIndexDic.Clear();
            var MeetConditionPetList_Count = MeetConditionPetList.Count;
            for (int i = 0; i < MeetConditionPetList_Count; i++)
            {
                MeetConditionPetList[i].Clear();
                AddTimeCoplexity();
            }
            var MultipleMeetConditionPetList_Count = MultipleMeetConditionPetList.Count;
            for (int i = 0; i < MultipleMeetConditionPetList_Count; i++)
            {
                MultipleMeetConditionPetList[i].Clear();
                AddTimeCoplexity();
            }
            DissatisfyConditionIndexs.Clear();
            MeetConditionIndexs.Clear();


            if (!IsCanShowAdvance(petInfo.Rarity))
                return false;
            if (petInfo.Rarity >= petInfo.PetConfig.maxrarity)//已升到最大品质时，不能进阶
                return false;

            tempNumerDic.Clear();
            var hasChoseNum = RedPointAddItemConsume(hasChoes, consumes, tempNumerDic);
            if (hasChoseNum < hasChoes.Count)
            {
                int consumesCount = consumes.Count;
                for (int i = 0; i < consumesCount; i++)
                {
                    if (MeetConditionPetList.Count <= i)
                        MeetConditionPetList.Add(new List<PetInfo>(32));
                    if (MultipleMeetConditionPetList.Count <= i)
                        MultipleMeetConditionPetList.Add(new List<PetInfo>(32));
                    if (hasChoes[i] != null)
                        continue;
                    AddTimeCoplexity();
                    var key = new RarityUpCondition(consumes[i]);
                    if (tempMeetUpRairtyConditionDic.ContainsKey(key))
                    {
                        foreach (var pet in tempMeetUpRairtyConditionDic[key])
                        {
                            AddTimeCoplexity();
                            if (pet != petInfo)
                            {
                                MeetConditionPetList[i].Add(pet);
                                if (!PetMeetConditionIndexDic.ContainsKey(pet))
                                {
                                    PetMeetConditionIndexDic.Add(pet, new List<int>());
                                }
                                else
                                {
                                    if (!PetMultipleMeetConditionIndexDic.ContainsKey(pet))
                                    {
                                        var list = PetMeetConditionIndexDic[pet];
                                        PetMultipleMeetConditionIndexDic.Add(pet, new List<int>() { list[0] });
                                    }
                                    PetMultipleMeetConditionIndexDic[pet].Add(i);
                                }
                                PetMeetConditionIndexDic[pet].Add(i);

                            }
                        }
                    }
                }
                foreach (var keyValue in PetMultipleMeetConditionIndexDic)
                {
                    var keyValue_Value_Count = keyValue.Value.Count;
                    for (int i = 0; i < keyValue_Value_Count; i++)
                    {
                        var item = keyValue.Value[i];
                        MultipleMeetConditionPetList[item].Add(keyValue.Key);//将满足多个条件的宠物加入列表
                        MeetConditionPetList[item].Remove(keyValue.Key);//移除满足多个条件的宠物
                    }
                }

                for (int i = 0; i < consumesCount; i++)//首先放入不是重复的宠物
                {
                    AddTimeCoplexity();
                    if (hasChoes[i] != null)
                        continue;
                    var item = MeetConditionPetList[i];
                    if (item.Count == 0)
                    {
                        DissatisfyConditionIndexs.Add(i);
                        //hasChoes.Add(null);
                    }
                    else
                    {
                        int lastIndex = item.Count - 1;
                        hasChoes[i] = (new PetAdvanceResources(item[lastIndex].InsId));
                        item.RemoveAt(lastIndex);
                    }
                }
            }
            if (DissatisfyConditionIndexs.Count == 0)
            {
                return true;
            }
            else
            {
                bool hasNullList = false;
                int dissatisfyCount = DissatisfyConditionIndexs.Count;
                DissatisfyConditionIndexs = DissatisfyConditionIndexs.OrderBy(s =>
                {
                    int count = MultipleMeetConditionPetList[s].Count;
                    if (count == 0)
                        hasNullList = true;
                    AddTimeCoplexity();
                    return count;
                }).ToList();
                TempDissatisfyIndexs.Clear();
                for (int i = 0; i < dissatisfyCount; i++)
                {
                    var item = DissatisfyConditionIndexs[i];
                    AddTimeCoplexity();
                    TempDissatisfyIndexs.Add(item);
                }
                if (hasNullList)
                    return false;
                if (MultipleMeetConditionPetList[TempDissatisfyIndexs[0]].Count >= dissatisfyCount)//所有多条件宠物都大于所需宠物数量
                {
                    return true;
                }
                var MultipleMeetConditionPetListCount = MultipleMeetConditionPetList.Count;
                for (int i = 0; i < MultipleMeetConditionPetListCount; i++)//将满足条件宠物按引用索引数量从大到小排序，使得先放多的宠物
                {
                    var item = MultipleMeetConditionPetList[i];
                    AddTimeCoplexity();
                    item = item.OrderByDescending(s => PetMeetConditionIndexDic[s].Count).ToList();
                }
                for (int i = 0; i < dissatisfyCount; i++)
                {
                    var index = TempDissatisfyIndexs[0];
                    if (MultipleMeetConditionPetList[index].Count == 0)
                    {
                        return false;
                    }
                    var findPet = MultipleMeetConditionPetList[index][0];
                    hasChoes[index] = new PetAdvanceResources(findPet.InsId);


                    if (i + 1 < dissatisfyCount)
                    {
                        TempDissatisfyIndexs.RemoveAt(0);

                        for (int j = i + 1; j < dissatisfyCount; j++)
                        {
                            AddTimeCoplexity();
                            var item = MultipleMeetConditionPetList[j];
                            if (item.Contains(findPet))
                            {
                                item.Remove(findPet);
                            }
                        }
                        TempDissatisfyIndexs = TempDissatisfyIndexs.OrderBy(s => MultipleMeetConditionPetList[s].Count).ToList();//按每个条件能够满足的宠物数量排序，条件苛刻的优先放宠物
                    }
                }
                return true;
            }
        }
        /// <summary>
        /// 宠物是否能够满足条件列表
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsPetCondtions(this PetInfo petInfo, List<List<int>> list)
        {
            int count = list.Count;
            for (int i = 0; i < count; i++)
            {
                var condtion = list[i];
                return petInfo.IsPetCondtion(condtion);

            }
            return false;
        }
        /// <summary>
        /// 宠物是否能够满足条件列表
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsPetCondtions(this string petId, List<List<int>> list)
        {
            var petInfo = GameDocument.Instance.PetViewManager.PetDataInfoDic[petId];
            return petInfo.IsPetCondtions(list);
        }
        /// <summary>
        /// 该品质是否能显示在进阶界面
        /// </summary>
        /// <param name="Rarity"></param>
        /// <returns></returns>
        public static bool IsCanShowAdvance(int Rarity)
        {
            return GameDocument.Instance.PetViewManager.AllUpLvls.Contains(Rarity);
        }

        /// <summary>
        /// 宠物的品质是不是能进阶
        /// </summary>
        /// <param name="Rarity"></param>
        /// <returns></returns>
        public static bool IsPetRarityCanAdvance(int Rarity)
        {
            return ((Rarity <= GameDocument.Instance.GameConfig.onekeyadvancemaxrarity) && IsCanShowAdvance(Rarity));
        }
        /// <summary>
        /// 使用进阶道具是否能满足条件
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="consume"></param>
        /// <returns></returns>
        public static bool IsPetCondtionByItem(int itemId, List<int> consume)
        {
            RarityUpCondition condtion = new RarityUpCondition(consume);
            int type = condtion.Type;
            if (type == (int)RarityUpConditionType.FixedPetId)//id指定宠物
            {
                return false;
            }
            else if (type == (int)RarityUpConditionType.FixedRarity)
            {
                int rarity = condtion.P1;
                int petType = condtion.P3;
                var rarityAndPetType = GameDocument.Instance.PetAdvanceManager.GetAdvancedSoulCondtion(itemId);

                if (rarityAndPetType.x > 0)
                {
                    if (rarityAndPetType.x == rarity)
                    {
                        if (rarityAndPetType.y == 0 || rarityAndPetType.y == petType)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// 获得宠物进化条件的x品质、y种族 ,固定id返回 x:品质 y:id
        /// </summary>
        /// <returns></returns>
        public static Vector2Int GetAdvanceCondtionRT(List<int> condtion)
        {
            var type = GetAdvanceType(condtion);
            switch (type)
            {
                case RarityUpConditionType.FixedPetId:
                    return new Vector2Int(condtion[2], condtion[1]);
                case RarityUpConditionType.FixedRarity:
                    return new Vector2Int(condtion[1], condtion[3]);
                    break;
                default:
                    return default;
            }
        }
        public static RarityUpConditionType GetAdvanceType(List<int> condtion)
        {
            return (RarityUpConditionType)condtion[0];

        }
        #endregion
    }
}
