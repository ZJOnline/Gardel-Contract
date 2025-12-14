using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ETModel;
using System;

namespace ETHotfix
{
    [UIViewModel("MinecraftFriendHelpEditView", EnumUIType.Window)]
    public partial class MinecraftFriendHelpEditView : UIViewModelBase
    {
        private PetInfo[] slot = new PetInfo[5];

        protected override void OnAwake()
        {
            QualityToggle_Toggle.onValueChanged.Add(OnToggleClick);
            LevelToggle_Toggle.onValueChanged.Add(OnToggleClick);
            OKBtn_ButtonEx.onClick.Add(OnClickOK);
            Btn_Close.onClick.Add(Hide);
        }

        private async void OnClickOK()
        {
            OKBtn_ButtonEx.interactable = false;
            await GameDocument.Instance.MinecraftManager.FriendHelper.SetPet(slot);
            OKBtn_ButtonEx.interactable = true;
            Hide();
        }

        private void OnToggleClick(bool obj)
        {
            UpdatePetList();
        }

        protected override void OnHide()
        {
            var helperView = GameDocument.Instance.UIManager.GetUIViewModel<MineFriendHelperView>();
            if (helperView != null)
                helperView.MyInfo_MineFriendHelper_MyselfInfo.UpdateUI();
        }

        protected override void OnShow()
        {
            UpdatePetList();
        }

        private void UpdatePetList()
        {
            var petList = GameDocument.Instance.MinecraftManager.FriendHelper.SelectablePetList;
            if (QualityToggle_Toggle.isOn)
            {
                petList = petList.OrderByDescending(p => p.GetPetInfo().Rarity * 10000 + p.GetPetInfo().Level).ToList();
            }
            else
            {
                petList = petList.OrderByDescending(p => p.GetPetInfo().petProto.PetLvl * 10000 + p.GetPetInfo().Rarity).ToList();
            }

            int slotIndex = 0;
            slot = new PetInfo[5];
            for (int i = 0; i < petList.Count; i++)
            {
                if (slotIndex < 5)
                {
                    var pet = petList[i];
                    if (pet.GetPetInfo().IsPrepare((int)MineFriendHelper.FRIENDTEAM_ENUM))
                    {
                        slot[slotIndex] = pet.GetPetInfo();
                        slotIndex++;
                    }
                }
                else
                {
                    break;
                }
            }
            PetListView_LoopListView.UpdateList<PetCommonData, MineFriendHelper_FormConfigItem>(this, petList, (uiItem) =>
            {
                uiItem.SetHostView(this);
            });
        }

        public void SetPetState(PetInfo pet, bool state)
        {
            for (int i = 0; i < slot.Length; i++)
            {
                if (state == true)
                {
                    if (slot[i] == null)
                    {
                        slot[i] = pet; break;
                    }
                }
                else
                {
                    if (slot[i] == pet)
                    {
                        slot[i] = null; break;
                    }
                }
            }
        }

        public bool GetPetState(PetInfo pet)
        {
            for (int i = 0; i < slot.Length; i++)
            {
                if (slot[i] == pet)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
