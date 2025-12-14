using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using UnityEngine.UI;
using ETModel;
using System;
using ETHotfix.PetUtils;
using Excel;

namespace ETHotfix
{
    public class SelectPetItem : UIControllerBase, ILoopListItem<SelectPetItem.ISelectPetItem>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("pitchOn")]
        public Transform pitchOn;
        [UIFieldInit("selectPetItem")]
        public ButtonEx selectPetItem_Button;

        public ISelectPetItem petItem;


        public Action<SelectPetItem> selectPetItemActipon;
        protected override void OnAwake()
        {
            selectPetItem_Button.onClick.Add(() =>
            {
                if (petItem != null)
                    selectPetItemActipon?.Invoke(this);
            });
        }
        public void SetData(ISelectPetItem data)
        {
            if (data == null)
            {
                petItem = null;
                commPetItem.Hide();
                selectPetItem_Button.enabled = false;
                SetSelected(false);
                return;
            }
            commPetItem.Show();
            selectPetItem_Button.enabled = true;
            SetSelected(data.IsSelected);
            if (data.PetConfig == null)//宠物实例
            {
                commPetItem.SetPet(data.PetInfo);
            }
            else//配置宠物
            {
                commPetItem.SetPreviewPet(data.PetConfig);
            }
            petItem = data;
            if (data.IsShowInTeam)
            {
                commPetItem.SetStatus(data.PetInfo.petProto);

                selectPetItem_Button.enabled = data.PetInfo.petProto.CanUse();
            }
        }
        public void SelectThis(bool isSelected)
        {
            SetSelected(isSelected);
            ((PetSelectItemContext)petItem).IsSelected = isSelected;
        }
        private void SetSelected(bool isSelected)
        {
            pitchOn.gameObject.SetActive(isSelected);
        }
        public interface ISelectPetItem
        {
            PetInfo PetInfo { get; }
            bool IsSelected { get; }
            bool IsShowInTeam { get; }
            PetBaseProperties PetConfig { get; }
        }
    }
}