using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;
using ETHotfix.PetUtils;
namespace ETHotfix
{
    /// <summary>
    /// 宠物放生item
    /// </summary>
    public class PetLeaveItem : UIControllerBase, ILoopListItem<IPetAlltemItemDataContext>
    {
        [UIFieldInit("lock")]
        public PitchOnItem lock_PitchOnItem;
        [UIFieldInit("pitchOn")]
        public Transform pitchOn_PitchOnItem;
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("PetLeaveItem")]
        public Button PetLeaveItem_Button;
        [UIFieldInit("IconBg")]
        public Transform iconBg;

        public bool isBgShow;
        private bool isPitchOn;
        public bool IsPitchOn
        {
            get
            {
                return isPitchOn;
            }
            set
            {
                isPitchOn = value;
                pitchOn_PitchOnItem.gameObject.SetActive(isPitchOn);
            }
        }

        public PetInfo petInfo;
        public Action<PetLeaveItem> petLeaveItemAction;
        protected override void OnAwake()
        {

            PetLeaveItem_Button.onClick.Add(() =>
            {
                petLeaveItemAction?.Invoke(this);
            });
        }
        public void SetData(IPetAlltemItemDataContext data)
        {
            iconBg.gameObject.SetActive(false);
            commPetItem.gameObject.SetActive(true);
            PetLeaveItem_Button.enabled = true;

            isBgShow = data.isBgShow;
            IsPitchOn = false;
            if (data.isBgShow)
            {
                iconBg.gameObject.SetActive(true);
                commPetItem.gameObject.SetActive(false);
                PetLeaveItem_Button.enabled = false;
                return;
            }
            petInfo = data.petinfo;
            IsPitchOn = data.isPetPitchOn;


            if (data.petinfo != null)
            {
                commPetItem.SetPet(data.petinfo);
                commPetItem.SetStatus(data.petinfo.petProto);
                PetLeaveItem_Button.enabled = data.petinfo.petProto.PetLockStatus == 0 && data.petinfo.petProto.PetChangeStatus == 0;
            }

        }

    }
}