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
using ExcelModelBase;

namespace ETHotfix
{

    public struct ResonanceNeedPet
    {
        /// <summary>
        /// 没有则为null
        /// </summary>
        public string InsId;
        public int PetId;
        public int Rarrity;
        int hashCode;
        public bool IsMap;
        public ResonanceNeedPet(string id, int bookId, int rarity, bool isMap = false)
        {
            InsId = id;
            PetId = bookId;
            Rarrity = rarity;
            IsMap = isMap;
            string hashStr = (string.IsNullOrEmpty(id) ? "null" : id) + "$" + bookId + "$" + rarity;
            hashCode = hashStr.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            if (obj is ResonanceNeedPet other)
            {
                return other.InsId == InsId && other.PetId == PetId && other.Rarrity == Rarrity;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return hashCode;
        }
    }
    public class PetTeamResonance
    {
        public PetResonanceCfg Cfg;
        public List<IBasePet> Pets;
    }

    public class ResonanceManager
    {
        static ResonanceManager ins;
        public static ResonanceManager Ins
        {
            get
            {
                if (ins == null)
                    ins = new ResonanceManager();
                return ins;
            }
        }

        MultiKeyDictionary<PetResonanceCfg> PetResonanceCfgs;
        public Dictionary<int, PetResonanceCfg> PetResonanceCfgDic = new Dictionary<int, PetResonanceCfg>();
        /// <summary>
        /// 宠物id作为key的所有共鸣 value 为共鸣类型id
        /// </summary>
        public Dictionary<int, List<int>> AllResonanceDic { get; private set; } = new Dictionary<int, List<int>>();
        /// <summary>
        /// 共鸣类型id作为key的等级升序列表
        /// </summary>
        public Dictionary<int, List<PetResonanceCfg>> PetResonanceLevel = new Dictionary<int, List<PetResonanceCfg>>();
        PetViewManager petViewManager;
        public void Init()
        {
            petViewManager = GameDocument.Instance.PetViewManager;
            PetResonanceCfgs = GameDocument.Instance.ExcelLoader.GetExcelData<PetResonanceCfg>();
            PetResonanceCfgDic.Clear();
            foreach (PetResonanceCfg it in PetResonanceCfgs)
            {
                PetResonanceCfgDic.Add(it.id, it);
                if (it.level == 1)
                {
                    foreach (var pet in it.needpet)
                    {
                        int petId = pet[0];
                        if (!AllResonanceDic.ContainsKey(petId))
                        {
                            AllResonanceDic.Add(petId, new List<int>());
                        }
                        if (AllResonanceDic[petId].Contains(it.groupid))
                        {
                            Debug.LogError($"发现相同的groupid为{it.groupid} id 为{it.id}");
                        }
                        else
                        {
                            AllResonanceDic[petId].Add(it.groupid);
                        }
                    }
                }
                if (!PetResonanceLevel.ContainsKey(it.groupid))
                {
                    PetResonanceLevel.Add(it.groupid, new List<PetResonanceCfg>());
                }
                PetResonanceLevel[it.groupid].Add(it);
            }
            var ids = PetResonanceLevel.Keys.ToList();
            foreach (var it in ids)
            {
                PetResonanceLevel[it] = PetResonanceLevel[it].OrderBy((s) => s.level).ToList();
            }
        }
        public List<PetTeamResonance> GetTeamResonances(List<string> ids)
        {
            List<IBasePet> petInfos = new List<IBasePet>();
            foreach (var id in ids)
            {
                var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(id);
                if (petinfo != null)
                {
                    petInfos.Add(petinfo);
                }

            }
            return GetTeamResonances(petInfos);
        }
        /// <summary>
        /// 获得队伍获得的共鸣集合
        /// </summary>
        /// <typeparam name="PetData"></typeparam>
        /// <param name="petDisplays"></param>
        /// <param name="containsBond"></param>
        /// <returns></returns>
        public List<PetTeamResonance> GetTeamResonances<PetData>(List<PetData> petDisplays) where PetData : IBasePet
        {
            var orderPets = petDisplays.OrderByDescending((s) => s.Rarity).ToList();
            List<PetTeamResonance> orderList = new List<PetTeamResonance>();
            int index = 0;
            foreach (var keyValue in PetResonanceLevel)
            {
                List<IBasePet> petDatas = new List<IBasePet>();
                List<PetResonanceCfg> resonanceCfgs = keyValue.Value;
                int i = resonanceCfgs.Count - 1;
                for (; i >= 0; i--)
                {
                    petDatas.Clear();
                    var needPets = resonanceCfgs[i].needpet;
                    bool findAll = true;
                    foreach (var list in needPets)
                    {
                        index++;
                        int petId = list[0];
                        int rarity = list[1];
                        bool isFind = false;
                        foreach (var pet in petDisplays)
                        {
                            if (!petDatas.Contains(pet) && (pet.Id == petId && pet.Rarity >= rarity))
                            {
                                petDatas.Add(pet);
                                isFind = true;
                            }
                        }
                        if (!isFind)
                        {
                            findAll = false;
                            break;
                        }
                    }
                    if (findAll)
                    {
                        var resonanceCfg = resonanceCfgs[i];

                        var basePets = GetTeamBasePets(needPets);
                        orderList.Add(new PetTeamResonance() { Cfg = resonanceCfg, Pets = basePets });
                        if (i > 0)
                        {
                            i--;
                            for (; i >= 0; i--)
                            {
                                resonanceCfg = resonanceCfgs[i];
                                needPets = resonanceCfg.needpet;
                                foreach (var list in needPets)
                                {
                                    bool findIt = false;
                                    int petId = list[0];
                                    int rarity = list[1];
                                    foreach (var pet in petDisplays)
                                    {
                                        index++;
                                        if (pet.Id == petId && pet.Rarity == rarity)
                                        {
                                            orderList.Add(new PetTeamResonance() { Cfg = resonanceCfg, Pets = GetTeamBasePets(needPets) });
                                            findIt = true;
                                            break;
                                        }
                                    }
                                    if (findIt)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                    }
                }
            }
            orderList = orderList.OrderByDescending((s) => s.Cfg.level * 10000 - s.Cfg.id).ToList();
            //Debug.Log("GetTeamResonances算法时间复杂度：" + index);
            return orderList;
        }
        public List<IBasePet> GetTeamBasePets(List<List<int>> needPets)
        {
            List<IBasePet> basePets = new List<IBasePet>();
            foreach (var it in needPets)
            {
                basePets.Add(new BasePet() { Id = it[0], Rarity = it[1] });
            }
            return basePets;
        }

        /// <summary>
        ///  获得一个宠物的所有共鸣效果
        /// </summary>
        /// <param name="petBookId"></param>
        /// <param name="petRartiy"></param>
        /// <returns></returns>
        public Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> GetAllResonancesOfPet(PetInfo petData)
        {
            int petBookId = petData.Id;
            int petRartiy = petData.Rarity;

            List<PetCommonData> rarityOrder = petViewManager.PetQualitySortList;
            Dictionary<int, int> numberDic = petViewManager.PetNumberDic;
            Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> dic = new Dictionary<PetResonanceCfg, List<ResonanceNeedPet>>();
            if (AllResonanceDic.ContainsKey(petBookId))
            {
                int index = 0;
                List<int> groups = AllResonanceDic[petBookId];
                foreach (var groupId in groups)
                {
                    List<ResonanceNeedPet> petDatas = new List<ResonanceNeedPet>();
                    List<PetResonanceCfg> resonanceCfgs = PetResonanceLevel[groupId];

                    bool findAll = true;
                    for (int i = resonanceCfgs.Count - 1; i >= 0; i--)
                    {
                        petDatas.Clear();
                        var needPets = resonanceCfgs[i].needpet;
                        var findPetInfo = needPets.FirstOrDefault((s) => s[0] == petBookId && s[1] <= petRartiy);
                        if (findPetInfo == null)//不满足该宠物的品质要求，直接找上一级的共鸣
                        {
                            findAll = false;
                            continue;
                        }
                        findAll = true;
                        foreach (var list in needPets)
                        {
                            index++;
                            int petId = list[0];
                            int rarity = list[1];
                            bool isFind = false;
                            if (petId == petBookId)
                            {
                                var pet = petData;
                                ResonanceNeedPet needPet = new ResonanceNeedPet(pet.InsId, pet.Id, pet.Rarity);
                                if (pet.Id == petId && pet.Rarity >= rarity)
                                {
                                    if (!petDatas.Contains(needPet))
                                    {
                                        petDatas.Add(needPet);
                                        isFind = true;
                                    }
                                    else
                                    {
                                        Debug.LogError("阵容了发现相同id的宠物");
                                    }
                                }

                            }
                            else
                            {
                                if (numberDic.ContainsKey(petId) && numberDic[petId] > 0)//是否包含该宠物
                                {
                                    foreach (var petComm in rarityOrder)
                                    {
                                        index++;
                                        var pet = petComm.GetPetInfo();
                                        if (pet.Id == petId)
                                        {
                                            if (pet.Rarity >= rarity)
                                            {
                                                ResonanceNeedPet needPet = new ResonanceNeedPet(pet.InsId, pet.Id, pet.Rarity);
                                                if (!petDatas.Contains(needPet))
                                                {
                                                    petDatas.Add(needPet);
                                                    isFind = true;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                isFind = false;
                                                findAll = false;
                                                break;
                                            }
                                        }
                                    }
                                }
                                else
                                {//表示没该宠物
                                    isFind = false;
                                    findAll = false;
                                }
                            }
                            if (!isFind)
                            {//表示未找到
                                ResonanceNeedPet needPet = new ResonanceNeedPet(null, petId, rarity, false);
                                petDatas.Add(needPet);
                            }
                        }
                        if (findAll)//找到当前等级对应的阵容
                        {
                            if (!dic.ContainsKey(resonanceCfgs[i]))
                            {
                                dic.Add(resonanceCfgs[i], petDatas);
                            }
                            else
                            {
                                Debug.LogError("策划共鸣配置配置了相同的id=>" + resonanceCfgs[i].id);
                            }
                            break;
                        }

                    }
                    if (!findAll)
                    {
                        if (!dic.ContainsKey(resonanceCfgs[0]))
                        {
                            if (petDatas.Count == 0)
                            {//该宠物品质不足凑最小级的共鸣
                                var needPets = resonanceCfgs[0].needpet;
                                foreach (var list in needPets)
                                {
                                    index++;
                                    int petId = list[0];
                                    int rarity = list[1];
                                    if (petId == petBookId)
                                    {
                                        ResonanceNeedPet needPet = new ResonanceNeedPet(null, petId, rarity, false);
                                        petDatas.Add(needPet);
                                    }
                                    else
                                    {
                                        bool isFind = false;
                                        if (numberDic.ContainsKey(petId) && numberDic[petId] > 0)//是否包含该宠物
                                        {
                                            foreach (var petComm in rarityOrder)
                                            {
                                                index++;
                                                var pet = petComm.GetPetInfo();
                                                if (pet.Id == petId)
                                                {
                                                    if (pet.Rarity >= rarity)
                                                    {
                                                        ResonanceNeedPet needPet = new ResonanceNeedPet(pet.InsId, pet.Id, pet.Rarity);
                                                        if (!petDatas.Contains(needPet))
                                                        {
                                                            petDatas.Add(needPet);
                                                            isFind = true;
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        isFind = false;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        if (!isFind)
                                        {
                                            ResonanceNeedPet needPet = new ResonanceNeedPet(null, petId, rarity, false);
                                            petDatas.Add(needPet);
                                        }
                                    }
                                }
                            }
                            dic.Add(resonanceCfgs[0], petDatas);
                        }
                        else
                        {
                            Debug.LogError("策划共鸣配置配置了相同的id=>" + resonanceCfgs[0].id);
                        }
                    }
                }
                // Debug.Log("GetAllResonancesOfPet算法时间复杂度：" + index);
            }
            return dic;

        }
        /// <summary>
        /// 获得一个图鉴宠物的所有共鸣效果
        /// </summary>
        /// <param name="petBookId"></param>
        /// <returns></returns>
        public Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> GetMapResonancesOfPet(int petBookId)
        {
            Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> dic = new Dictionary<PetResonanceCfg, List<ResonanceNeedPet>>();
            if (AllResonanceDic.ContainsKey(petBookId))
            {
                var manager = GameDocument.Instance.PetMapManager;
                foreach (var groupId in AllResonanceDic[petBookId])
                {
                    List<PetResonanceCfg> resonanceCfgs = PetResonanceLevel[groupId];
                    PetResonanceCfg maxcfg = resonanceCfgs[resonanceCfgs.Count - 1];
                    if (dic.ContainsKey(maxcfg))
                    {
                        Debug.LogError($"发现异常有相同宠物 id为{maxcfg.id}");
                        continue;
                    }
                    dic.Add(maxcfg, new List<ResonanceNeedPet>());
                    foreach (var it in maxcfg.needpet)
                    {
                        var petinfo = manager.FindPetMapByBookId(it[0]);
                        dic[maxcfg].Add(new ResonanceNeedPet(petinfo.InsId, petinfo.Id, petinfo.Rarity, true));
                    }
                }

            }
            return dic;
        }
        public void Rest()
        {

        }
        /// <summary>
        /// 目标宠物是否产生了共鸣
        /// </summary>
        /// <param name="ResonancePets"></param>
        /// <param name="targetPet"></param>
        /// <returns></returns>
        public bool IsPetTeamResonance(List<IBasePet> ResonancePets, IBasePet targetPet)
        {
            return ResonancePets.FirstOrDefault(s => targetPet.Id == s.Id && targetPet.Rarity >= s.Rarity) != null;
        }
    }
}