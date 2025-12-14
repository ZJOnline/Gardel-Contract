using ETHotfix.UI;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_SkillItem : UIControllerBase, IUIUpdator, IHeedCallUI
    {
        [UIFieldInit("SkillIcon")]
        public Image UI_SkillIcon;
        [UIFieldInit("Root")]
        public Image UI_Root;
        [UIFieldInit("VisualNode")]
        public GameObject VisualNode;
        [UIFieldInit("CanvasGroup")]
        public CanvasGroup UIGroup;

        private ISkillContext m_skillContext;
        public PetFightView HostView { get; private set; }
        public Toggle AutoFightToggle => HostView != null ? HostView.Btn_AutoFight_Toggle : default;

        private static GameObject s_dragIcon;
        private static ISkillContext s_dragedSkill;

        float m_dragY = 0f;

        protected override void OnAwake()
        {
            GameDocument.Instance.OnApplicationPause += Instance_OnApplicationPause;

            UI_Root.AddListener(EventTriggerType.BeginDrag, (eventData) =>
            {
                //if (AutoFightToggle != null && AutoFightToggle.isOn)
                //{
                //    AutoFightToggle.isOn = false;
                //}

                if (m_skillContext == null) return;

                m_dragY = 0;
            });

            UI_Root.AddListener(EventTriggerType.Drag, (eventData) =>
            {
                //if (AutoFightToggle != null && AutoFightToggle.isOn)
                //{
                //    AutoFightToggle.isOn = false;
                //}
                if (eventData is PointerEventData pEvent)
                {
                    if (s_dragIcon == null)
                    {
                        m_dragY += pEvent.delta.y;
                        if (m_dragY < 0) m_dragY = 0;

                        if (m_dragY > GameDocument.Instance.GameConfig.fightskilldragthreshold)
                        {

                            s_dragIcon = GameObject.Instantiate(
                                gameObject,
                                HostView.gameObject.transform) as GameObject;
                            s_dragedSkill = m_skillContext;

                            s_dragIcon.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

                            UIGroup.alpha = 0.5f;
                            EventManager.Dispatch(EventId.FightBeginDragPlayerSkill, m_skillContext.SkillId);
                        }
                    }
                }
            });

            UI_Root.AddListener(EventTriggerType.EndDrag, EndDrag);
        }

        private void Instance_OnApplicationPause(bool isPause)
        {
            if (isPause) EndDrag(null);
        }

        void EndDrag(BaseEventData eventData)
        {
            m_dragY = 0;

            if (s_dragIcon != null)
            {
                UIGroup.alpha = 1f;
                GameObject.Destroy(s_dragIcon);
                s_dragIcon = null;
                s_dragedSkill = null;
                if (eventData != null)
                    EventManager.Dispatch(EventId.FightEndDragPlayerSkill, m_skillContext.SkillId);
                else
                    EventManager.Dispatch(EventId.FightCancelDragPlayerSkill, m_skillContext.SkillId);
            }
        }

        protected override void OnShow()
        {
            HostView = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
        }

        public void OnUpdate()
        {
            VisualNode.transform.localPosition = new Vector3(0, m_dragY);

            if (s_dragIcon != null && s_dragedSkill == m_skillContext)
            {
                var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);
                s_dragIcon.transform.position = pos;
                EventManager.Dispatch(EventId.FightDragPlayerSkill, m_skillContext.SkillId, m_skillContext.SkillLvl);
            }
        }

        protected override void OnHide()
        {
            if (s_dragIcon != null)
            {
                UIGroup.alpha = 1f;
                GameObject.Destroy(s_dragIcon);
                s_dragIcon = null;
                s_dragedSkill = null;
                EventManager.Dispatch(EventId.FightCancelDragPlayerSkill, m_skillContext.SkillId);
            }
        }

        protected override void OnDispose()
        {
            if (m_skillContext != null) m_skillContext.SkillStateChanged -= UpdateSkillState;

            GameDocument.Instance.OnApplicationPause -= Instance_OnApplicationPause;
        }

        public void SetSkillData(ISkillContext skillContext)
        {
            if (m_skillContext != null) m_skillContext.SkillStateChanged -= UpdateSkillState;

            m_skillContext = skillContext;
            if (m_skillContext != null)
            {
                var skillConf = GameDocument.Instance.ExcelLoader.GetExcelData<Playerskill>()["id"][skillContext.SkillId];
                if (skillConf != null)
                {
                    Show();
                    UI_SkillIcon?.SetSprite(skillConf.skillres);
                    UpdateSkillState(m_skillContext.CanCast);
                    m_skillContext.SkillStateChanged += UpdateSkillState;
                    return;
                }
                else Hide();
            }
            else Hide();
        }

        private void UpdateSkillState(bool skillCanCast)
        {
            if (!skillCanCast && s_dragIcon != null)
            {
                GameObject.Destroy(s_dragIcon);
                s_dragIcon = null;
                s_dragedSkill = null;
                EventManager.Dispatch(EventId.FightCancelDragPlayerSkill, m_skillContext.SkillId);
            }

            if (!skillCanCast)
            {
                UI_SkillIcon.SetUIGray();
                UI_Root.raycastTarget = false;
            }
            else
            {
                UI_SkillIcon.Recovery();
                UI_Root.raycastTarget = true;
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (CanHeedtype.Contains(heedCallType))
            {
                return Context != null;
            }

            return false;
        }

        public ISkillContext Context => m_skillContext;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetFightView_SkillBtn };

        public IPointerClickHandler InterableUI => null;

        public interface ISkillContext
        {
            int SkillId { get; }
            int SkillLvl { get; }
            bool CanCast { get; }
            event Action<bool> SkillStateChanged;
        }
    }
}
