using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ETHotfix
{
    public class LookRuneRedPointAgent

    {
        private Dictionary<string, LookRuneRedPoint> RedPointRuneDic = new Dictionary<string, LookRuneRedPoint>();
        /// <summary>
        /// key 品质，部位  符文列表，
        /// </summary>
        private Dictionary<Vector2Int, List<LookRuneRedPoint>> RarityTypeRedPointRuneDic = new Dictionary<Vector2Int, List<LookRuneRedPoint>>();
        private Dictionary<string, PetLookRedPoint> PetLookRedPointDic = new Dictionary<string, PetLookRedPoint>();
        /// <summary>
        /// key 品质，部位  新的符文，待玩家查看的红点 比如品质3，部位4 存的是品质>3的部位为4的待查看列表
        /// </summary>
        private Dictionary<Vector2Int, List<PetRuneInfo>> NeedLookNewRuneDic = new Dictionary<Vector2Int, List<PetRuneInfo>>();
        List<int> RuneRaritys;
        PetViewManager petManager;
        RuneManager runeManager;
        public LookRuneRedPointAgent(GameManager.RedNoticeTool redNoticeTool)
        {
            petManager = GameDocument.Instance.PetViewManager;
            runeManager = GameDocument.Instance.RuneManager;
            LookRuneRedPoint.m_redNoticeTool = redNoticeTool;
            PetLookRedPoint.m_redNoticeTool = redNoticeTool;
            GameDocument.Instance.PetViewManager.RemovePetAction += OnRemovePet;
            GameDocument.Instance.PetViewManager.OnNewPetAdd += PetViewManager_OnNewPetAdd;
            GameDocument.Instance.PetViewManager.TeamChangeAction += PetViewManager_TeamChangeAction;
            GameDocument.Instance.RuneManager.AddPetRune += OnAddPetRune;
            GameDocument.Instance.RuneManager.RemovePetRune += OnRemovePetRune;
            GameDocument.Instance.RuneManager.OnPetRuneEquip += OnPetRuneEquip;
            GameDocument.Instance.RuneManager.OnPetRuneDischarge += OnPetRuneDischarge;
            EventManager.Regist(HotfixEventId.LookAllRuneRedPoint, OnLookRuneRedPoint);
            RuneRaritys = GameDocument.Instance.RuneManager.RuneRaritys;
        }

        public void Init()
        {
            InitLookRune(GameDocument.Instance.RuneManager.IsReconnect);
        }

        #region 符文初始化

        /// <summary>
        /// 上阵宠物佩戴的符文列表，key 符文类型
        /// </summary>
        Dictionary<int, List<PetRuneInfo>> TeamEquiRuneList = new Dictionary<int, List<PetRuneInfo>>();
        //List<string> HasUseRuneList = new List<string>();
        //List<LookRuneRedPoint> needDesctroyList = new List<LookRuneRedPoint>();
        /// <summary>
        /// 初始化符文红点
        /// </summary>
        public void InitLookRune(bool isReconnect)
        {
            var runeList = runeManager.PetRuneInfo;
            var petDic = petManager.PetDataInfoDic;
            PetLookRedPointDic.Clear();
            if (isReconnect)//重连
            {
                List<LookRuneRedPoint> redPoints = new List<LookRuneRedPoint>();

                for (int i = 0; i < runeList.Count; i++)//将之前的符文重新复制
                {
                    var petrune = runeList[i];
                    string runeIdx = petrune.rune.Id;
                    LookRuneRedPoint redPoint = null;
                    if (RedPointRuneDic.ContainsKey(petrune.rune.Id))
                    {
                        redPoint = RedPointRuneDic[runeIdx];
                        redPoint.ResetInfo();
                        redPoint.CloseRedPoint();
                        //HasUseRuneList.Add(runeIdx);
                    }
                    else
                    {
                        redPoint = AddLookRuneRedPoint(petrune);
                    }
                    redPoints.Add(redPoint);
                }
                //needDesctroyList.Clear();
                //foreach (var item in RedPointRuneDic)
                //{
                //    if (!HasUseRuneList.Contains(item.Key))
                //    {
                //        needDesctroyList.Add(item.Value);
                //    }
                //}
                RedPointRuneDic.Clear();
                RarityTypeRedPointRuneDic.Clear();
                foreach (var item in redPoints)
                {
                    AddLookRuneRedPoint(item);
                }
                List<string> needLookNewRuneIds = new List<string>();
                foreach (var item in NeedLookNewRuneDic)
                {
                    needLookNewRuneIds.Clear();
                    foreach (var it in item.Value)
                    {
                        needLookNewRuneIds.Add(it.rune.Id);
                    }
                    item.Value.Clear();
                    foreach (var idx in needLookNewRuneIds)
                    {
                        var petrune = GameDocument.Instance.RuneManager.GetPetRuneByIdx(idx);
                        item.Value.Add(petrune);
                    }
                }
                foreach (var pet in petDic)
                {
                    AddPet(pet.Value);
                }

                //foreach (var item in needDesctroyList)
                //{
                //    item.Dispose();
                //}
                var toListredPointList = LookRuneRedPoint.RedPointListToList;
                LookRuneRedPoint.ClearRedPointList();
                foreach (var item in toListredPointList)
                {
                    var lookRune = GetLookRuneRedPoint(item.RuneId);
                    lookRune.UpdateRedPoint();
                }
            }
            else
            {
                NeedLookNewRuneDic.Clear();
                RedPointRuneDic.Clear();
                RarityTypeRedPointRuneDic.Clear();
                LookRuneRedPoint.ClearRedPointList();
                foreach (var item in petDic)
                {
                    if (item.Value.petProto.IsInTeam())
                    {
                        if (GameDocument.Instance.RuneManager.PetRuneEquipDic.ContainsKey(item.Key))
                        {
                            var petRuneDic = GameDocument.Instance.RuneManager.PetRuneEquipDic[item.Key];

                            foreach (var keyValue in petRuneDic)
                            {
                                if (!TeamEquiRuneList.ContainsKey(keyValue.Key))
                                {
                                    TeamEquiRuneList.Add(keyValue.Key, new List<PetRuneInfo>() { keyValue.Value });
                                }
                                else
                                {
                                    TeamEquiRuneList[keyValue.Key].Add(keyValue.Value);
                                }
                            }
                        }
                    }
                    AddPet(item.Value);
                }
                foreach (var petrune in runeList)
                {
                    AddLookRuneRedPoint(petrune);
                }
                for (int i = 0; i < runeList.Count; i++)
                {
                    var petrune = runeList[i];
                    var runeType = petrune.petRuneConfig.runetype;
                    if (TeamEquiRuneList.ContainsKey(runeType))
                    {
                        var teamEquiRuneList = TeamEquiRuneList[runeType];
                        for (int j = 0; j < teamEquiRuneList.Count; j++)
                        {
                            var rune = teamEquiRuneList[j];

                            if (string.IsNullOrEmpty(petrune.rune.RunePet)
                                && petrune.petRuneConfig.runerarity > rune.petRuneConfig.runerarity)//有符文品质比装备宠物高时，需要显示红点
                            {
                                AddNeedLookNewRune(petrune);
                            }
                        }
                    }
                }
            }
            //增加宠物类
            foreach (var item in RedPointRuneDic)
            {
                var petIdx = item.Value.PetRuneInfo.rune.RunePet;
                if (!string.IsNullOrEmpty(petIdx))
                {
                    var pet = GetPetLookRedPoint(petIdx);
                    pet?.EquipOneRune(item.Value);//穿戴符文
                }
                item.Value.UpdateRedPoint();
            }
            var redPointList = LookRuneRedPoint.RedPointList;
            HashSet<string> pets = new HashSet<string>();
            foreach (var item in redPointList)
            {
                pets.Add(item.PetIdx);
            }
            foreach (var item in pets)
            {
                var p = GetPetLookRedPoint(item);
                p.UpdatePetStateByRuneState();
            }
        }
        #endregion
        #region 符文的增删
        /// <summary>
        /// 有新的符文
        /// </summary>
        public void AddNewRune(List<PetRuneInfo> runeList)
        {
            TempMaxRarityDic.Clear();
            List<string> petIds = new List<string>();
            foreach (var rune in runeList)
            {
                var redPoint = AddLookRuneRedPoint(rune);
                AddNeedLookNewRune(rune);
                var key = redPoint.Type;
                var rarity = redPoint.Rarity;
                if (!TempMaxRarityDic.ContainsKey(key))
                {
                    TempMaxRarityDic.Add(key, rarity);
                }
                else
                {
                    if (TempMaxRarityDic[key] < rarity)
                    {
                        TempMaxRarityDic[key] = rarity;
                    }
                }
            }
            foreach (var keyvalue in TempMaxRarityDic)//新加符文触发红点机制
            {
                int runeType = keyvalue.Key;
                var maxRarity = keyvalue.Value;
                UpdateRedPointByRarity(maxRarity, runeType);
            }
        }
        /// <summary>
        /// 更新已经显示了红点的状态,主要用来符文装备，删除触发到了其他符文的消失逻辑
        /// </summary>
        private void UpdateAlreadyShowRedPointStates()
        {
            List<string> petIds = new List<string>();
            var redPointList = LookRuneRedPoint.RedPointListToList;
            foreach (var item in redPointList)
            {
                bool lastState = item.RecordCurrentState;
                if (!item.UpdateRedPoint() && lastState)
                {
                    string petIdx = item.PetIdx;
                    if (!string.IsNullOrEmpty(petIdx))
                    {
                        petIds.Add(petIdx);//受到影响的红点
                    }
                }
            }
            foreach (var petid in petIds)
            {
                var pet = GetPetLookRedPoint(petid);
                pet?.UpdateRuneRedListPointState();

            }
        }

        /// <summary>
        /// 删除符文
        /// </summary>
        /// <param name="runeList"></param>
        public void DeleteLookRune(List<PetRuneInfo> runeList)
        {
            TempMaxRarityDic.Clear();
            List<string> petList = new List<string>();
            foreach (var item in runeList)
            {
                string runeId = item.rune.Id;
                if ((!string.IsNullOrEmpty(item.rune.RunePet)) && (!petList.Contains(item.rune.RunePet)))
                {
                    petList.Add(item.rune.RunePet);
                }
                RemoveNeedLookNewRune(item);
                var rune = GetLookRuneRedPoint(runeId);
                if (rune != null)
                {
                    int runeType = rune.Type;
                    int rarity = rune.Rarity;
                    rune.CloseRedPoint();
                    RedPointRuneDic.Remove(runeId);
                    if (GetLookRuneRedPoint(rune.Rarity, rune.Type, out var list))
                    {
                        list.Remove(rune);
                    }

                    if (!TempMaxRarityDic.ContainsKey(runeType))
                    {
                        TempMaxRarityDic.Add(runeType, rarity);
                    }
                    else
                    {
                        if (TempMaxRarityDic[runeType] < rarity)
                        {
                            TempMaxRarityDic[runeType] = rarity;
                        }
                    }
                }
            }
            UpdateAlreadyShowRedPointStates();
            foreach (var item in petList)
            {
                var pet = GetPetLookRedPoint(item);
                pet.UpdatePetStateByRuneState();
            }
        }


        public void AddNeedLookNewRune(PetRuneInfo runeInfo)
        {
            var runerarity = runeInfo.petRuneConfig.runerarity;
            int runeType = runeInfo.petRuneConfig.runetype;
            foreach (var rarity in RuneRaritys)
            {
                if (runerarity <= rarity)
                {
                    break;
                }
                else
                {
                    var key = new Vector2Int(rarity, runeType);
                    if (!NeedLookNewRuneDic.ContainsKey(key))
                    {
                        NeedLookNewRuneDic.Add(key, new List<PetRuneInfo>());
                    }
                    if (!NeedLookNewRuneDic[key].Contains(runeInfo))
                        NeedLookNewRuneDic[key].Add(runeInfo);
                }
            }
        }
        public void RemoveNeedLookNewRune(PetRuneInfo runeInfo)
        {
            var cfg = runeInfo.petRuneConfig;
            var runerarity = cfg.runerarity;
            int runeType = cfg.runetype;
            foreach (var rarity in RuneRaritys)
            {
                if (runerarity <= rarity)
                {
                    break;
                }
                else
                {
                    var key = new Vector2Int(rarity, runeType);
                    if (NeedLookNewRuneDic.ContainsKey(key))
                    {
                        if (NeedLookNewRuneDic[key].Contains(runeInfo))
                            NeedLookNewRuneDic[key].Remove(runeInfo);
                    }
                }
            }
        }

        #endregion
        #region 卸载穿戴符文
        /// <summary>
        /// 装备符文
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnPetRuneEquip(string arg1, List<string> arg2)
        {
            var pet = GetPetLookRedPoint(arg1);

            foreach (var item in arg2)
            {
                var rune = GetLookRuneRedPoint(item);
                pet.EquipOneRune(rune);
                RemoveNeedLookNewRune(rune.PetRuneInfo);
            }
            UpdateAlreadyShowRedPointStates();
            pet.UpdatePetStateByRuneState();
        }
        /// <summary>
        /// 卸下符文
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnPetRuneDischarge(string arg1, List<string> arg2)
        {
            if (!PetLookRedPointDic.ContainsKey(arg1))
            {
                Debug.Log("宠物已经移除");
                return;
            }
            var pet = GetPetLookRedPoint(arg1);

            foreach (var item in arg2)
            {
                var rune = GetLookRuneRedPoint(item);
                pet?.UnEquipOneRune(rune);
            }
            pet?.UpdatePetStateByRuneState();
        }

        #endregion

        #region 操作数据
        private void AddLookRuneRedPoint(LookRuneRedPoint lookRuneRed)
        {
            RedPointRuneDic.Add(lookRuneRed.RuneId, lookRuneRed);
            Vector2Int key = new Vector2Int(lookRuneRed.Rarity, lookRuneRed.Type);
            if (!RarityTypeRedPointRuneDic.ContainsKey(key))
            {
                RarityTypeRedPointRuneDic.Add(key, new List<LookRuneRedPoint>());
            }
            RarityTypeRedPointRuneDic[key].Add(lookRuneRed);
        }

        public LookRuneRedPoint AddLookRuneRedPoint(PetRuneInfo petRuneInfo)
        {
            LookRuneRedPoint lookRuneRed = new LookRuneRedPoint(petRuneInfo, NeedLookNewRuneDic);
            AddLookRuneRedPoint(lookRuneRed);
            return lookRuneRed;
        }
        #endregion
        #region 更新符文红点
        /// <summary>
        /// key 符文类型 value 最大品质
        /// </summary>
        Dictionary<int, int> TempMaxRarityDic = new Dictionary<int, int>();
        /// <summary>
        /// 不会达到最大品质，小于最大品质的符文都会触发红点刷新
        /// </summary>
        /// <param name="rarity"></param>
        /// <param name="runeType"></param>
        private List<LookRuneRedPoint> UpdateRedPointByRarity(int rarity, int runeType)
        {
            //新的符文紅點
            List<LookRuneRedPoint> newRedPointList = new List<LookRuneRedPoint>();
            foreach (var rairty in RuneRaritys)
            {
                if (rairty >= rarity)
                {
                    break;
                }
                else
                {
                    if (GetLookRuneRedPoint(rairty, runeType, out var list))
                    {
                        foreach (var item in list)
                        {
                            if (!LookRuneRedPoint.RedPointList.Contains(item))
                            {
                                if (item.UpdateRedPoint())
                                {
                                    newRedPointList.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            return newRedPointList;
        }
        /// <summary>
        /// 清除所有红点
        /// </summary>
        public void CleanAllRedPoint()
        {
            var redPointList = LookRuneRedPoint.RedPointListToList;
            var petList = new HashSet<string>();
            foreach (var item in redPointList)
            {
                item.CloseRedPoint();
                petList.Add(item.PetIdx);
            }
            foreach (var item in petList)
            {
                var pet = GetPetLookRedPoint(item);
                pet.CloseRedPoint();
            }
            NeedLookNewRuneDic.Clear();
            LookRuneRedPoint.ClearRedPointList();
        }
        #endregion
        #region 读取数据
        public LookRuneRedPoint GetLookRuneRedPoint(string idx)
        {
            if (RedPointRuneDic.TryGetValue(idx, out var value))
            {
                return value;
            }
            Debug.LogError($"not find {idx} in RedPointRuneDic");
            return null;
        }
        public bool GetLookRuneRedPoint(int rarity, int runeType, out List<LookRuneRedPoint> list)
        {
            var key = new Vector2Int(rarity, runeType);
            return RarityTypeRedPointRuneDic.TryGetValue(key, out list);
            //Debug.LogError($"not find {rarity},{runeType} in RarityTypeRedPointRuneDic");
        }
        #endregion

        #region 宠物
        public void AddPet(PetInfo pet)
        {
            var petRedPoint = new PetLookRedPoint(pet);
            PetLookRedPointDic.Add(pet.InsId, petRedPoint);
        }

        public void RemovePet(string petIdx)
        {
            var pet = GetPetLookRedPoint(petIdx);
            pet.RemovePet();
            PetLookRedPointDic.Remove(petIdx);
            Debug.Log("移除宠物=》" + petIdx);
        }

        public PetLookRedPoint GetPetLookRedPoint(string idx)
        {
            if (PetLookRedPointDic.TryGetValue(idx, out var value))
            {
                return value;
            }
            Debug.LogError($"not find {idx} in PetLookRedPointDic");
            return null;
        }
        #endregion
        #region 协议
        /// <summary>
        /// 删除宠物
        /// </summary>
        /// <param name="obj"></param>
        private void OnRemovePet(List<PetInfo> obj)
        {
            foreach (var item in obj)
            {
                RemovePet(item.InsId);
            }
        }

        /// <summary>
        /// 上下阵宠物
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void PetViewManager_TeamChangeAction(PetInfo arg1, bool arg2)
        {
            var pet = GetPetLookRedPoint(arg1.InsId);
            pet.UpdateTeamState();
            //pet.UpdateRedPointState();
        }


        private void OnLookRuneRedPoint()
        {
            CleanAllRedPoint();
        }

        private void OnRemovePetRune(List<PetRuneInfo> obj)
        {
            DeleteLookRune(obj);
        }

        private void OnAddPetRune(List<PetRuneInfo> obj)
        {
            AddNewRune(obj);
        }

        private void PetViewManager_OnNewPetAdd(List<PetInfo> obj)
        {
            foreach (var item in obj)
            {
                AddPet(item);
            }
        }

        #endregion
    }
}
