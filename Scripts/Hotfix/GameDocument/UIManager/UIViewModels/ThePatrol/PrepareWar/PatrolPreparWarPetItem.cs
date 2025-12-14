using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETModel;
using System.Linq;
using ETHotfix.UI;
using GameClass.UI;

namespace ETHotfix
{
    public class PatrolPreparWarPetItem : UIControllerBase, ILoopListItem<PetInfo>, IHeedCallUI
    {

        [UIFieldInit("Inbattle")]
        public Image InbattleImage;

        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItem;

        [UIFieldInit("PetItem")]
        public Image PetItemBg;

        [UIFieldInit("PetItem")]
        public ButtonEx PetItemBtn;

        [UIFieldInit("ForeignAid")]
        public GameObject ForeignAid;

        public PetInfo pet;
        private EventTrigger.Entry entryDrag;

        public EventTrigger.Entry entryEndDrag;

        private EventTrigger.Entry entryBeginDrag;

        public delegate void OnItemDragHandle(BaseEventData eventData, PatrolPreparWarPetItem sender);
        public OnItemDragHandle OnItemDrag;

        public delegate void OnItemEndDragHandle(BaseEventData eventData, PatrolPreparWarPetItem sender);
        public OnItemEndDragHandle OnItemEndDrag;

        public delegate void OnItemBeginDragHandle(BaseEventData eventData, PatrolPreparWarPetItem sender);
        public OnItemBeginDragHandle OnItemBeginDrag;

        public Action<PatrolPreparWarPetItem> action;

        public Action<PatrolPreparWarPetItem> Longaction;

        private bool Inbattle;
        public bool InbattleOtherflag;

        private PrepareWarManager mgr;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.PrepareWarManager;
            
            PetItemBtn.onClick.Add(() =>
            {
                // var page = GameDocument.Instance.UIManager.GetUIViewModel<PatrolPrepareWarView>();
                if (pet != null)
                {
                    action?.Invoke(this);
                }

            });
            PetItemBtn.longOnClick.Add(() =>
            {
                if (pet != null)
                {
                    Longaction?.Invoke(this);
                }
            });
        }

        public void SetData(PetInfo data)
        {
            pet = data;
            PetItem.SetPet(data, true);
            if (data != null)
            {
                //Name.text = GameDocument.Instance.StrLib[data.petConfig.petname];
            }
            InbattleImage.gameObject.SetActive(false);
            var page = GameDocument.Instance.UIManager.GetUIViewModel<PatrolPrepareWarView>();
            Inbattle = false;

            if (page != null)
            {
                if (page != null && page.CurTeamInfo != null)
                {
                    Inbattle = page.InbattlePetIdList.Contains(pet.petProto.Id);
                    InbattleImage.gameObject.SetActive(Inbattle);
                }
                else
                {
                    InbattleImage.gameObject.SetActive(false);
                }
            }
            ForeignAid.SetActive(mgr.HelpPetInfos != null && mgr.HelpPetInfos.FirstOrDefault((it)=>it.petProto.Id == data.petProto.Id)!=null);
        }
        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetCanSetToTeam };
        public IPointerClickHandler InterableUI => PetItemBtn;
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetCanSetToTeam)
            {
                return !Inbattle;
            }

            return false;
        }
    }
}
