using ETHotfix.UI;
using ETModel;
using GPCommon;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_CardItem : UIControllerBase, IUIUpdator, IHeedCallUI
    {
        [UIFieldInit("WarCryIcon")]
        public GameObject WarCryIcon;
        [UIFieldInit("DragRegion")]
        Graphic UI_DragRegion;
        [UIFieldInit("CanvasGroup")]
        CanvasGroup UI_Group;
        [UIFieldInit("VisualNode")]
        GameObject UI_VisualNode;
        [UIFieldInit("Cooldown")]
        public Image CooldownMask;
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItemControl;
        [UIFieldInit("deadFlag")]
        public GameObject deadFlag;
        [UIFieldInit("visual")]
        public CanvasGroup StateGroup;  
        [UIFieldInit("ForeignAid")]
        public UnityEngine.GameObject ForeignAid;

        public ScrollRect Parent { get; set; }
        public PetFightView HostView { get; private set; }
        public Toggle AutoFightToggle => HostView != null ? HostView.Btn_AutoFight_Toggle : default;

        private static ICardItemData CurrentDragingCard;
        private bool IsDragging => CurrentDragingCard == DataContext;



        private float dragY = 0;
        private const float DragIconOffsetY = 50f;
        public ICardItemData DataContext;

        protected override void OnAwake()
        {
            GameDocument.Instance.OnApplicationPause += Instance_OnApplicationPause;

            UI_DragRegion.AddListener(EventTriggerType.BeginDrag, BeginDrag);

            UI_DragRegion.AddListener(EventTriggerType.Drag, Drag);

            UI_DragRegion.AddListener(EventTriggerType.EndDrag, EndDrag);

            EventManager.Regist(EventId.DropSelfPetCDBegin, OnEnterGlobalCooldown);
            EventManager.Regist(EventId.DropSelfPetCDEnd, OnEndGlobalCooldown);
        }

        private void Instance_OnApplicationPause(bool isPause)
        {
            if (isPause) EndDrag(null);
        }

        void BeginDrag(BaseEventData eventData)
        {
            Parent?.OnBeginDrag(eventData as PointerEventData);
        }

        void Drag(BaseEventData eventData)
        {
            if (eventData is PointerEventData point)
            {
                if (m_isInCooldown)
                {
                    Parent?.OnDrag(point);
                }
                else
                {
                    if (!IsDragging && CurrentDragingCard == null)
                    {
                        dragY += point.delta.y;
                        if (dragY < 0) dragY = 0;

                        if (dragY > GameDocument.Instance.GameConfig.fightdragthreshold)
                        {
                            dragY = GameDocument.Instance.GameConfig.fightdragthreshold;
                            CurrentDragingCard = DataContext;

                            UI_Group.alpha = 0.5f;
                            GameDocument.Instance.FightManager.Dispatch(EventId.FightBeginDragCard, DataContext.Id);
                        }
                        else
                        {
                            Parent?.OnDrag(point);
                        }
                    }
                }
            }
        }

        void EndDrag(BaseEventData eventData)
        {
            dragY = 0;
            if (IsDragging)
            {
                UI_Group.alpha = 1f;
                CurrentDragingCard = null;

                if (eventData != null)
                {
                    Parent?.OnEndDrag(eventData as PointerEventData);
                    GameDocument.Instance.FightManager.Dispatch(EventId.FightEndDragCard, DataContext.Id);
                }
                else
                {
                    Parent?.OnEndDrag(new PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = Input.mousePosition });
                    GameDocument.Instance.FightManager.Dispatch(EventId.FightCancelDragCard, DataContext.Id);
                }
            }
            else
            {
                Parent?.OnEndDrag(new PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = Input.mousePosition });
            }
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(EventId.DropSelfPetCDBegin, OnEnterGlobalCooldown);
            EventManager.UnRegist(EventId.DropSelfPetCDEnd, OnEndGlobalCooldown);

            GameDocument.Instance.OnApplicationPause -= Instance_OnApplicationPause;
        }

        private bool m_isInCooldown;
        private float coolDownTime;
        void OnEnterGlobalCooldown()
        {
            m_isInCooldown = true;
            coolDownTime = GameDocument.Instance.FightManager.DropPetCD;
        }

        void OnEndGlobalCooldown()
        {
            m_isInCooldown = false;
        }

        public void OnUpdate()
        {
            if (IsDragging)
            {
                //var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);

                GameDocument.Instance.FightManager.Dispatch(EventId.FightDragCard, DataContext.Id);
            }

            UI_VisualNode.transform.localPosition = new Vector3(0, dragY);

            _updateCooldownMask();
        }

        private void _updateCooldownMask()
        {
            if (m_isInCooldown)
            {
                coolDownTime -= Time.deltaTime;
                CooldownMask.fillAmount = coolDownTime / GameDocument.Instance.FightManager.DropPetCD;
            }
            else
            {
                CooldownMask.fillAmount = 0;
            }
        }

        //隐藏时移除拖拽图标
        protected override void OnHide()
        {
            if (IsDragging)
            {
                UI_Group.alpha = 1f;
                CurrentDragingCard = null;
                GameDocument.Instance.FightManager.Dispatch(EventId.FightCancelDragCard, DataContext.Id);
            }
        }

        public void SetData(ICardItemData data, ScrollRect scroll)
        {
            Parent = scroll;
            HostView = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
            Show();
            DataContext = data;
            UI_Group.alpha = 1f;
            PetItemControl.SetPet(data);
            UI_DragRegion.raycastTarget = true;
            m_isInCooldown = false;
            WarCryIcon.SetActiveEx(data.HasBornSkill);
            ForeignAid.SetActive(data.PetTeamType == 1);
            UpdateStateForUI();
        }

        public void ChangeState(CardStateEnum newState)
        {
            DataContext.State = newState;
            UpdateStateForUI();
        }

        private void UpdateStateForUI()
        {
            switch (DataContext.State)
            {
                case CardStateEnum.StandBy:
                    PetItemControl.Recovery();
                    StateGroup.alpha = 1;
                    deadFlag.SetActive(false);
                    CooldownMask.enabled = true;
                    UI_DragRegion.raycastTarget = true;
                    break;
                case CardStateEnum.Battle:
                    PetItemControl.Recovery();
                    StateGroup.alpha = 0.5f;
                    deadFlag.SetActive(false);
                    CooldownMask.enabled = false;
                    UI_DragRegion.raycastTarget = false;
                    break;
                case CardStateEnum.Dead:
                    PetItemControl.SetUIGray();
                    StateGroup.alpha = 0.7f;
                    deadFlag.SetActive(true);
                    CooldownMask.enabled = false;
                    UI_DragRegion.raycastTarget = false;
                    break;
            }
        }

       public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.FirstPetItemCanDrag };

        public IPointerClickHandler InterableUI => null;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (CanHeedtype.Contains(heedCallType))
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
                if (view == null) return false;
                return view.CardRegion_PetFight_CardController.GetCardUITransByIndex(0) == gameObject.transform;
            }

            return false;
        }

        public interface ICardItemData
        {
            CardStateEnum State { get; set; }
            string Id { get; }
            int Quility { get; }
            string IconRes { get; }
            int PetLevel { get; }
            int Pettype { get; }
            string GemId { get; }
            /// <summary>
            /// 是否有入场技
            /// </summary>
            bool HasBornSkill { get; }
            int PetTeamType { get; }
            int PetId { get; }
        }
    }

    public enum CardStateEnum
    {
        StandBy,//未上阵
        Battle,//上阵中
        Dead,//已阵亡
    }
}


