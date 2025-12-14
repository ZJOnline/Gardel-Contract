using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;

namespace ETHotfix
{
    public class CompareFightDisableItem : UIControllerBase, ILoopListItem<PetBaseProperties>
    {
        [UIFieldInit("Item")]
        public CImage Item_Image;
        [UIFieldInit("Item")]
        public ButtonEx Item_ButtonEx;
        [UIFieldInit("CommPetItemSkin")]
        public ETHotfix.CommPetItem CommPetItemSkin;

        public PetBaseProperties data { get; private set; }
        private Action<CompareFightDisableItem> clickCall;

        protected override void OnAwake()
        {
            Item_ButtonEx.onClick.Add(() =>
            {
                clickCall?.Invoke(this);
            });
        }

        protected override void OnShow()
        {

        }

        protected override void OnHide()
        {
            clickCall = null;
        }

        public void SetData(PetBaseProperties _data)
        {
            data = _data;
            CommPetItemSkin.SetPetConfig(data, 1, data.startrarity, 0);
        }

        public void SetBack(bool show)
        {
            CommPetItemSkin.SetBalck(show);
        }

        public void ItemClickCall(Action<CompareFightDisableItem> _clickCall)
        {
            clickCall = _clickCall;
        }
    }
}
