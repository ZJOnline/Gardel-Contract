using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using Excel;
using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.Skill;

namespace ETHotfix
{
    [UIViewModel("BossInfoView", EnumUIType.Window)]
    public partial class BossInfoView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            GoldCurrencyBar.SetType(MoneyType.Gold);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            property_CommToggle.ChoesIt();
            //SetBossInfo(303201);
        }

        public void SetBossInfo(int fightMakeId)
        {

            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(fightMakeId);

            var enemy = enemys.FirstOrDefault(s => s.isBoss = true);
            if (enemy != null)
            {
                var power = FightPowerUtils.GetFightMakeSumFight(fightMakeId);
                RollingAdnShinyNumber_RollingAdnShinyNumber.SetNumber(power);
                petIcon_RawImage.ShowUIModel(enemy.spineCfgId, enemy.petEvolutionLvl);
                if (enemy.skillList != null)
                {
                    for (int i = 0; i < skill1_PetSkillIconItem.Count; i++)
                    {
                        skill1_PetSkillIconItem[i].gameObject.SetActive(i < enemy.skillList.Count);
                        if (i < enemy.skillList.Count)
                        {
                            skill1_PetSkillIconItem[i].SetInfo(enemy.skillList[i].skillId, i, enemy.petLevel, enemy.petEvolutionLvl);
                        }
                    }
                }
                level.text = enemy.petLevel.ToString();
                Dictionary<int, int> properties = new Dictionary<int, int>();
                foreach (var item in enemy.property)
                {
                    int ret = (int)item.Key;
                    if (ret < 10)
                    {
                        properties.Add(ret, (int)item.Value);
                    }
                }
                var config = PetConfigUtil.GetPetConfig(enemy.petCfgId);
                if (config != null)
                {
                    properties.Add(11, config.shoottarget);
                    for (int i = 0; i < PetTagItem.Count; i++)
                    {
                        if (config.pettag.Count > i)
                        {
                            PetTagItem[i].Show();
                            int tag = config.pettag[i];
                            PetTagItem[i].SetTag(tag);
                        }
                        else
                        {
                            PetTagItem[i].Hide();
                        }
                    }
                    petrarityIcon.SetPetQualitIcon(config.startrarity);
                    petrarityText_LocalizationText.text = CommonTools.GetPetQualitName(config.startrarity);
                    name.text = GameDocument.Instance.StrLib[enemy.name];
                    PetTypeBgLoder.SetPetType(config.pettype);

                }
                PetPropertiesView_PetPropertiesView.InitInfo(properties);
            }
        }


    }
}
