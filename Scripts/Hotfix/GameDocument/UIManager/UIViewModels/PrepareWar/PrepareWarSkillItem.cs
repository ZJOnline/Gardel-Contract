using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using UnityEngine.EventSystems;
using System;
using ETHotfix.GameManager;
using System.Linq;
using DG.Tweening;
using ETHotfix.Proto;
using ETHotfix.UI;

namespace ETHotfix
{
    public class PrepareWarSkillItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("SkillImage")]
        public Image SkillImage;

        [UIFieldInit("addSkillImage")]
        public Image addImage;

        [UIFieldInit("PrepareWarSkillItem")]
        public Image ItemBg;

        [UIFieldInit("PrepareWarSkillItem")]
        public FloatTipInvoker ItemTip;

        [UIFieldInit("addSkillImage")]
        public DOTweenAnimation addImageAnim;
        public int CurPos { get; private set; }

        private List<PrepareWarSkillItem> prepareWarSkillItems;

        private bool m_interactable = true;

        private bool m_lock = false;
        public bool Interactable
        {
            get { return m_interactable; }
            set
            {
                if (m_interactable == value) return;
                m_interactable = value;
                UpStauts();
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PrepareWarViewSelectSkillIndexTwo };

        public IPointerClickHandler InterableUI => ItemBg.gameObject.GetComponent<EventTrigger>();

        public bool LockStatus;


        public Action<PrepareWarSkillItem> ClickAction;
        public int SkillId;
        public int SkillLevel;
        private Coroutine effect;
        private bool setPerfect;

        protected override void OnAwake()
        {
          ItemBg.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClick);

        }
        protected override void OnShow()
        {
            FloatTipInvoker.SkillPopAction += OnSkillShow;
            GameDocument.Instance.PrepareWarManager.TeamSkillUpdate += PrepareWarManager_TeamSkillUpdate;
            EventManager.Regist(ETModel.EventId.TheWarSkillUpdate, OnWarEquipUpdate);
            EventManager.Regist(HotfixEventId.OnArtifactStarLevelChanged, PlayerManager_PlayerSkillLvlUpdate);
        }

        private void PlayerManager_PlayerSkillLvlUpdate(object obj_artifact)
        {
            if (SkillId == 0)
            {
                var count = GameDocument.Instance.ArtifactManager.GetAllArtifact().Where(s => s.IsLocked == false).Count();
                m_lock = !(count >= 2);
                UpStauts();
            }
        }

        private void PrepareWarManager_TeamSkillUpdate(TeamNumEnum arg1, int index, int skillId)
        {
            if (gameObject.transform.GetSiblingIndex() + 1 == index)
            {
                setSkill(skillId, prepareWarSkillItems, false, false, setPerfect, SkillLevel);
            }
            else
            {
                UpStauts();
            }
        }

        private void OnSkillShow(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int skillId, int petLvl, int evolveLv)
        {
            if (skillId != 0 && skillId == SkillId)
            {
                SkillTipView.PopSkill(screenPos, aligment, offset, SkillId,SkillLevel==-1 ? GameDocument.Instance.PlayerManager.GetSkillLvl(SkillId): SkillLevel, evolveLv);
            }
        }

        private void OnClick(BaseEventData baseEvent)
        {
            if (Interactable)
                ClickAction?.Invoke(this);
        }

        public void setSkill(int skillId, List<PrepareWarSkillItem> allskillItem, bool showEffect = false, bool showTips = false, bool setPerfect = true, int iSkillLevel = -1)
        {
            prepareWarSkillItems = allskillItem;
            SkillId = skillId;
            this.setPerfect = setPerfect;
            addImage.gameObject.SetActive(skillId == 0);
            SkillImage.gameObject.SetActive(skillId != 0);
            SkillLevel = iSkillLevel;
            if (skillId != 0)
            {
                var skill = GameDocument.Instance.PrepareWarManager.FindSkillConfigById(skillId);
                if (skill != null)
                {
                    addImageAnim.DOPause();
                    SkillImage.SetSprite(skill.skillres, setPerfect);
                    if (showTips == true)
                    {
                        ItemTip.TitleStrID = 0;
                        ItemTip.ParameterId = skill.id;
                    }
                }
                if (showEffect)
                {
                    effect = StartCoroutine(ShowEffect());
                }
            }
            else
            {
                //  var skillList = GameDocument.Instance.PrepareWarManager.AllSkillConfig.Where(s => GameDocument.Instance.PlayerManager.IsPlayerSkillUnLock(s.id)).ToList();
                var count = GameDocument.Instance.ArtifactManager.GetAllArtifact().Where(s => s.IsLocked == false).Count();
                var EquipCount = allskillItem.Where(s => s.SkillId != 0).Count();
                m_lock = !(count - EquipCount > 0);
                UpStauts();
            }
        }

        private void UpStauts()
        {
            if (m_interactable == false ||
                m_lock)
            {
                addImageAnim.DOPause();
                addImage.SetUIGray();
                addImage.color = new Color(1, 1, 1, 1);
            }
            else
            {
                addImage.Recovery();

                addImageAnim.DORestart();
            }

        }
        public IEnumerator ShowEffect()
        {
            var effect = CreateUIEffect(UIEffectloader.ui_juesejineng, gameObject.transform);
            yield return new WaitForSeconds(0.5f);
            ReleaseUIEffect(effect);
        }
        public void InitPos(int pos)
        {
            CurPos = pos;
            addImage.gameObject.SetActive(false);
            SkillImage.gameObject.SetActive(false);
        }

        protected override void OnHide()
        {
            if (effect != null)
                StopCoroutine(effect);
            FloatTipInvoker.SkillPopAction -= OnSkillShow;
            GameDocument.Instance.PrepareWarManager.TeamSkillUpdate -= PrepareWarManager_TeamSkillUpdate;
            EventManager.UnRegist(ETModel.EventId.TheWarSkillUpdate, OnWarEquipUpdate);
            EventManager.UnRegist(HotfixEventId.OnArtifactStarLevelChanged, PlayerManager_PlayerSkillLvlUpdate);
        }

        private void OnWarEquipUpdate()
        {
            int slot = gameObject.transform.GetSiblingIndex();
            setSkill(GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse.GetOnlySkillIdBySlotId(slot), prepareWarSkillItems, false, false, setPerfect,SkillLevel);
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PrepareWarViewSelectSkillIndexTwo)
            {
                return CurPos==2; 
            }
            return false;
        }
    }

}

