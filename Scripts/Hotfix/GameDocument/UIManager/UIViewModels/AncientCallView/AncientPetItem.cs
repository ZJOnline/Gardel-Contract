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
using UnityEngine.EventSystems;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class AncientPetItem : UIControllerBase, ILoopListItem<PetInfo>
    {
        [UIFieldInit("CommPetItem")]
        CommPetItem commPetItem;
        [UIFieldInit("choesImg")]
        Image choesImg;
        [UIFieldInit("button")]
        ButtonEx button;
        public System.Action<AncientPetItem> ClickItem;
        public PetInfo petInfo;
        AncientCallManager manager;

        protected override void OnAwake()
        {
            base.OnAwake();
            button.onClick.Add(() =>
            {
                ClickItem?.Invoke(this);
            });
            manager = GameDocument.Instance.AncientCallManager;
        }

        protected override void OnShow()
        {
            base.OnShow();
        }
        protected override void OnHide()
        {
            base.OnHide();
        }
        public void SetData(PetInfo data)
        {
            petInfo = data;
            commPetItem.SetPet(data);

            commPetItem.SetStatus(data.petProto);
            button.enabled = data.petProto.CanUse();
        }
        public void SetChoesIt(bool isChoes)
        {
            choesImg.gameObject.SetActive(isChoes);
        }


    }
}