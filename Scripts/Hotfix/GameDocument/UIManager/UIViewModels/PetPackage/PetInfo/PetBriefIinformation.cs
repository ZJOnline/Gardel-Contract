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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("PetBriefIinformation", EnumUIType.Window)]
    public partial class PetBriefIinformation : UIViewModelBase
    {
        PetBaseProperties petConfig;
        PetViewManager manager;
        public System.Action<PetBriefIinformation> HideAction;
        List<PetResonanceInfoData> petResonanceInfoDatas = new List<PetResonanceInfoData>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            Btn_Close.onClick.Add(Hide);
            mask.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, (a) => OnMask());
        }
        protected override void OnHide()
        {
            HideAction?.Invoke(this);
        }
        protected void OnMask()
        {
            //当有floattip打开时，不能关闭
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<SkillTipView>() || !GameDocument.Instance.UIManager.GetUIViewModel<SkillTipView>().IsShowTip)
                Hide();
        }
        public void SetInfo(int petID)
        {
            petConfig = manager.FindPetCfgByBookId(petID);
            typeIcon_Image.SetNotCornerPetType(petConfig.pettype);
            typeIcon_FloatTipInvoker.InovkePetTypeTipCfg(petConfig.pettype);
            petIcon.ShowUIModel(petID);
            name.text = GameDocument.Instance.StrLib[petConfig.petname];
            tags_UIControlPool.UpdateList<int, PetTagItem>(petConfig.pettag);
            petinfoDesc.text = GameDocument.Instance.StrLib[petConfig.story];
            PetTypeBgLoder.SetPetType(petConfig.pettype);
            //for (int i = 0; i < skillInfoItems_SkillInfoItem.Count; i++)
            //{
            //    skillInfoItems_SkillInfoItem[i].Hide();
            //}

            //int j = 0;
            //for (int i = 0; i < petConfig.skill.Count; i++)
            //{
            //    PetSkillConfig skillItem = manager.PetSkillByIdFindId(petConfig.skill[i]);
            //    if (skillItem.showonui == 1)
            //    {
            //        if (skillInfoItems_SkillInfoItem.Count <= j)
            //        {
            //            Debug.LogError($"宠物 id=>>{petConfig.petid}多配置了多余{skillInfoItems_SkillInfoItem.Count}个技能");
            //            continue;
            //        }
            //        PetSkillConfig skillCfg = manager.PetSkillByIdFindId(petConfig.skill[i]);
            //        skillInfoItems_SkillInfoItem[j].SetInfo(skillCfg);
            //        j++;
            //    }
            //}

            for (int i = 0; i < skillIcons_PetSkillIconItem.Count; i++)
            {
                skillIcons_PetSkillIconItem[i].Hide();
            }

            int j = 0;
            int evolutionIndex = -1;
            int maxLvl = petConfig.maxrarity.GetPetMaxLvlByRarity();
            for (int i = 0; i < petConfig.skill.Count; i++)
            {
                PetSkillConfig skillItem = manager.PetSkillByIdFindId(petConfig.skill[i]);
                if (skillItem != null && skillItem.showonui == 1)
                {
                    if (skillItem.kind != (int)FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Evolution)
                    {
                        if (skillIcons_PetSkillIconItem.Count <= j)
                        {
                            Debug.LogError($"宠物 id=>>{petConfig.petid}多配置了多余{skillIcons_PetSkillIconItem.Count}个技能");
                            continue;
                        }
                        skillIcons_PetSkillIconItem[j].SetInfo(petConfig, i, maxLvl);
                        j++;
                    }
                    else
                    {
                        evolutionIndex = i;
                    }
                }
            }
            if (evolutionIndex >= 0)
            {
                EvolutionSkillIconItem_PetSkillIconItem.Show();
                if (manager.EvolveAgent.MaxEvolveLvllDic.TryGetValue(petID, out int maxEvolution))
                {
                    EvolutionSkillIconItem_PetSkillIconItem.SetInfo(petConfig, evolutionIndex, maxLvl, maxEvolution);
                }
                else
                {
                    EvolutionSkillIconItem_PetSkillIconItem.Hide();
                }
            }
            else
            {
                EvolutionSkillIconItem_PetSkillIconItem.Hide();
            }
            // Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> dic =  ResonanceManager.Ins.GetMapResonancesOfPet(petConfig.petid);

            //petResonanceInfoDatas.Clear();
            //foreach (var it in dic)
            //{
            //    PetResonanceInfoData data = new PetResonanceInfoData();
            //    data.PetInfo = GameDocument.Instance.PetMapManager.FindPetMapByBookId(petConfig.petid);
            //    data.Cfg = it.Key;
            //    data.NeedPets = it.Value;
            //    data.IsUnLock = true;
            //    foreach (var pet in it.Value)
            //    {
            //        if (string.IsNullOrEmpty(pet.InsId))
            //        {
            //            data.IsUnLock = false;
            //            break;
            //        }
            //    }
            //    petResonanceInfoDatas.Add(data);
            //}
            //petResonanceInfoDatas = petResonanceInfoDatas.OrderByDescending((it) => it.Cfg.id).ToList();
            //for (int i = 0; i < petResonanceInfoDatas.Count; i++)
            //{
            //    petResonanceInfoDatas[i].Index = i + 1;
            //}
            //petResonances_UIControlPool.UpdateList<PetResonanceInfoData, PetMaxResonanceItem>(petResonanceInfoDatas);

            List<VibrationInfo> list = VibrationManager.Ins.GetMapVibrationOfPet(petConfig.petid);
            list = list.OrderByDescending((s) => s.Cfg.id).ToList();
            petResonances_UIControlPool.UpdateList<VibrationInfo, PetVibrationItem>(list, (s) => s.SetInfo(petConfig.petid));
            skillInfosScrollView_ScrollRect.verticalNormalizedPosition = 1;
            descScrollView_ScrollRect.verticalNormalizedPosition = 1;
        }

        public void SetPetInfo(PetInfo petInfo)
        {
            if (petInfo != null)
            {
                SetInfo(petInfo.PetConfig.petid);
            }
        }

        public void SetPetConfigId(int petid)
        {
            SetInfo(petid);
        }
    }
}