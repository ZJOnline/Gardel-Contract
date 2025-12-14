using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using ETHotfix.PetUtils;
using System;

namespace ETHotfix
{
    public class SRPV_Item : UIControllerBase, ILoopListItem<PetInfo>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("ImageMask")]
        public CImage ImageMask;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("Image")]
        public CImage Image_Image;
        [UIFieldInit("Image")]
        public ButtonEx Image_ButtonEx;

        public PetInfo petInfo { get; private set; }

        public Action<SRPV_Item> clickAction;

        protected override void OnAwake()
        {
            Image_ButtonEx.onClick.Add(OnClick_Item);
        }

        protected override void OnShow()
        {
        }

        public void SetData(PetInfo _data)
        {
            petInfo = _data;
            CommPetItem.SetPet(petInfo);
            TextName.text = petInfo.Name.AddEvolveLvString(petInfo.EvolveLv).SetPetNameByQuality(petInfo.Rarity);
            ShowMask(false);
        }

        public void ShowMask(bool show)
        {
            ImageMask.gameObject.SetActive(show);
        }

        private void OnClick_Item()
        {
            clickAction?.Invoke(this);
        }
    }
}
