using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("PetSelectPetGemView", EnumUIType.Window)]
    public partial class PetSelectPetGemView : UIViewModelBase
    {
        public int fiterType = (int)PetType.All;
        private List<PetGemInfo> petGemInfos;

        private PetInfo petInfo;
        PetGemManager manager;


        private PetSelectPetGemItem _preSelectItemView;
        private PetGemInfo _selectedPetGemInfo;
        private PetGemInfo SelectedPetGemItem
        {
            set
            {
                _selectedPetGemInfo = value;
                OpenPetGemTip(_selectedPetGemInfo);
            }
            get { return _selectedPetGemInfo; }
        }


        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetGemManager;
            Btn_Close.onClick.Add(() => { Hide(); });

            foreach (var it in Toggle)
            {
                it.onValueChanged.Add((s) =>
                {
                    if (s)
                    {
                        PetToggle(it.gameObject.transform.GetSiblingIndex());
                    }
                });
            }
        }

        void PetToggle(int index)
        {
            fiterType = index;
            RefreshAllView();
        }

        private void OpenPetGemTip(PetGemInfo gemInfo)
        {
            if (gemInfo!=null)
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemAttributeTip>().SetData(petInfo, gemInfo,true);
            }
        }

        void RefreshAllView()
        {
            if (fiterType != 0)
            {
                petGemInfos = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort.Where(s => s.GemType == fiterType).ToList();
            }
            else
            {
                petGemInfos = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort;
            }
            PetScrollView_LoopListView.UpdateList<PetGemInfo, PetSelectPetGemItem>(this, petGemInfos, (item) =>
              {
                  item.action = ClickPet;
                  item.OnRefreshSelection(null);
              });
        }

        private void ClickPet(PetSelectPetGemItem petDisplay)
        {
        
            if (SelectedPetGemItem != petDisplay.curData)
            {
                SelectedPetGemItem = petDisplay.curData;
                if (_preSelectItemView != null)
                {
                    _preSelectItemView.OnRefreshSelection(SelectedPetGemItem);
                }
                petDisplay.OnRefreshSelection(SelectedPetGemItem);
            }
            else
            {
                OpenPetGemTip(_selectedPetGemInfo);
            }
            _preSelectItemView = petDisplay;
        }

        public void SetData(PetInfo info)
        {
            this.petInfo = info;
            fiterType = 0;
            Toggle[0].isOn = true;
            RefreshAllView();
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip -= PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {
            RefreshAllView();
        }

        private void PetGemManager_OnPetGemEquip(string arg1, string arg2)
        {
            RefreshAllView();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip += PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            RefreshAllView();
        }
    }
}
