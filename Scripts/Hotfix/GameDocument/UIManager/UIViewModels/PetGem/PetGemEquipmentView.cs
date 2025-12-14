using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("PetGemEquipmentView", EnumUIType.Window)]
    public partial class PetGemEquipmentView : UIViewModelBase
    {

        private Action Okaction;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            Btn_Yellow_ButtonEx.onClick.Add(() => { Okaction?.Invoke(); });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip += PetGemManager_OnPetGemEquip;
        }

        private void PetGemManager_OnPetGemEquip(string arg1, string arg2)
        {
            Hide();
            var view = GameDocument.Instance.UIManager.GetUIViewModel<PetGemSelectPetView>();
            if (view != null && view.UIState == EnumViewState.Shown)
            {
                view.Hide();
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip -= PetGemManager_OnPetGemEquip;
        }
        public void SetData(string OldPetId, string petName, PetGemInfo info, Action action)
        {
            if (info != null)
            {
                OldpetGemItem.SetData(info);
                var oldPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(OldPetId);
                if (oldPetInfo != null)
                {
                    Tips_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[690], oldPetInfo.Name.SetNameByQuality(oldPetInfo.Rarity), petName);
                }
                else
                {
                    Tips_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[657], petName);
                }
            }
            NewpetGemItem.gameObject.SetActive(false);
            Okaction = action;

        }
        public void SetData(string petName, PetGemInfo info, PetGemInfo info2, Action action)
        {
            if (info != null)
            {
                OldpetGemItem.SetData(info);
                Tips_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[657], petName);
            }
            NewpetGemItem.gameObject.SetActive(info2 != null);
            if (info2 != null)
            {
                NewpetGemItem.SetData(info2);
                Tips_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[658], petName);
            }

            Okaction = action;
        }
    }
}
