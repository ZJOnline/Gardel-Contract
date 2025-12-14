using ETHotfix.UI;
using ETModel;
using GPCommon;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_NewCardItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("WarCryIcon")]
        public GameObject WarCryIcon;
        [UIFieldInit("DragRegion")]
        Graphic UI_DragRegion;
        [UIFieldInit("CanvasGroup")]
        CanvasGroup UI_Group;
        [UIFieldInit("VisualNode")]
        GameObject UI_VisualNode;
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItemControl;
        [UIFieldInit("deadFlag")]
        public GameObject deadFlag;
        [UIFieldInit("visual")]
        public CanvasGroup StateGroup;
        [UIFieldInit("ForeignAid")]
        public UnityEngine.GameObject ForeignAid;


        public PetFightView HostView { get; private set; }
        public Toggle AutoFightToggle => HostView != null ? HostView.Btn_AutoFight_Toggle : default;


        public PetFight_CardItem.ICardItemData DataContext;

        public void SetData(PetFight_CardItem.ICardItemData data)
        {
            HostView = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
            Show();
            DataContext = data;
            UI_Group.alpha = 1f;
            PetItemControl.SetPet(data);
            UI_DragRegion.raycastTarget = true;
            WarCryIcon.SetActiveEx(data.HasBornSkill);
            PetItemControl.Recovery();
            StateGroup.alpha = 1;
            deadFlag.SetActive(false);
            UI_DragRegion.raycastTarget = true;
            ForeignAid.SetActive(data.PetTeamType == 1);
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.FirstPetItemCanDrag };

        public IPointerClickHandler InterableUI => null;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            //if (CanHeedtype.Contains(heedCallType))
            //{
            //    var view = GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>();
            //    if (view == null) return false;
            //    return view.NewCardRegion_PetFight_NewCardController.GetCardUITransByIndex(0) == gameObject.transform;
            //}

            return false;
        }


    }

}


