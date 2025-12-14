using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class WishWellView_WishItem : UIControllerBase, IUIPool<WishData>
    {
        [UIFieldInit("selFlag")]
        public GameObject selFlag;
        [UIFieldInit("DayValue")]
        public Text DayValueTxt;
        [UIFieldInit("RewardIcon")]
        public Image RewardIcon;
        [UIFieldInit("PetReward")]
        public CommItem PetItem;
        [UIFieldInit("RemedyNode")]
        public GameObject RemedyNode;
        [UIFieldInit("priceIcon")]
        public Image priceIconImg;
        [UIFieldInit("priceValue")]
        public Text priceValueTxt;
        [UIFieldInit("tipContent")]
        public Text TipContentTxt;
        [UIFieldInit("WishItemTemplate")]
        public Button clickBtn;
        [UIFieldInit("effectL")]
        public GameObject EffectLarge;
        [UIFieldInit("effectS")]
        public GameObject effectSmall;
        [UIFieldInit("CanWishNode")]
        public GameObject CanWishNode;
        [UIFieldInit("NotWishNode")]
        public GameObject NotWishNode;
        [UIFieldInit("grayBg")]
        public GameObject grayBg;
        [UIFieldInit("normalBg")]
        public GameObject normalBg;

        public WishData DataContext { get; private set; }

        protected override void OnAwake()
        {
            clickBtn.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.GetUIViewModel<WishWellView>().SelectWishItem(DataContext);
        }

        public void SetData(WishData wishData)
        {
            DataContext = wishData;

            UpdateUI();
        }

        public void UpdateUI()
        {
            var state = WishFSM.CalcCurrentWish(DataContext);
            DayValueTxt.text = string.Format(GameDocument.Instance.StrLib[3465], DataContext.TargetDay);
            CanWishNode.SetActiveEx(false);
            PetItem.gameObject.SetActiveEx(false);
            RewardIcon.gameObject.SetActiveEx(false);
            NotWishNode.SetActiveEx(false);

            grayBg.SetActiveEx(CommonTools.ServerTime < DataContext.OpenWishTime);
            normalBg.SetActiveEx(CommonTools.ServerTime >= DataContext.OpenWishTime);

            switch (state)
            {
                case UIStateEnum.Claimed:
                    RewardIcon.gameObject.SetActiveEx(true);
                    RewardIcon.SetSprite(UISpriteLoader.Common._common_icon_gou);
                    break;
                case UIStateEnum.WaitClaimDay:
                case UIStateEnum.WaitClaim:
                    if (DataContext.CurrentSelectView.Type == RewardTypeEnum.RtePet)
                    {
                        RewardIcon.gameObject.SetActiveEx(false);
                        PetItem.gameObject.SetActiveEx(true);

                        PetItem.SetData(DataContext.CurrentSelectView);
                    }
                    else
                    {
                        RewardIcon.gameObject.SetActiveEx(true);
                        PetItem.gameObject.SetActiveEx(false);
                        RewardIcon.SetSprite(DataContext.CurrentSelectView.Icon);
                    }
                    break;
                case UIStateEnum.WaitWishTime:
                    NotWishNode.SetActiveEx(true);
                    break;
                case UIStateEnum.WaitSelectWish:
                    NotWishNode.SetActiveEx(true);
                    CanWishNode.SetActiveEx(true);
                    break;
            }

            if (!DataContext.NeedRemedyClaim && !DataContext.NeedRemedySelectWish)
                RemedyNode.SetActiveEx(false);
            else
            {
                RemedyNode.SetActiveEx(true);
                RewardView priceData = DataContext.NeedRemedySelectWish ? DataContext.Price_RemedyOption : DataContext.Price_RemedyClaim;
                priceIconImg.SetSprite(priceData.Icon);
                priceValueTxt.text = priceData.Num.ToString();
            }

            TipContentTxt.text = GameDocument.Instance.StrLib[DataContext.DescribeId];

            EffectLarge.SetActiveEx(false);
            effectSmall.SetActiveEx(false);
            if (!DataContext.NeedRemedyClaim && !DataContext.NeedRemedySelectWish)
            {
                if (state == UIStateEnum.WaitSelectWish || state == UIStateEnum.WaitClaimDay)
                {
                    effectSmall.SetActiveEx(true);
                }
                if (state == UIStateEnum.WaitClaim)
                {
                    EffectLarge.SetActiveEx(true);
                }
            }
        }

        public void PoolSetData(WishData data)
        {
            SetData(data);
        }
    }
}
