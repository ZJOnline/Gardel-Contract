using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ETModel;
using System;

namespace ETHotfix
{
    [UIViewModel("MainLinePassTeam", EnumUIType.Window)]
    public partial class MainLinePassTeam : UIViewModelBase
    {
        public RecentPassed recent;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

        }

        protected override void OnShow()
        {
            FloatTipInvoker.SkillPopAction += OnSkillShow;
        }
        protected override void OnHide()
        {
            FloatTipInvoker.SkillPopAction -= OnSkillShow;
        }

        private void OnSkillShow(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int skillId, int skillLevel, int evolveLv)
        {
            if (skillId != 0)
            {
                SkillTipView.PopSkill(screenPos, aligment, offset, skillId, skillLevel, evolveLv);
            }
        }

        public void SetData(RecentPassed rrecent, string title = null)
        {
            if (!string.IsNullOrEmpty(title))
            {
                TitleText_LocalizationText.text = title;
            }
            else
            {
                TitleText_LocalizationText.text = GameDocument.Instance.StrLib[3002];
            }
            long power = 0;
            for (int i = 0; i < PetItems_MainLinePassTeamPetItem.Count; i++)
            {
                var info = rrecent.Pets.FirstOrDefault(s => s != null && (int)s.Position == i + 1);
                PetItems_MainLinePassTeamPetItem[i].SetData(info, rrecent.AvatarBorder, rrecent.AvatarId, rrecent.PlayerName, rrecent.AvatarBorderRank, rrecent.Artifact.ToList(),
                    PetUtils.PetTools.GetArtifactPropertys(rrecent.ArtifactAdditionKeys, rrecent.ArtifactAdditionValues), rrecent.NewTitleId.ToList(), rrecent.PlayerIdx);
                if (info != null)
                {
                    power += info.Pet.Ability;
                }
            }
            Name.text = rrecent.PlayerName;
            Lv.text = rrecent.PlayerLv.ToString();
            Vip.text = rrecent.VipLv.ToString();

            RollingAdnShinyNumber_Text.text = power.ToKMString();
            AvatarController.SetData(rrecent.AvatarBorder, rrecent.AvatarId, rrecent.AvatarBorderRank);
            TitleIdentifyControl_TitleIdentifyControl.gameObject.SetActive(rrecent.TitleId > 0);
            TitleIdentifyControl_TitleIdentifyControl.SetTitle(rrecent.TitleId);
            OneLock.gameObject.SetActive(false);
            TwoLock.gameObject.SetActive(false);
            OneSkillImage_Image.gameObject.SetActive(false);
            TwoSkillImage_Image.gameObject.SetActive(false);
            var one = rrecent.Skills.FirstOrDefault(s => s != null && (int)s.Position == 1);
            OneSkillImage_Image.gameObject.SetActive(one != null);
            if (one != null)
            {
                var skill = GameDocument.Instance.PrepareWarManager.FindSkillConfigById(one.SkillCfgId);
                if (skill != null)
                {
                    OneSkillImage_Image.SetSprite(skill.skillres);
                    OneSkillImage_FloatTipInvoker.ParameterId = skill.id;
                    OneSkillImage_FloatTipInvoker.ParameterId2 = one.SkillLevel;
                    OneSkillImage_FloatTipInvoker.ParameterId3 = 0;
                }
            }
            var two = rrecent.Skills.FirstOrDefault(s => s != null && (int)s.Position == 2);
            TwoSkillImage_Image.gameObject.SetActive(two != null);
            if (two != null)
            {
                var skill = GameDocument.Instance.PrepareWarManager.FindSkillConfigById(two.SkillCfgId);
                if (skill != null)
                {
                    TwoSkillImage_Image.SetSprite(skill.skillres);
                    TwoSkillImage_FloatTipInvoker.ParameterId = skill.id;
                    TwoSkillImage_FloatTipInvoker.ParameterId2 = two.SkillLevel;
                    TwoSkillImage_FloatTipInvoker.ParameterId3 = 0;
                }
            }
        }
    }



}
