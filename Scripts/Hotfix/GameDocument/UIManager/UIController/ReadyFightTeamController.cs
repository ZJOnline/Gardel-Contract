using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.PetUtils;
using GPCommon;

namespace ETHotfix
{
    public class ReadyFightTeamController : UIControllerBase
    {
        [UIFieldInit("BondController")]
        public ETHotfix.BondController BondController;
        [UIFieldInit("BondControllerInfo")]
        public List<UnityEngine.UI.Text> BondControllerInfo;
        [UIFieldInit("SkillBtnGroup")]
        public SkillBtnGroupController SkillBtnGroup;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public ETHotfix.RollingAdnShinyNumber BattlePower_RollingAdnShinyNumber;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("BattlePower")]
        public Coffee.UIExtensions.UIShiny BattlePower_UIShiny;
        [UIFieldInit("Gird")]
        public ETHotfix.UIControlPool Gird_UIControlPool;
        [UIFieldInit("Gird")]
        public UnityEngine.UI.GridLayoutGroup Gird_GridLayoutGroup;
        [UIFieldInit("ResonanceController")]
        public ETHotfix.ResonanceController ResonanceController;
        [UIFieldInit("AddOrSubPower")]
        public UnityEngine.GameObject AddOrSubPower;
        [UIFieldInit("PowerPercentText")]
        public RollNumberText PowerPercentText;
        [UIFieldInit("AddOrSubFlag")]
        public CImage AddOrSubFlag;

        private IList<ReadyFightPetInfo> petDisplays;

        List<VibrationInfo> petTeamResonances;
        List<VibrationInfo> disableTeamResonances;
        List<IBasePet> vs;

        private long currBattlePower;
        protected override void OnAwake()
        {
            petTeamResonances = new List<VibrationInfo>();
            disableTeamResonances = new List<VibrationInfo>();
            BattlePower_RollingAdnShinyNumber.IsPlayRoll = false;
        }

        protected override void OnShow()
        {

        }

        /// <summary>
        /// 原始战斗力（加减状态计算）
        /// </summary>
        /// <param name="power"></param>
        public void SetOriginPower(long power)
        {
            if (power <= 0 || currBattlePower == power)
            {
                AddOrSubPower.gameObject.SetActiveEx(false);
                return;
            }
            var p = Mathf.Abs(currBattlePower - power) / power;
            if (p <= 0)
            {
                AddOrSubPower.gameObject.SetActiveEx(false);
                return;
            }
            AddOrSubPower.gameObject.SetActiveEx(true);
            if (currBattlePower > power)
            {
                AddOrSubFlag.SetSprite(UISpriteLoader.UIBase2._common_xly_jiantou2);
                PowerPercentText.color = Color.green;
            }
            else
            {
                AddOrSubFlag.SetSprite(UISpriteLoader.UIBase2._common_xly_jiantou1);
                PowerPercentText.color = Color.red;
            }

            // PowerPercentText.text = p.ToString("P");
            PowerPercentText.SetNumber(Mathf.FloorToInt(p * 10000.0f), OnPercentFormatFunc);
        }

        private string OnPercentFormatFunc(long arg)
        {
            return (arg / 100.0f) + "%";
        }
        public void SetTeamInfo(TeamTypeEnum teamTypeEnum, BattleSubTypeEnum battleSubType, List<ReadyFightPetInfo> petDisplays)
        {
            this.petDisplays = petDisplays;
            BondControInit();
            for (int i = petDisplays.Count; i < 15; i++)
            {
                this.petDisplays.Add(null);
            }
            vs = new List<IBasePet>();
            foreach (var item in petTeamResonances)
            {
                foreach (IBasePet pet in item.Pets)
                {
                    vs.Add(pet);
                }
            }
            Gird_UIControlPool.UpdateList<ReadyFightPetInfo, ReadyFightTeamItemController>(petDisplays, (item) =>
             {
                 if (item != null && item.petInfo != null && item.petInfo.PetDisplay != null)
                     item.SetResonance(VibrationManager.Ins.IsPetTeamResonance(vs, item.petInfo.PetDisplay));
             });
            // List<IPetDisplay> displays = new List<IPetDisplay>();
            // foreach (var it in petDisplays)
            // {
            //     if (it != null)
            //     {
            //         IPetDisplay petDisplay = it.PetDisplay;
            //         if (petDisplay != null)
            //         {
            //             displays.Add(petDisplay);
            //         }
            //     }
            // }
            currBattlePower = GameDocument.Instance.PrepareWarManager.GetSelfAbility(battleSubType, teamTypeEnum);
            SetOriginPower(GameDocument.Instance.PrepareWarManager.GetOriginSelfAbility(battleSubType, teamTypeEnum));
            BattlePower_RollingAdnShinyNumber.SetNumber(currBattlePower);
            if (battleSubType == BattleSubTypeEnum.BsteFestivalBoss)
            {
                SkillBtnGroup.gameObject.SetActive(false);
            }
            else
            {
                SkillBtnGroup.gameObject.SetActive(true);

            }
            SkillBtnGroup.SetData(teamTypeEnum, battleSubType, false);
        }

