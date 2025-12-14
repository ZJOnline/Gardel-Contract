using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 宠物进化功能
    /// </summary>
    public class EvolveAgent
    {
        /// <summary>
        /// 宠物进化最大等级
        /// </summary>
        public Dictionary<int, int> MaxEvolveLvllDic = new Dictionary<int, int>();
        /// <summary>
        /// x:id y:lvl
        /// </summary>
        private Dictionary<Vector2Int, PetEvolveCfg> PetEvolveCfg = new Dictionary<Vector2Int, PetEvolveCfg>();
        private Dictionary<int, int> EvolveRarityCondtionDic = new Dictionary<int, int>();
        public event System.Action<PetInfo> PetUpdate;

        private void InitEvolveCfg()
        {
            var petEvolveCfgs = GameDocument.Instance.ExcelLoader.GetExcelData<PetEvolveCfg>();
            foreach (PetEvolveCfg cfg in petEvolveCfgs)
            {
                int petid = cfg.id / 100;
                int evolvelv = cfg.id % 100;
                if (MaxEvolveLvllDic.ContainsKey(petid))
                {
                    if (MaxEvolveLvllDic[petid] < evolvelv)
                    {
                        MaxEvolveLvllDic[petid] = evolvelv;
                    }
                }
                else
                {
                    MaxEvolveLvllDic.Add(petid, evolvelv);
                }
                PetEvolveCfg.Add(new Vector2Int(petid, evolvelv), cfg);
            }
            var rarityList = GameDocument.Instance.GameConfig.evolveneedrarity;
            for (int i = 0; i < rarityList.Count; i++)
            {
                EvolveRarityCondtionDic.Add(i, rarityList[i]);
            }
        }
        public void Init()
        {
            InitEvolveCfg();
        }
        public PetEvolveCfg GetPetEvolveCfg(int petId, int evolveLv)
        {
            Vector2Int key = new Vector2Int(petId, evolveLv);
            if (PetEvolveCfg.TryGetValue(key, out var value))
            {
                return value;
            }
            return default;
        }
        public bool CanEvolve(int petId)
        {
            return GetPetEvolveCfg(petId, 1) != null;
        }
        /// <summary>
        /// 获得宠物进化所需的品质条件
        /// </summary>
        /// <param name="petId"></param>
        /// <param name="evolveLvl"></param>
        /// <returns></returns>
        public int GetEvolveUpRarity(int evolveLvl)
        {
            if (EvolveRarityCondtionDic.TryGetValue(evolveLvl, out int rarity))
            {
                return rarity;
            }
            return default;
        }
        public async void ReqPetEvolve(string petID)
        {
            var response = await MessageSendHelper.CsPetevolve(new CS_PetEvolve() { PetId = petID });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(response.PetId);
                petInfo.petProto.EvolveLv = response.PetEvolveLv;
                GameDocument.Instance.PetViewManager.UpdatePetInfo(petInfo);
                PetUpdate?.Invoke(petInfo);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
    }
}