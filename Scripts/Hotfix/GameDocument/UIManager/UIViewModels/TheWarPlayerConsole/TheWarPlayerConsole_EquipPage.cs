using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Linq;
using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using SuperScrollView;
using System.Collections;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;

namespace ETHotfix
{
    public class TheWarPlayerConsole_EquipPage : UIControllerBase
    {
        [UIFieldInit("Support")]
        public Toggle SupportToggle;
        [UIFieldInit("Remote")]
        public Toggle RemoteToggle;
        [UIFieldInit("Warrior")]
        public Toggle WarriorToggle;
        [UIFieldInit("Tank")]
        public Toggle TankToggle;
        [UIFieldInit("ToggleGroup")]
        public ToggleGroup ToggleGroup;
        [UIFieldInit("propertyItemTemplate")]
        public GameObject propertyItemTemplate;
        [UIFieldInit("Btn_UpLevel")]
        public Button Btn_UpLevel;
        [UIFieldInit("PetListView")]
        public LoopListView PetListView;
        [UIFieldInit("SkillSlotList")]
        public List<EquipPage_SkillItem> SkillSlotList;
        [UIFieldInit("EquipSlotNode")]
        public EquipPage_EquipSlotGroup EquipSlotGroup;
        [UIFieldInit("TechLevel")]
        public Text TechLevelTxt;
        [UIFieldInit("TechName")]
        public Text TechNameTxt;
        [UIFieldInit("SkillTip")]
        public Text SkillTipTxt;
        [UIFieldInit("comRedPoint_CanUpGrade")]
        public RedPoint UpGradeRed;
        [UIFieldInit("LevelLimitedNode")]
        public GameObject LevelLimitedNode;
        [UIFieldInit("JobUpEffect")]
        public GameObject JobUpEffect;
        [UIFieldInit("JobUpAnimation")]
        public Animation JobUpAnimation;
        [UIFieldInit("EquipPackBtn")]
        public Button EquipPackBtn;
        [UIFieldInit("xuanzhuan")]
        public RectTransform xuanzhuan;

        Coroutine m_jobUpCoroutine;
        UIEffectObject m_flyEffect;
        TweenerCore<Vector3, Vector3, VectorOptions> m_flyDotween;
        List<UIEffectObject> m_propShineEffectList = new List<UIEffectObject>();

        public PetClass CurrentSelectClass { get; private set; }

        private List<EquipPage_PropertyAddItem> m_runtimePropertyItemList = new List<EquipPage_PropertyAddItem>();
        private Coroutine m_animation;

        protected override void OnAwake()
        {
            JobUpAnimation.enabled = false;
            JobUpAnimation.enabled = true;
            JobUpAnimation.Stop();
            propertyItemTemplate.gameObject.SetActive(false);
            UpdateUI();
            SupportToggle.onValueChanged.Add(OnToggleValueChanged);
            RemoteToggle.onValueChanged.Add(OnToggleValueChanged);
            WarriorToggle.onValueChanged.Add(OnToggleValueChanged);
            TankToggle.onValueChanged.Add(OnToggleValueChanged);
            Btn_UpLevel.onClick.Add(OnClickLevelUp);
            EquipPackBtn.onClick.Add(OnClickEquipPackBtn);
        }

        private void OnClickEquipPackBtn()
        {
            GameDocument.Instance.UIManager.ShowUI<TheWarEquipView>();
        }

        protected override void OnShow()
        {
            UpdateUI();
            EventManager.Regist(ETModel.EventId.SelfPlayerEquipStateChanged, UpdateTechUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.SelfPlayerEquipStateChanged, UpdateTechUI);
            ResetSlotGroup();

        }

