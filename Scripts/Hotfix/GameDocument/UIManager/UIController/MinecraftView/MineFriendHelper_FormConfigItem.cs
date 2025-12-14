using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class MineFriendHelper_FormConfigItem : UIControllerBase, ILoopListItem<PetCommonData>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetController;
        [UIFieldInit("SelectSign")]
        public GameObject SelectSign;
        [UIFieldInit("ClickRegion")]
        public Button ClickButton;

        public PetInfo DataContext { get; private set; }

        public MinecraftFriendHelpEditView HostView { get; private set; }
        public bool PetState
        {
            get { return HostView.GetPetState(DataContext); }
            set
            {
                HostView.SetPetState(DataContext, value);
                SelectSign.gameObject.SetActive(PetState);
            }
        }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickItem);
        }

        private void OnClickItem()
        {
            if (DataContext == null) return;

            PetState = !PetState;
        }

        public void SetHostView(MinecraftFriendHelpEditView hostView)
        {
            HostView = hostView;
            SelectSign.gameObject.SetActive(PetState);
        }

        public void SetData(PetCommonData data)
        {
            SetData(data.GetPetInfo());
        }
        public void SetData(PetInfo data)
        {
            DataContext = data;

            PetController.SetPet(data);
        }
    }
}
