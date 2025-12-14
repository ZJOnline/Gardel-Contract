using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using SuperScrollView;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class MineFriendHelper_FriendFormItem : UIControllerBase, IUIUpdator, ILoopListItem<MineFriendHelpFormData>
    {
        [UIFieldInit("BtnRequest")]
        public Button RequestButton;
        [UIFieldInit("RequestFlag")]
        public GameObject RequestFlag;
        [UIFieldInit("FormListView")]
        public LoopListView FormPetList;
        [UIFieldInit("Txt")]
        public Text PlayerName;
        [UIFieldInit("BattlePowerValue")]
        public Text BattlePowerValue;

        public MineFriendHelpFormData DataContext { get; private set; }

        protected override void OnAwake()
        {
            RequestButton.onClick.Add(OnClickRequest);
        }

        public void SetData(MineFriendHelpFormData data)
        {
            DataContext = data;
            UpdateFormListUI();
            UpdatePlayerName();
            UpdateBattlePower();
        }

        public void OnUpdate()
        {
            if (DataContext == null) return;

            RequestButton.gameObject.SetActive(DataContext.State == MineFriendHelpFormData.FormState.Appliable);
            RequestFlag.SetActive(DataContext.State == MineFriendHelpFormData.FormState.Applying);
        }

        private void UpdateBattlePower()
        {
            if (DataContext == null) return;

            BattlePowerValue.text = DataContext.BattlePower.ToKMString();
        }

        private void UpdatePlayerName()
        {
            if (DataContext == null) return;

            PlayerName.text = DataContext.FriendName;
        }

        private void UpdateFormListUI()
        {
            if (DataContext == null) return;

            FormPetList.UpdateList<PetDisplayInfo, MineFriendHelper_PetItem>(this, DataContext.PetForm.ToList());
        }

        private void OnClickRequest()
        {
            if (DataContext == null) return;

            DataContext.SendRequest();
        }
    }
}
