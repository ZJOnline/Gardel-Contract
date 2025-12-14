using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class WishWellView_ItemWishItem : UIControllerBase
    {
        [UIFieldInit("ItemCountTxt")]
        public Text CountTxt;
        [UIFieldInit("ItemIcon")]
        public Image itemIcon;
        [UIFieldInit("name")]
        public Text NameTxt;
        [UIFieldInit("WishItem")]
        public Button ClickBtn;
        [UIFieldInit("WishItem")]
        public CanvasGroup canvas;

        [UISerializable]
        public PosEnum Pos;

        public event Action<PosEnum, WishWellView_ItemWishItem> OnClick;
        public RewardView DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(() => OnClick?.Invoke(Pos, this));
        }

        public void SetData(RewardView rewardData)
        {
            NameTxt.text = rewardData.Name;
            DataContext = rewardData;
            itemIcon.SetSprite(rewardData.Icon);
            CountTxt.text = rewardData.Num.ToString();
        }

        public enum PosEnum
        {
            Left, Center, Right
        }
    }
}