        public void SetRedTeamInfo(IList<ReadyFightPetInfo> petDisplays, int skillId1 = 0, int skillId2 = 0)
        {
            this.petDisplays = petDisplays;
            BondControInit();
            for (int i = petDisplays.Count; i < 15; i++)
            {
                this.petDisplays.Add(null);
            }
            vs = new List<IBasePet>();
            foreach (var item in petTeamResonances)
            {
                foreach (IBasePet pet in item.Pets)
                {
                    vs.Add(pet);
                }
            }
            Gird_UIControlPool.UpdateList<ReadyFightPetInfo, ReadyFightTeamItemController>(petDisplays, (item) =>
            {
                if (item != null && item.petInfo != null && item.petInfo.PetDisplay != null)
                {
                    item.SetResonance(VibrationManager.Ins.IsPetTeamResonance(vs, item.petInfo.PetDisplay));
                }
            });
            BattlePower_RollingAdnShinyNumber.Hide();
            SkillBtnGroup.SetEnemySkill(skillId1, skillId2);
        }
        public void SetNumber(long BattlePower)
        {
            BattlePower_RollingAdnShinyNumber.Show();
            BattlePower_RollingAdnShinyNumber.SetNumber(BattlePower);
        }
        public void UpdateBlood(Dictionary<string, int> keyValuePairs)
        {
            foreach (var item in this.petDisplays)
            {
                if (item.PetDisplay != null)
                {
                    item.SetBlood(1000);
                    if (keyValuePairs.ContainsKey(item.PetDisplay.InsId))
                    {
                        item.SetBlood(keyValuePairs[item.PetDisplay.InsId]);
                    }
                }
            }
            Gird_UIControlPool.UpdateList<ReadyFightPetInfo, ReadyFightTeamItemController>(petDisplays, (item) =>
            {
                if (item != null && item.petInfo != null && item.petInfo.PetDisplay != null)
                {
                    item.SetResonance(VibrationManager.Ins.IsPetTeamResonance(vs, item.petInfo.PetDisplay));
                }
            });
        }

        private void BondControInit()
        {
            Dictionary<PetType, int> bondData = new Dictionary<PetType, int>();
            bondData.Clear();
            for (int i = (int)PetType.Nature; i <= (int)PetType.Hell; i++)
            {
                var count = petDisplays.Where(s => s != null && s.PetDisplay.PetType == i).Count();
                bondData[(PetType)i] = count;
            }
            List<IPetDisplay> tempList = new List<IPetDisplay>();
            foreach (var item in this.petDisplays)
            {
                if (item != null && item.PetDisplay != null)
                {
                    tempList.Add(item.PetDisplay);
                }
            }
            petTeamResonances = VibrationManager.Ins.GetTeamVibration(tempList, disableTeamResonances);
            ResonanceController.SetData(petTeamResonances, disableTeamResonances);
            BondController.SetData(bondData);
            for (PetType i = PetType.Nature; i <= PetType.Hell; i++)
            {
                var level = BondController.GetCurrentLevel(i);
                var config = PetBondUtil.GetPetBondConfig((int)i, level);
                if (((int)i - 1) < BondControllerInfo.Count)
                {
                    BondControllerInfo[(int)i - 1].gameObject.SetActive(config != null);
                    if (config != null)
                    {
                        BondControllerInfo[(int)i - 1].text = GameDocument.Instance.StrLib[config.desc3];
                    }
                }
            }

        }

    }
}
