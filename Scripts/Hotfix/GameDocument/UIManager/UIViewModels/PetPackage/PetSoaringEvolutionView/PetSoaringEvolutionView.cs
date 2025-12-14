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
    [UIViewModel("PetSoaringEvolutionView", EnumUIType.Window)]
    public partial class PetSoaringEvolutionView : UIViewModelBase
    {
        IPetDisplay m_petInfo;
        PetDisplay m_rightPet;
        PetDisplay m_leftPet;
        EvolveAgent evolveAgent;
        bool isMaxEvolution;
        List<List<int>> upConsumes;
        protected override void OnAwake()
        {
            okBtn_ButtonEx.onClick.Add(OnEvolution);
            close.onClick.Add(Hide);
            evolveAgent = GameDocument.Instance.PetViewManager.EvolveAgent;
        }
        protected override void OnClickMask()
        {

        }
        private void OnEvolution()
        {
            if (upConsumes != null && ResUtil.TryUseResNotShowTips(upConsumes))
                evolveAgent.ReqPetEvolve(m_petInfo.InsId);
        }

        protected override void OnShow()
        {
            evolveAgent.PetUpdate += EvolveAgent_PetUpdate;
        }

        protected override void OnHide()
        {
            evolveAgent.PetUpdate -= EvolveAgent_PetUpdate;
        }
        private void InitData(IPetDisplay petInfo)
        {
            m_petInfo = petInfo;
            int maxEveLvl = evolveAgent.MaxEvolveLvllDic[petInfo.Id];
            isMaxEvolution = maxEveLvl <= petInfo.EvolveLv;
            int minRarity = evolveAgent.GetEvolveUpRarity(petInfo.EvolveLv);//进化所需的最小品质
            int rarity = Mathf.Max(petInfo.Rarity, minRarity);
            m_rightPet = new PetDisplay(petInfo.Id, petInfo.Level, rarity, petInfo.UpLvl, Mathf.Min(maxEveLvl, petInfo.EvolveLv + 1));
            m_leftPet = new PetDisplay(petInfo.Id, petInfo.Level, rarity, petInfo.UpLvl, Mathf.Min(maxEveLvl, petInfo.EvolveLv));
            PetTypeBgLoder.SetPetType(petInfo.PetType);
            RefreshView();
        }

        public void SetInfo(IPetDisplay petInfo)
        {
            InitData(petInfo);
        }


        private void RefreshView()
        {
            currentPetItem.SetData(new RewardView(m_leftPet));
            nextPetItem.SetData(new RewardView(m_rightPet));
            name.text = m_rightPet.NameWithEvolveLvl;
            typeIcon_Image.SetNotCornerPetType(m_rightPet.PetConfig.pettype);
            typeIcon_FloatTipInvoker.InovkePetTypeTipCfg(m_rightPet.PetConfig.pettype);
            petIcon_RawImage.ShowUIModel(m_rightPet.PetConfig.petid, m_rightPet.EvolveLv);
            var skillIndex = SkillUtil.GetEvolutionIndexSkill(m_leftPet.PetConfig.skill);
            if (skillIndex > 0)
            {
                var skillId = m_leftPet.PetConfig.skill[skillIndex];
                PetSkillIconItem_PetSkillIconItem.SetInfo(skillId, skillIndex, m_leftPet.Level, m_leftPet.EvolveLv);
                PetSkillConfig skillItem = GameDocument.Instance.PetViewManager.PetSkillByIdFindId(skillId);
                skillName.text = GameDocument.Instance.StrLib[skillItem.skillname];

                skillTip.text = SkillUtil.GetSkillDesc(skillId,1);
            }
            if (isMaxEvolution)
            { //已达最大进化等级
                consumebars_UIControlPool.Hide();
                okBtnText.text = GameDocument.Instance.StrLib[1246];

                okBtn_ButtonEx.interactable = false;
                tip.gameObject.SetActive(false);
            }
            else
            {
                consumebars_UIControlPool.Show();
                PetEvolveCfg petEvolveCfg = evolveAgent.GetPetEvolveCfg(m_petInfo.Id, m_petInfo.EvolveLv);
                if (petEvolveCfg != null)
                {
                    upConsumes = petEvolveCfg.upconsume;
                    consumebars_UIControlPool.UpdateList<List<int>, ConsumeBar>(upConsumes);
                }

                okBtnText.text = GameDocument.Instance.StrLib[8890];
                int evolveUpRarity = evolveAgent.GetEvolveUpRarity(m_petInfo.EvolveLv);
                if (evolveUpRarity > m_petInfo.Rarity)
                {
                    tip.gameObject.SetActive(true);
                    rarityTip.text = string.Format(GameDocument.Instance.StrLib[8892], GameDocument.Instance.StrLib[evolveUpRarity.GetPetRarityCfg().tag]);
                    okBtn_ButtonEx.interactable = false;
                }
                else
                {
                    tip.gameObject.SetActive(false);
                    okBtn_ButtonEx.interactable = true;
                }
            }
        }

        private void EvolveAgent_PetUpdate(PetInfo petInfo)
        {
            InitData(petInfo);
            petIcon_RawImage.SetUIModelAnimation(petInfo.PetConfig.petawakeaction);
        }

    }
}