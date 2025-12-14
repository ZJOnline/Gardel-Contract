using ETHotfix.GameManager;
using ETHotfix.UI;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public enum EquipSkillType
    {
        Normal,
        /// <summary>
        /// 战歌
        /// </summary>
        War
    }
    public partial class PlayerSkillItem : UIControllerBase, ILoopListItem<ISkillViewNewData>, IHeedCallUI
    {
        [UIFieldInit("EquipBtn")]
        public UnityEngine.UI.Image EquipBtn_Image;
        [UIFieldInit("EquipBtn")]
        public ButtonEx EquipBtn_ButtonEx;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Icon")]
        public ButtonEx Icon_ButtonEx;
        [UIFieldInit("Lvl")]
        public UnityEngine.UI.Text Lvl;
        [UIFieldInit("UnEquipBtn")]
        public UnityEngine.UI.Image UnEquipBtn_Image;
        [UIFieldInit("UnEquipBtn")]
        public ButtonEx UnEquipBtn_ButtonEx;
        [UIFieldInit("skillDesc")]
        public GameClass.UI.LocalizationText skillDesc;
        [UIFieldInit("skillName")]
        public GameClass.UI.LocalizationText skillName;
        [UIFieldInit("bg")]
        public UnityEngine.CanvasGroup bg_CanvasGroup;
        [UIFieldInit("bg")]
        public UnityEngine.UI.Image bg_Image;
        [UIFieldInit("UnLock")]
        public UnityEngine.GameObject UnLock;
        [UIFieldInit("equiped")]
        public GameClass.UI.LocalizationImage equiped;
        [UIFieldInit("Btn_Artifact")]
        public UnityEngine.UI.Image Btn_Artifact_Image;
        [UIFieldInit("Btn_Artifact")]
        public ButtonEx Btn_Artifact_ButtonEx;
        [UIFieldInit("Btn_ArtifactTxt")]
        public GameClass.UI.LocalizationText Btn_ArtifactTxt;


        public System.Action<ISkillViewNewData, bool> EquipAction;

        EquipSkillType equipType = EquipSkillType.Normal;

        ISkillViewNewData skillViewData;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PlayerSkillViewSelectArtifactIdTwo };

        public IPointerClickHandler InterableUI => EquipBtn_ButtonEx;

        protected override void OnAwake()
        {
            EquipBtn_ButtonEx.onClick.Add(OnEquip);
            UnEquipBtn_ButtonEx.onClick.Add(OnUnEquip);
            Btn_Artifact_ButtonEx.onClick.Add(OnArtifact);
        }

        private void OnArtifact()
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.MainArtifact))
            {
                CommonTools.FunctionUnLcokTips(Proto.EnumFunction.MainArtifact);
            }
            else
            {
                var artifact = GameDocument.Instance.ArtifactManager.GetArtifact(skillViewData.ArtifactId);
                var artifactView = GameDocument.Instance.UIManager.ShowUI<ArtifactView>().SetPage(artifact, ArtifactView.PageTypeEnum.StarUp);
                var hostView = GameDocument.Instance.UIManager.GetUIViewModel<PlayerSkillView>();
                if (hostView != null)
                {
                    artifactView.SetTeamType(hostView.teamTypeEnum, hostView.battleSubType);
                }
            }
        }
        /// <summary>
        /// 解除技能
        /// </summary>
        private void OnUnEquip()
        {
            EquipAction?.Invoke(skillViewData, false);
            //bool isSucess = await skillViewData.AutoUnEquipSkill();
            //if (isSucess)
            //{
            //    RefreshView();
            //}
        }
        /// <summary>
        /// 装备技能
        /// </summary>
        private void OnEquip()
        {
            EquipAction?.Invoke(skillViewData, true);
            //bool isSucess = await skillViewData.AutoEquipSkill();
            //if (isSucess)
            //{
            //    RefreshView();
            //}
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.PlayerSkillLvlUpdate += PlayerManager_PlayerSkillLvlUpdate;
            EventManager.Regist(HotfixEventId.OnArtifactStarLevelChanged, OnArtifactStarLevelChange);
        }

        private void OnArtifactStarLevelChange(object obj_Artifact)
        {
            if (obj_Artifact is ArtifactObject artifact)
            {
                if (artifact.Id == skillViewData.ArtifactId)
                    RefreshView();
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.PlayerSkillLvlUpdate -= PlayerManager_PlayerSkillLvlUpdate;
            EventManager.UnRegist(HotfixEventId.OnArtifactStarLevelChanged, OnArtifactStarLevelChange);
        }


        private void PlayerManager_PlayerSkillLvlUpdate(int arg1, int arg2)
        {
            if (arg1 == skillViewData.SkillId)
            {
                RefreshView();
            }
        }
        public void SetType(EquipSkillType type)
        {
            equipType = type;
        }
        public void SetData(ISkillViewNewData data)
        {
            skillViewData = data;

            RefreshView();
        }
        void RefreshView()
        {
            var artifact = GameDocument.Instance.ArtifactManager.GetArtifact(skillViewData.ArtifactId);
            if (artifact.StarLevel == 0)
                Btn_ArtifactTxt.text = GameDocument.Instance.StrLib[3520];
            else
                Btn_ArtifactTxt.text = GameDocument.Instance.StrLib[3510];

            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.MainArtifact))
            {
                Btn_Artifact_Image.SetUIGray();
            }
            else
            {
                Btn_Artifact_Image.Recovery();
            }


            Icon_Image.SetSprite(artifact.SkillInfo.SkillConf.skillres);

            skillName.text = GameDocument.Instance.StrLib[artifact.SkillInfo.SkillConf.name];
            bool isLock = artifact.StarLevel == 0;
            int skillSlotId = skillViewData.GetSkillSlotId();
            bool isEquip = skillSlotId >= 1;
            if (isLock)
            {
                EquipBtn_ButtonEx.gameObject.SetActiveEx(false);
                UnEquipBtn_ButtonEx.gameObject.SetActiveEx(false);
            }
            else
            {
                EquipBtn_ButtonEx.gameObject.SetActiveEx(!isEquip);
                UnEquipBtn_ButtonEx.gameObject.SetActiveEx(isEquip);

            }

            equiped.gameObject.SetActive(isEquip);

            if (!isEquip)//该技能未被装备
            {
                int equipNumber = 0;
                for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
                {
                    if (skillViewData.GetSkillIdBySlotId(i) > 0)
                        equipNumber++;
                }
                if (equipNumber == PlayerSkillView.MaxSkillIndex + 1)
                {
                    EquipBtn_ButtonEx.interactable = false;
                }
                else
                {
                    EquipBtn_ButtonEx.interactable = true;
                }
            }
            else//该技能已装备
            {
                switch (skillSlotId)
                {
                    case 1:
                        equiped.SetSprite(UISpriteLoader.PrepareWar._beizhan_jineng1);
                        break;
                    case 2:
                        equiped.SetSprite(UISpriteLoader.PrepareWar._beizhan_jineng2);
                        break;
                }
            }

            Lvl.gameObject.SetActive(!isLock);
            int maxLvl = artifact.MaxStarLevel;
            bool isMax = artifact.StarLimited;
            if (isLock)
            {
                bg_CanvasGroup.alpha = 0.5f;
            }
            else
            {
                bg_CanvasGroup.alpha = 1f;

                if (isMax)
                {
                    Lvl.text = CommonTools.GetLvlString(artifact.StarLevel) + GameDocument.Instance.StrLib[1386];
                }
                else
                {
                    Lvl.text = CommonTools.GetLvlString(artifact.StarLevel);
                }
            }
            skillDesc.text = artifact.SkillInfo.SkillDetail_Total;
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PlayerSkillViewSelectArtifactIdTwo)
            {
                return skillViewData.ArtifactId == 2;
            }
            return false;
        }
    }
}