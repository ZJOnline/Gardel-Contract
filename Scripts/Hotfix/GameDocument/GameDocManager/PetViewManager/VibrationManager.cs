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
    public class VibrationInfo
    {
        private PetVibrationCfg m_cfg;
        public PetVibrationCfg Cfg => m_cfg;
        public string Icon { get; }
        public string Name => GameDocument.Instance.StrLib[m_cfg.name];
        public List<IPetDisplay> Pets { get; } = new List<IPetDisplay>();
        public List<int> BuffDescs { get; } = new List<int>();
        public int NeedRarity { get; }


        private string GetPetUnlockStr(List<string> strList)
        {
            var strCount = strList.Count;
            string str = string.Empty;
            for (int i = 0; i < strCount; i++)
            {
                str += strList[i];
                if (i < strCount - 1)
                    str += ColorStringUtil.DunHao;
            }
            return string.Format(GameDocument.Instance.StrLib[6104], str, CommonTools.GetPetQualitName(NeedRarity));
        }

        public string GetMapUnLockTip(int selfId)
        {
            List<string> strList = new List<string>();
            var petCount = Pets.Count;
            int index = 1;
            for (int i = 0; i < petCount; i++)
            {
                strList.Add(string.Empty);
            }
            foreach (var pet in Pets)
            {
                if (pet.Id == selfId)
                {
                    strList[0] = pet.Name;
                    continue;
                }
                strList[index++] = pet.Name;
            }
            return GetPetUnlockStr(strList);
        }

        //{0}、{1}、{2}达到{3}品质解锁
        public string GetUnLockTip(int selfId, List<VibrationNeedPet> needPets = null)
        {
            List<string> strList = new List<string>();
            if (needPets == null)//使用
            {
                var cfgCount = Pets.Count;
                for (int i = 0; i < cfgCount; i++)
                {
                    if (!string.IsNullOrEmpty(Pets[i].Name))
                    {
                        strList.Add(Pets[i].Name);
                    }
                }
                return GetPetUnlockStr(strList);
            }
            var petCount = needPets.Count;
            for (int i = 0; i < petCount; i++)
            {
                strList.Add(string.Empty);
            }
            int index = 1;
            for (int i = 0; i < petCount; i++)
            {
                var pet = needPets[i];
                var needPet = needPets[i];
                string petName = GameDocument.Instance.StrLib[GameDocument.Instance.PetViewManager.FindPetCfgByBookId(needPet.PetId).petname];
                petName = needPet.Enable ? petName.SetColor(Color.green) : petName;
                if (pet.PetId == selfId)
                {
                    strList[0] = petName;

                    continue;
                }
                strList[index++] = petName;
            }
            return GetPetUnlockStr(strList);

        }
        public VibrationInfo(PetVibrationCfg cfg)
        {
            m_cfg = cfg;
            Icon = cfg.icon;
            foreach (var list in cfg.needpet)
            {
                PetDisplay pet = new PetDisplay(list[0], 0, list[1]);
                Pets.Add(pet);
                NeedRarity = list[1];
            }
            foreach (var buff in cfg.bufflist)
            {
                BuffDescs.Add(buff);
            }
        }
        public string GetBuffDescByIndex(int index)
        {
            int id = BuffDescs[index];
            var buffDisplayCfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(id);
            if (buffDisplayCfg == null)
            {
                Debug.LogError($"not find id {id} in BuffDisplayCfg");
                return string.Empty;
            }
            return buffDisplayCfg.GetBuffDesc();
        }
    }
    public struct VibrationNeedPet
    {
        /// <summary>
        /// 没有则为null
        /// </summary>
        public string InsId;
        public int PetId;
        public int Rarrity;
        int hashCode;
        public bool IsMap;
        public bool Enable => !string.IsNullOrEmpty(InsId);
        public VibrationNeedPet(string id, int bookId, int rarity, bool isMap = false)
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
            if (obj is VibrationNeedPet other)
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
    public class PetVibaration : BasePet
    {
        public bool EnableVibaration;
    }
    public class PetTeamVibration
    {
        public List<IBasePet> Pets;
        public bool EnableVibaration;
        public VibrationInfo VibrationInfo;
    }
    /// <summary>
    /// 新版本的共鸣
    /// </summary>
    public class VibrationManager
    {
        static VibrationManager ins;
        public static VibrationManager Ins
        {
            get
            {
                if (ins == null)
                    ins = new VibrationManager();
                return ins;
            }
        }

        MultiKeyDictionary<PetVibrationCfg> PetVibrationCfgs;
        public Dictionary<int, PetVibrationCfg> PetVibrationCfgDic = new Dictionary<int, PetVibrationCfg>();
        /// <summary>
        /// 宠物id作为key的所有共鸣 value 为共鸣配置的字典
        /// </summary>
        public Dictionary<int, List<PetVibrationCfg>> AllVibrationDic { get; private set; } = new Dictionary<int, List<PetVibrationCfg>>();
        public List<PetVibrationCfg> PetVibrationList { get; private set; } = new List<PetVibrationCfg>();
        Dictionary<int, VibrationInfo> VibrationInfoDic = new Dictionary<int, VibrationInfo>();
        PetViewManager petViewManager;
        public void Init()
        {
            petViewManager = GameDocument.Instance.PetViewManager;
            PetVibrationCfgs = GameDocument.Instance.ExcelLoader.GetExcelData<PetVibrationCfg>();
            PetVibrationCfgDic.Clear();
            foreach (PetVibrationCfg it in PetVibrationCfgs)
            {
                PetVibrationCfgDic.Add(it.id, it);
                PetVibrationList.Add(it);
                foreach (var pet in it.needpet)
                {
                    int petId = pet[0];
                    if (!AllVibrationDic.ContainsKey(petId))
                    {
                        AllVibrationDic.Add(petId, new List<PetVibrationCfg>());
                    }
                    if (AllVibrationDic[petId].Contains(it))
                    {
                        Debug.LogError($"发现相同的groupid为{it.id} id 为{it.id}");
                    }
                    else
                    {
                        AllVibrationDic[petId].Add(it);
                    }
                }
                VibrationInfoDic.Add(it.id, new VibrationInfo(it));
            }
        }
        //public List<PetTeamVibration> GetTeamVibration(List<string> ids, List<PetTeamVibration> disablePetTeams = null)
        //{
        //    List<IBasePet> petInfos = new List<IBasePet>();
        //    foreach (var id in ids)
        //    {
        //        var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(id);
        //        if (petinfo != null)
        //        {
        //            petInfos.Add(petinfo);
        //        }

        //    }
        //    return GetTeamVibration(petInfos, disablePetTeams);
        //}
        ///// <summary>
        ///// 获得队伍获得的共鸣集合
        ///// </summary>
        ///// <typeparam name="PetData"></typeparam>
        ///// <param name="petDisplays"></param>
        ///// <param name="enablePetTeams"></param>
        ///// <returns>没有启用的共鸣集合 </returns>
        //public List<PetTeamVibration> GetTeamVibration<PetData>(List<PetData> petDisplays, List<PetTeamVibration> dsiablePetTeams = null) where PetData : IBasePet
        //{
        //    var orderPets = petDisplays.OrderByDescending((s) => s.Rarity).ToList();
        //    var enablePetTeams = new List<PetTeamVibration>();
        //    foreach (var cfg in PetVibrationList)
        //    {
        //        List<IBasePet> pets = new List<IBasePet>();
        //        var needPets = cfg.needpet;
        //        var vibrationInfo = GetPetVibrationInfo(cfg.id);
        //        bool findAll = true;
        //        PetTeamVibration teamVibration = new PetTeamVibration();
        //        PetVibaration basePet = null;
        //        foreach (var list in needPets)
        //        {
        //            int petId = list[0];
        //            int rarity = list[1];
        //            bool isFind = false;
        //            foreach (var pet in petDisplays)
        //            {
        //                if ((pet.Id == petId && pet.Rarity >= rarity))
        //                {
        //                    basePet = new PetVibaration() { Id = petId, Rarity = rarity, EnableVibaration = true };
        //                    isFind = true;
        //                    break;
        //                }
        //            }
        //            if (!isFind)
        //            {
        //                findAll = false;
        //                basePet = new PetVibaration() { Id = petId, Rarity = rarity, EnableVibaration = false };
        //            }
        //            pets.Add(basePet);
        //        }
        //        if (findAll)
        //        {
        //            enablePetTeams.Add(new PetTeamVibration() { VibrationInfo = vibrationInfo, Pets = pets, EnableVibaration = true });
        //        }
        //        else
        //        {
        //            if (dsiablePetTeams != null)
        //                dsiablePetTeams.Add(new PetTeamVibration() { VibrationInfo = vibrationInfo, Pets = pets, EnableVibaration = false });
        //        }
        //    }

        //    //Debug.Log("GetTeamResonances算法时间复杂度：" + index);
        //    return enablePetTeams;
        //}

        public List<VibrationInfo> GetTeamVibration(List<string> ids, List<VibrationInfo> disablePetTeams = null)
        {
            List<IBasePet> petInfos = new List<IBasePet>();
            for (int i = 0, count = ids.Count; i < count; i++)
            {
                var id = ids[i];
                var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(id);
                if (petinfo != null)
                {
                    petInfos.Add(petinfo);
                }

            }
            return GetTeamVibration(petInfos, disablePetTeams);
        }
        /// <summary>
        /// 获得队伍获得的共鸣集合
        /// </summary>
        /// <typeparam name="PetData"></typeparam>
        /// <param name="petDisplays"></param>
        /// <param name="enablePetTeams"></param>
        /// <returns>没有启用的共鸣集合 </returns>
        public List<VibrationInfo> GetTeamVibration<PetData>(List<PetData> petDisplays, List<VibrationInfo> disablePetTeams = null) where PetData : IBasePet
        {
            disablePetTeams?.Clear();
            var enablePetTeams = new List<VibrationInfo>();
            for (int i = 0, count = PetVibrationList.Count; i < count; i++)
            {
                var cfg = PetVibrationList[i];
                var needPets = cfg.needpet;
                var vibrationInfo = GetPetVibrationInfo(cfg.id);
                bool findAll = true;
                for (int j = 0, listCount = needPets.Count; j < listCount; j++)
                {
                    var list = needPets[j];
                    int petId = list[0];
                    int rarity = list[1];
                    bool isFind = false;
                    for (int k = 0, petCount = petDisplays.Count; k < petCount; k++)
                    {
                        var pet = petDisplays[k];
                        if (pet!=null && (pet.Id == petId && pet.Rarity >= rarity))
                        {
                            isFind = true;
                            break;
                        }
                    }
                    if (!isFind)
                    {
                        findAll = false;
                    }
                }
                if (findAll)
                {
                    enablePetTeams.Add(vibrationInfo);
                }
                else
                {
                    if (disablePetTeams != null)
                        disablePetTeams.Add(vibrationInfo);
                }
            }

            //Debug.Log("GetTeamResonances算法时间复杂度：" + index);
            return enablePetTeams;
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
        public Dictionary<VibrationInfo, List<VibrationNeedPet>> GetAllVibrationOfPet(PetInfo petData)
        {
            int petBookId = petData.Id;

            List<PetCommonData> rarityOrder = petViewManager.PetQualitySortList;
            Dictionary<int, int> numberDic = petViewManager.PetNumberDic;
            Dictionary<VibrationInfo, List<VibrationNeedPet>> dic = new Dictionary<VibrationInfo, List<VibrationNeedPet>>();
            if (AllVibrationDic.ContainsKey(petBookId))
            {
                List<PetVibrationCfg> cfgs = AllVibrationDic[petBookId];
                foreach (PetVibrationCfg cfg in cfgs)
                {
                    List<VibrationNeedPet> petDatas = new List<VibrationNeedPet>();
                    foreach (var needPets in cfg.needpet)
                    {
                        int petId = needPets[0];
                        int rarity = needPets[1];
                        bool isFind = false;
                        VibrationNeedPet needPet = default;
                        if (petId == petBookId)
                        {
                            var pet = petData;
                            if (pet.Id == petId && pet.Rarity >= rarity)
                            {
                                needPet = new VibrationNeedPet(pet.InsId, pet.Id, pet.Rarity);
                                isFind = true;
                            }
                            else
                            {
                                isFind = false;
                            }

                        }
                        else
                        {
                            if (numberDic.ContainsKey(petId) && numberDic[petId] > 0)//是否包含该宠物
                            {
                                foreach (var petComm in rarityOrder)
                                {
                                    var pet = petComm.GetPetInfo();
                                    if (pet.Id == petId)
                                    {
                                        if (pet.Rarity >= rarity)
                                        {
                                            isFind = true;
                                            needPet = new VibrationNeedPet(pet.InsId, pet.Id, pet.Rarity);
                                        }
                                        else
                                        {
                                            isFind = false;
                                        }
                                        break;
                                    }
                                }
                            }
                            else
                            {//表示没该宠物
                                isFind = false;
                            }
                        }
                        if (!isFind)
                        {//表示未找到
                            needPet = new VibrationNeedPet(null, petId, rarity, false);
                        }
                        petDatas.Add(needPet);

                    }

                    dic.Add(GetPetVibrationInfo(cfg.id), petDatas);
                }
            }
            return dic;

        }
        /// <summary>
        /// 获得一个图鉴宠物的所有共鸣效果
        /// </summary>
        /// <param name="petBookId"></param>
        /// <returns></returns>
        public List<VibrationInfo> GetMapVibrationOfPet(int petBookId)
        {
            List<VibrationInfo> list = new List<VibrationInfo>();
            if (AllVibrationDic.ContainsKey(petBookId))
            {
                var manager = GameDocument.Instance.PetMapManager;
                foreach (var maxcfg in AllVibrationDic[petBookId])
                {
                    var info = GetPetVibrationInfo(maxcfg.id);
                    list.Add(info);
                }
            }
            return list;
        }
        public void Rest()
        {

        }
        /// <summary>
        /// 目标宠物是否产生了共鸣
        /// </summary>
        /// <param name="VibrationPets"></param>
        /// <param name="targetPet"></param>
        /// <returns></returns>
        public bool IsPetTeamResonance(List<IBasePet> VibrationPets, IBasePet targetPet)
        {
            return VibrationPets.FirstOrDefault(s => targetPet.Id == s.Id && targetPet.Rarity >= s.Rarity) != null;
        }
        /// <summary>
        /// 
        /// </summary>
        public VibrationInfo GetPetVibrationInfo(int id)
        {
            if (VibrationInfoDic.TryGetValue(id, out VibrationInfo info))
            {
                return info;
            }
            return null;
        }
    }
}