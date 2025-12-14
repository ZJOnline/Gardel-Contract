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

namespace ETHotfix
{
    public partial class CustomProItem : UIControllerBase
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;
        [UIFieldInit("nullItem")]
        public UnityEngine.UI.Image nullItem;


        public System.Action<int> ClickAction;

        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            ClickAction?.Invoke(bookId);
        }
        int bookId;
        public void SetPet(int id)
        {
            bookId = id;
            nullItem.gameObject.SetActive(id <= 0);
            Button_ButtonEx.gameObject.SetActive(id > 0);
            if (id > 0)
            {
                CommPetItem.SetPreviewPet(GameDocument.Instance.PetViewManager.FindPetCfgByBookId(id));
            }
        }
    }
}