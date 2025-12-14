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
using GameClass.UI;
namespace ETHotfix
{
    public partial class PetSkillIconItem : UIControllerBase
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Icon")]
        public ButtonEx Icon_ButtonEx;
        [UIFieldInit("Icon")]
        public FloatTipInvoker Icon_FloatTipInvoker;
        [UIFieldInit("Lock")]
        public UnityEngine.UI.Image Lock;
        [UIFieldInit("UnLockLvl")]
        public GameClass.UI.LocalizationText UnLockLvl_LocalizationText;
        [UIFieldInit("UnLockLvl")]
        public UnityEngine.UI.Outline UnLockLvl_Outline;
        [UIFieldInit("Cri")]
        public GameClass.UI.LocalizationImage Cri;
        [UIFieldInit("skillLvl")]
        public GameClass.UI.LocalizationText skillLvl;
        [UIFieldInit("lvlItem")]
        public UnityEngine.UI.Image lvlItem;


        PetBaseProperties petConfig;
        int skillIndex;
        int m_petLvl;
        int m_skillLevel;
        int m_evolveLv;
        PetViewManager manager;
        int m_curSkillId;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
        }

        private void OnSkillShow(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int skillId, int petLvl, int evolveLv)
        {
            if (petConfig != null && skillId == petConfig.skill[skillIndex] && petLvl == this.m_petLvl)
            {
                SkillTipView.PopSkill(screenPos, aligment, offset, petConfig.skill[skillIndex], petLvl, evolveLv);
            }
            else if (petConfig == null && skillId == m_curSkillId && petLvl == this.m_petLvl)
            {
                SkillTipView.PopSkill(screenPos, aligment, offset, m_curSkillId, petLvl, evolveLv);
            }
        }

        protected override void OnShow()
        {
            FloatTipInvoker.SkillPopAction += OnSkillShow;
        }
        protected override void OnHide()
        {
            m_curSkillId = 0;
            if (lvlUpEffect != null)
                lvlUpEffect.Hide();
            if (unLockEffect != null)
                unLockEffect.Hide();
            FloatTipInvoker.SkillPopAction -= OnSkillShow;
        }

        private void SetPetSkillKind(PetSkillConfig skillCfg)
        {
            if (SkillUtil.TryGetTagSpriteByKind(skillCfg.kind, out string spritName))
            {
                Cri.gameObject.SetActive(true);
                Cri.SetSprite(spritName);
            }
            else
            {
                Cri.gameObject.SetActive(false);
            }
        }


        public void SetInfo(PetBaseProperties petConfig, int skillIndex, int petLvl, int evolveLv = 0)
        {
            gameObject.SetActive(true);
            this.petConfig = petConfig;
            this.skillIndex = skillIndex;
            m_petLvl = petLvl;
            m_evolveLv = evolveLv;
            m_curSkillId = petConfig.skill[skillIndex];
            InitView();
        }


        public void SetInfo(int skillId, int skillIndex, int petLvl, int evolveLv)
        {
            gameObject.SetActive(true);
            this.skillIndex = skillIndex;
            this.m_petLvl = petLvl;
            m_curSkillId = skillId;
            m_evolveLv = evolveLv;
            InitView();
        }
        private void InitView()
        {
            Icon_FloatTipInvoker.ParameterId = m_curSkillId;
            Icon_FloatTipInvoker.ParameterId2 = m_petLvl;
            Icon_FloatTipInvoker.ParameterId3 = m_evolveLv;
            PetSkillConfig skillCfg = manager.PetSkillByIdFindId(m_curSkillId);
            if (skillCfg.showonui == 1)
            {
                Icon_Image.SetSprite(skillCfg.icon);
            }
            else
            {
                gameObject.SetActive(false);
                return;
            }
            UpdateView();
            SetPetSkillKind(skillCfg);
        }
        void UpdateView()
        {
            List<Excel.PetSkillLevelConfig> configs = manager.GetPetLevelSkillsBySkillId(m_curSkillId);
            if (configs.Count > 0)
            {
                if (configs[0].unlockevolution > 0)
                {
                    if (configs[0].unlockevolution > m_evolveLv)
                    {
                        Lock.gameObject.SetActive(true);
                        UnLockLvl_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[8893], (configs[0].unlockevolution));
                        m_skillLevel = 0;
                        lvlItem.gameObject.SetActive(false);
                    }
                    else
                    {
                        Lock.gameObject.SetActive(false);
                        m_skillLevel = SkillUtil.GetSkillLvl(m_curSkillId, m_petLvl, m_evolveLv);
                        skillLvl.text = CommonTools.GetLvlString(m_skillLevel);
                        lvlItem.gameObject.SetActive(true);
                    }
                }
                else
                {
                    if (configs[0].unlocklvl > m_petLvl)
                    {
                        Lock.gameObject.SetActive(true);
                        UnLockLvl_LocalizationText.text = CommonTools.GetLvlString(configs[0].unlocklvl);
                        m_skillLevel = 0;
                        lvlItem.gameObject.SetActive(false);
                    }
                    else
                    {
                        Lock.gameObject.SetActive(false);
                        m_skillLevel = SkillUtil.GetSkillLvl(m_curSkillId, m_petLvl, m_evolveLv);
                        skillLvl.text = CommonTools.GetLvlString(m_skillLevel);
                        lvlItem.gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        public void UpdatePetLvl(int petLvl, int evolveLv)
        {
            if (m_curSkillId <= 0 || !gameObject.activeInHierarchy)
                return;
            //Debug.Log("petLvl=>>" + petLvl);
            this.m_petLvl = petLvl;
            int lastSkillLvl = m_skillLevel;
            Icon_FloatTipInvoker.ParameterId2 = petLvl;
            Icon_FloatTipInvoker.ParameterId3 = evolveLv;
            UpdateView();
            if (m_skillLevel > 0)
            {
                if (lastSkillLvl == 0)
                {
                    //播放解锁动画
                    PlayUnLockEffect();
                }
                else if (m_skillLevel > lastSkillLvl)
                {//播放升级动画
                    PlayLvlUpEffect();
                }
            }

        }
        UIEffectObject lvlUpEffect;
        public void PlayLvlUpEffect()
        {
            Debug.Log("PlayLvlUpEffect");
            if (lvlUpEffect != null)
            {
                lvlUpEffect.Show();
                lvlUpEffect.Stop();
                lvlUpEffect.Play();
            }
            else
            {
                lvlUpEffect = CreateUIEffect(UIEffectloader.ui_jinengshengji, gameObject.transform);
            }
        }
        //解锁特效
        UIEffectObject unLockEffect;
        public void PlayUnLockEffect()
        {
            Debug.Log("PlayUnLockEffect");
            PetSkillConfig skillCfg = manager.PetSkillByIdFindId(m_curSkillId);
            GameDocument.Instance.UIManager.ShowUI<PetSkillUnlockView>().SetInfo(m_curSkillId, m_skillLevel);
            if (unLockEffect != null)
            {
                unLockEffect.Show();
                unLockEffect.Stop();
                unLockEffect.Play();
            }
            else
            {
                unLockEffect = CreateUIEffect(UIEffectloader.ui_jinengjiesuo, gameObject.transform);
            }
        }
    }
}