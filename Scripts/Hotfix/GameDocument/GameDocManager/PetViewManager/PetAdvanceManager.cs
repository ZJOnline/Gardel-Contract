/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/23 19:11:10
* 文件名：PetAdvanceManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
    /// 【本类功能简述】
    /// </summary>
    public class PetAdvanceManager : GameDocManagerBase
    {
        private PetViewManager petManager => GameDoc.PetViewManager;
        public event Action<List<RewardView>> OnPetAdvance;
        public event Action OnPetAdvanceError;
        /// <summary>
        /// key: 品质、种族
        /// </summary>
        public Dictionary<Vector2Int, AdvancedSoulConfig> AdvancedSoulDic = new Dictionary<Vector2Int, AdvancedSoulConfig>();
        /// <summary>
        /// key 物品id  value 条件（品质，种族）
        /// </summary>
        public Dictionary<int, Vector2Int> ItemId_CondtionDic = new Dictionary<int, Vector2Int>();
        List<AdvancedSoulConfig> sortAdvanceSoulCfgs = new List<AdvancedSoulConfig>();
        public List<int> SortAdvanceSoulIds = new List<int>();
        Dictionary<PetType, List<int>> soulItemDic = new Dictionary<PetType, List<int>>();
        protected override void OnInit()
        {

            var advancedSoulConfig = GameDocument.Instance.ExcelLoader.GetExcelData<AdvancedSoulConfig>();
            foreach (AdvancedSoulConfig cfg in advancedSoulConfig)
            {
                var key = new Vector2Int(cfg.rarity, cfg.petclass);
                AdvancedSoulDic.Add(key, cfg);
                sortAdvanceSoulCfgs.Add(cfg);
                SortAdvanceSoulIds.Add(cfg.itemid);
                ItemId_CondtionDic.Add(cfg.itemid, key);
            }
            for (int i = (int)PetType.All; i <= (int)PetType.Hell; i++)
            {
                PetType petType = (PetType)i;
                soulItemDic.Add(petType, new List<int>());
            }
        }
        public override void Reset()
        {

        }

        public void PetAdvance()
        {
            RepeatedField<PetRarityUp> petRarityUp = new RepeatedField<PetRarityUp>();
            var pet = GetRarityUp(petManager.currentSetting.PetAdvance.AdvancedPetId, petManager.currentSetting.PetAdvance.AdvanceResourcesList);
            petRarityUp.Add(pet);
            PetAdvance(petRarityUp);
        }

        public void PetAdvance(List<List<PetAdvanceResources>> petIds)
        {
            RepeatedField<PetRarityUp> petRarityUp = new RepeatedField<PetRarityUp>();
            foreach (var list in petIds)
            {
                petRarityUp.Add(GetRarityUp(list[0].PetId, list.GetRange(1, list.Count - 1)));
            }
            PetAdvance(petRarityUp);
        }

        public PetRarityUp GetRarityUp(string petId, List<PetAdvanceResources> petRes)
        {
            var materialPets = new RepeatedField<string>();
            var materialItems = new RepeatedField<int>();
            foreach (var it in petRes)
            {
                if (!string.IsNullOrEmpty(it.PetId))
                    materialPets.Add(it.PetId);
                if (it.ItemId != 0)
                {
                    materialItems.Add(it.ItemId);
                }
            }
            return new PetRarityUp()
            {
                PetId = petId,
                MaterialPets = materialPets,
                MaterialItems = materialItems

            };
        }
        public async void PetAdvance(RepeatedField<PetRarityUp> petRarityUp)
        {
            var response = await MessageSendHelper.CsPetrarityup(new CS_PetRarityUp() { UpList = petRarityUp });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //TipsView.ShowTipsView(GameDoc.StrLib[1447]);
                petManager.currentSetting.CleaAdvance();
                List<RewardView> rewardViews = new List<RewardView>();
                foreach (var it in petRarityUp)
                {
                    PetInfo pet = petManager.FindPetInfoByIdx(it.PetId);
                    if (pet != null)
                    {
                        PetInfo targetPet = new PetInfo(pet.PetConfig, pet.Rarity);
                        targetPet.petProto.PetLvl = pet.Level;
                        RewardView rewardView = new RewardView(RewardTypeEnum.RtePet, pet.Id, 1);
                        rewardView.ExtraParameter = targetPet;
                        rewardViews.Add(rewardView);
                    }
                }
                foreach (var it in response.SourceReturn)
                {
                    rewardViews.Add(new RewardView(it));
                }
                foreach (var it in response.RuneReward)
                {
                    RewardView item = new RewardView(RewardTypeEnum.RteRune, it.CfgId, 1);
                    item.ExtraParameter = new LevelData() { Level = it.Level };
                    rewardViews.Add(item);
                }
                OnPetAdvance?.Invoke(rewardViews);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                OnPetAdvanceError?.Invoke();
            }
        }
        /// <summary>
        /// 一键进阶
        /// </summary>
        public void OneKeyAdvance(List<List<PetAdvanceResources>> pets)
        {
            PetAdvance(pets);
        }

        public AdvancedSoulConfig GetAdvancedSoulCfg(int rarity, int petType)
        {
            var key = new Vector2Int(rarity, petType);
            if (AdvancedSoulDic.TryGetValue(key, out var value))
            {
                return value;
            }
            return null;
        }
        /// <summary>
        /// 获得背包里能够进阶的灵魂物品 pettype为0表示通用种族
        /// </summary>
        /// <param name="rarity"></param>
        /// <param name="petType"></param>
        /// <returns></returns>
        public int GetBagAdvancedSoulId(int rarity, int petType)
        {
            var advanceSoulcfg = GetAdvancedSoulCfg(rarity, petType);
            if (advanceSoulcfg == null)
                return 0;
            if (GameDocument.Instance.BagManager.GetItemNumber(advanceSoulcfg.itemid) > 0)
            {
                return advanceSoulcfg.itemid;
            }
            return 0;
        }
        public Vector2Int GetAdvancedSoulCondtion(int itemId)
        {
            if (ItemId_CondtionDic.TryGetValue(itemId, out var value))
            {
                return value;
            }
            return default;
        }
        public Dictionary<PetType, List<int>> GetAdvanceSoulItems()
        {
            foreach (var item in soulItemDic)
            {
                item.Value.Clear();
            }
            foreach (var item in sortAdvanceSoulCfgs)
            {
                var itemId = item.itemid;
                if (GameDoc.BagManager.GetItemNumber(itemId) > 0)
                {
                    PetType petType = (PetType)item.petclass;
                    if (petType != PetType.All)
                    {
                        soulItemDic[PetType.All].Add(itemId);
                    }
                    else
                    {
                        for (int i = (int)PetType.All + 1; i <= (int)PetType.Hell; i++)
                        {
                            PetType type = (PetType)i;
                            soulItemDic[type].Add(itemId);
                        }
                    }
                    soulItemDic[petType].Add(itemId);
                }
            }
            return soulItemDic;
        }
    }
}