        private async void OnClickLevelUp()
        {
            var set = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(CurrentSelectClass);
            var state = set.GetLevelUpState();
            if (state == 0)
            {
                var fightPowerBefore = set.FightPower;
                if (await set.BeginLevelUp())
                {
                    Btn_UpLevel.interactable = false;
                    m_animation = StartCoroutine(PlayAnimation(() =>
                      {
                          var fightPowerAfter = set.FightPower;
                          int type = FightNumberChangeView.ConvertType(set.TechRaceType);
                          int fightGap = fightPowerAfter - fightPowerBefore;
                          if (fightGap != 0)
                              FightNumberChangeView.Invoke(fightPowerAfter - fightPowerBefore, fightPowerBefore, type);
                          UpdateTechUI();
                          Btn_UpLevel.interactable = true;
                      }));
                }
            }
            else if (state == 1)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3498]);
            }
            else if (state == 2)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3497]);
            }
        }

        private void OnToggleValueChanged(bool state)
        {
            if (state)
            {
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            if (SupportToggle.isOn) CurrentSelectClass = PetClass.Support;
            else if (RemoteToggle.isOn) CurrentSelectClass = PetClass.Shooter;
            else if (WarriorToggle.isOn) CurrentSelectClass = PetClass.Warrior;
            else if (TankToggle.isOn) CurrentSelectClass = PetClass.Tank;
            else CurrentSelectClass = default;
            //重置装备位置UI,特效等
            ResetSlotGroup();
            //更新科技UI
            UpdateTechUI();
            //更新分类宠物列表
            UpdatePetList();
            //更新升阶按钮红点
            UpGradeRed.SetPoint(RedTreeNodeName.THEWAR_EQUIP_CANUPGRADE_LEAF, CurrentSelectClass.ToString());
        }

        private void ResetSlotGroup()
        {
            if (m_animation != null) StopCoroutine(m_animation);
            m_animation = null;

            Btn_UpLevel.interactable = true;
            var slotUI1 = EquipSlotGroup.SlotList[0].gameObject.transform as RectTransform;
            var slotUI2 = EquipSlotGroup.SlotList[1].gameObject.transform as RectTransform;
            var slotUI3 = EquipSlotGroup.SlotList[2].gameObject.transform as RectTransform;
            var slotUI4 = EquipSlotGroup.SlotList[3].gameObject.transform as RectTransform;

            slotUI1.anchoredPosition = new Vector2(-53, 35);
            slotUI2.anchoredPosition = new Vector2(161, 35);
            slotUI3.anchoredPosition = new Vector2(-53, -138);
            slotUI4.anchoredPosition = new Vector2(161, -138);
            slotUI1.gameObject.SetActiveEx(true);
            slotUI2.gameObject.SetActiveEx(true);
            slotUI3.gameObject.SetActiveEx(true);
            slotUI4.gameObject.SetActiveEx(true);
            slotUI1.rotation = new Quaternion();
            slotUI2.rotation = new Quaternion();
            slotUI3.rotation = new Quaternion();
            slotUI4.rotation = new Quaternion();
            xuanzhuan.rotation = new Quaternion();
            JobUpEffect.gameObject.SetActiveEx(false);
            if (m_jobUpCoroutine != null)
            {
                StopCoroutine(m_jobUpCoroutine);
                m_jobUpCoroutine = null;
            }
            if (m_flyEffect != null)
            {
                ReleaseUIEffect(m_flyEffect);
                m_flyEffect = null;
            }
            if (JobUpAnimation.isPlaying) JobUpAnimation.Stop();
            if (m_flyDotween != null) { m_flyDotween.Kill(); m_flyDotween = null; }
            if (m_jobUpCoroutine != null) { StopCoroutine(m_jobUpCoroutine); m_jobUpCoroutine = null; }
            foreach (var shineEffect in m_propShineEffectList) ReleaseUIEffect(shineEffect);
            m_propShineEffectList.Clear();
        }

        private IEnumerator PlayAnimation(Action animationOver)
        {
            JobUpAnimation.Play();

            yield return Awaiters.Seconds(1);

            m_flyEffect = CreateUIEffect(UIEffectloader.ui_junbeishenjie_fly, gameObject.transform);
            m_flyEffect.gameObject.transform.position = EquipSlotGroup.gameObject.transform.position;
            var targetPos = propertyItemTemplate.transform.parent.position;
            m_flyDotween = ILDotween.To(() => m_flyEffect.gameObject.transform.position,
                (pos) =>
                {
                    m_flyEffect.gameObject.transform.position = pos;
                    var angle = Vector2.SignedAngle(Vector2.right, targetPos - pos);
                    m_flyEffect.gameObject.transform.eulerAngles = new Vector3(0, 0, angle);
                },
                 targetPos,
                 1f
            );

            yield return Awaiters.Seconds(1f);
            m_flyEffect.gameObject.SetActiveEx(false);

            animationOver?.Invoke();

            foreach (var propItemUI in m_runtimePropertyItemList)
            {
                if (propItemUI != null && propItemUI.gameObject.activeSelf)
                {
                    var effect = CreateUIEffect(UIEffectloader.ui_junbeishenjie_02, propItemUI.gameObject.transform);
                    m_propShineEffectList.Add(effect);
                }
            }

            yield return Awaiters.Seconds(1);
            ResetSlotGroup();

            yield break;
        }

        private void UpdatePetList()
        {
            PetListView.gameObject.SetActiveEx(false);
            var pets = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetPoolInfo();
            PetListView.gameObject.SetActiveEx(true);
            pets = pets.Where(p => p.HasPetData && p.PetClass == CurrentSelectClass).ToList();
            PetListView.UpdateList<TheWarPetInfo, EquipPage_PetItem>(this, pets);
        }

        private void UpdateTechUI()
        {
            //更新装备栏UI
            var buffs = EquipSlotGroup.UpdateUI(CurrentSelectClass);

            //更新附加属性UI
            foreach (var itemUI in m_runtimePropertyItemList) itemUI.gameObject.SetActiveEx(false);
            buffs = buffs.OrderBy(buff => buff.Att).ToList();
            for (int i = 0; i < buffs.Count; i++)
            {
                var buff = buffs[i];
                if (m_runtimePropertyItemList.Count <= i)
                {
                    var go = GameObject.Instantiate(propertyItemTemplate, propertyItemTemplate.transform.parent);
                    var newItem = AddMissingController<EquipPage_PropertyAddItem>(go);
                    m_runtimePropertyItemList.Add(newItem);
                }

                m_runtimePropertyItemList[i].SetBuffData(buff);
                m_runtimePropertyItemList[i].gameObject.SetActiveEx(true);
            }

            //更新技能栏
            var techData = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetTechDataByProType(CurrentSelectClass);
            var skills = techData.GetSkill();
            for (int i = 0; i < SkillSlotList.Count; i++)
            {
                var itemUI = SkillSlotList[i];
                if (skills.Count > i)
                {
                    itemUI.gameObject.SetActiveEx(true);
                    itemUI.SetData(skills[i]);
                }
                else
                {
                    itemUI.gameObject.SetActiveEx(false);
                }
            }

            //更新科技等级
            TechLevelTxt.text = string.Format(GameDocument.Instance.StrLib[3493], techData.Level);
            //更新科技名称
            TechNameTxt.text = GetTechClassName(CurrentSelectClass);
            SkillTipTxt.text = TechNameTxt.text + GameDocument.Instance.StrLib[3975];
            //更新升级按钮
            bool isLevelLimited = techData.GetLevelUpState() == 3;
            Btn_UpLevel.gameObject.SetActiveEx(!isLevelLimited);
            LevelLimitedNode.SetActiveEx(isLevelLimited);
        }

        public static string GetTechClassName(PetClass className)
        {
            switch (className)
            {
                case PetClass.Shooter: return GameDocument.Instance.StrLib[3972];
                case PetClass.Support: return GameDocument.Instance.StrLib[3973];
                case PetClass.Tank: return GameDocument.Instance.StrLib[3970];
                case PetClass.Warrior: return GameDocument.Instance.StrLib[3971];
                default: return string.Empty;
            }
        }
    }
}
