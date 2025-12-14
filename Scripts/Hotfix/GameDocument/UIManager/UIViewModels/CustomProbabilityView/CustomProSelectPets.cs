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
using Google.Protobuf.Collections;

namespace ETHotfix
{
    public partial class CustomProSelectPets : UIControllerBase
    {
        [UIFieldInit("CustomProItems")]
        public List<ETHotfix.CustomProItem> CustomProItems;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name_LocalizationText;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Outline Name_Outline;
        [UIFieldInit("NotSelected")]
        public UnityEngine.UI.Image NotSelected;
        [UIFieldInit("Selected")]
        public UnityEngine.UI.Image Selected;
        [UIFieldInit("Type")]
        public UnityEngine.UI.Image Type;
        [UIFieldInit("CustomProSelectPets")]
        public ButtonEx CustomProSelectPets_ButtonEx;
        [UIFieldInit("CustomProSelectPets")]
        public SimpleRaycast CustomProSelectPets_SimpleRaycast;


        [UISerializable]
        public int PetType;

        ThatCardManager cardManager;
        public System.Action<int> ClickAction;
        protected override void OnAwake()
        {
            cardManager = GameDocument.Instance.ThatCardManager;
            Name_LocalizationText.text = GameDocument.Instance.StrLib[1450 + PetType];
            Type.SetSprite(CommonTools.GetNotCornerTypeRes(PetType));
            foreach (var it in CustomProItems)
            {
                it.ClickAction = OnClickItem;
            }
            CustomProSelectPets_ButtonEx.onClick.Add(OnSeletIt);
            SetSelect();
        }

        private void OnSeletIt()
        {
            ClickAction?.Invoke(PetType);
        }

        private void OnClickItem(int id)
        {
            if (curretnPetType == PetType)
                cardManager.ReqCancelSelectedPet(id);
            ClickAction?.Invoke(PetType);
        }


        private void CardManager_SelectUpdate(int type, int id)
        {
            if (type == PetType)
            {
                RefreshView();
            }
        }

        private void RefreshView()
        {
            RepeatedField<global::ETHotfix.Proto.SelectedPetIndex> list = cardManager.SelectedPetDic[PetType].PetIndex;
            foreach (var item in CustomProItems)
            {
                item.SetPet(-1);
            }
            for (int i = 0; i < list.count; i++)
            {
                CustomProItems[list[i].Index].SetPet(list[i].PetId);
            }
        }
        int curretnPetType = 0;
        public void SetCurrentPetType(int petType)
        {
            curretnPetType = petType;
            SetSelect();
        }
        public void SetSelect()
        {
            NotSelected.gameObject.SetActive(curretnPetType != PetType);
            Selected.gameObject.SetActive(curretnPetType == PetType);
        }

        protected override void OnShow()
        {
            cardManager.SelectUpdate += CardManager_SelectUpdate;
            RefreshView();

        }
        protected override void OnHide()
        {
            cardManager.SelectUpdate -= CardManager_SelectUpdate;
        }
    }
}