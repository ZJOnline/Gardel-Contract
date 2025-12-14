using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using UnityEngine.UI;
using System;
using ETHotfix.GameManager;
using Excel;
using ETHotfix.Proto;
using GameClass.UI;

namespace ETHotfix
{
    public class ShopingItem : UIControllerBase, ILoopListItem<ShopigInfo>
    {
        [UIFieldInit("residueNumber")]
        public GameClass.UI.LocalizationText residueNumber;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("price")]
        public GameClass.UI.LocalizationText price;
        [UIFieldInit("currecy")]
        public CImage currecy;
        [UIFieldInit("shopingBg")]
        public CImage shopingBg;
        [UIFieldInit("sellOut")]
        public CImage sellOut;
        [UIFieldInit("residueBg")]
        public CImage residueBg;
        [UIFieldInit("shopingItem")]
        public ButtonEx shopingItem_ButtonEx;
        [UIFieldInit("shopingItem")]
        public SimpleRaycast shopingItem_SimpleRaycast;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("tag")]
        public GameClass.UI.LocalizationImage tag;
        [UIFieldInit("originalPrice")]
        public GameClass.UI.LocalizationText originalPrice;
        [UIFieldInit("originalNode")]
        public UnityEngine.UI.HorizontalLayoutGroup originalNode;
        [UIFieldInit("Lock")]
        public CImage Lock;


        public int id;
        public ShopTypeEnum shopId;
        private ShopManager shopManager;
        public Action<ShopingItem> shopingItemAction;
        public ShopigInfo ShopigInfo { get => shopigInfo; }
        private ShopigInfo shopigInfo;
        public const string yellowColorFromat = "#FEC000";
        public Color yellowColor;
        public bool IsLock => (shopigInfo.unlockCondition > 0 && !GameDocument.Instance.ShopManager.CompleteMissionId.Contains(shopigInfo.unlockCondition));
        protected override void OnAwake()
        {
            shopManager = GameDocument.Instance.ShopManager;
            shopingItem_ButtonEx.onClick.Add(() =>
            {
                shopingItemAction?.Invoke(this);
            });
            yellowColor = yellowColorFromat.ToColor();
        }
        protected override void OnShow()
        {
            shopManager.OnshopBuyUpdate += ShopManager_OnshopBuyUpdate;
            GameDocument.Instance.BagManager.BagItemsUpdate += BagManager_BagItemsUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (shopigInfo.price[0] != (int)RewardTypeEnum.RteItem)
            {
                UpdatePrice();
            }
        }

        private void BagManager_BagItemsUpdate(List<int> obj)
        {
            if (shopigInfo.price[0] == (int)RewardTypeEnum.RteItem)
            {

                if (obj.Contains(shopigInfo.price[1]))
                {
                    UpdatePrice();
                }
            }
        }

        protected override void OnHide()
        {
            shopManager.OnshopBuyUpdate -= ShopManager_OnshopBuyUpdate;
            GameDocument.Instance.BagManager.BagItemsUpdate -= BagManager_BagItemsUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= PlayerManager_OnMoneyUpdate;
        }
        private void ShopManager_OnshopBuyUpdate(ShopTypeEnum shopType, ShopigInfo shopInfo)
        {
            if (shopId == shopType && shopigInfo.Id == shopInfo.Id)
            {
                SetData(shopInfo);
            }
            else
            {
                UpdatePrice();
            }
        }

        private void UpdatePrice()
        {
            if (!ResUtil.EnoughRes(shopigInfo.price))
            {
                price.text = shopigInfo.price[2].ToKMString().SetColorByForamt(ColorStringUtil.redFromat);
            }
            else
            {
                price.text = shopigInfo.price[2].ToKMString();
            }
            if (shopigInfo.originalPrice != null && shopigInfo.originalPrice.Count > 0 && shopigInfo.originalPrice[2] != shopigInfo.price[2])
            {
                originalNode.gameObject.SetActive(true);
                originalPrice.text = shopigInfo.originalPrice[2].ToKMString();
                price.color = yellowColor;
            }
            else
            {
                originalNode.gameObject.SetActive(false);
                price.color = Color.white;
            }
        }

        public void SetData(ShopigInfo data)
        {
            shopigInfo = data;
            gameObject.SetActive(true);
            UpdatePrice();

            name.text = data.name.SetNameByQuality(data.rarity);
            CommItem.SetRewardView(new RewardView(data.goodsType, data.itemId, data.itemCount));
            ShopSell shopSell = GameDocument.Instance.ShopManager.GetShopSell(shopigInfo.Id);
            if (shopSell != null)
            {
                tag.gameObject.SetActive(shopSell.tag > 0);
                switch (shopSell.tag)
                {
                    case 1:
                        tag.SetSprite(UISpriteLoader.Shoping._lfxw_icon_xiyou);
                        break;
                }
            }
            else
            {
                tag.gameObject.SetActive(false);
            }
            residueNumber.text = Mathf.Max(0, data.residueCount).ToString();

            id = data.Id;
            shopId = (ShopTypeEnum)data.shopId;
            var detailData = RewardView.GetDetailData((RewardTypeEnum)data.price[0], data.price[1]);//
            currecy.SetSprite(detailData.Icon);
            shopingBg.SetQualityHaloRes(data.rarity);
            if (data.buyLimit < 0)
            {
                sellOut.gameObject.SetActive(false);
                residueBg.gameObject.SetActive(false);
            }
            else
            {
                sellOut.gameObject.SetActive(data.residueCount <= 0);
                residueBg.gameObject.SetActive(true);
            }

            bool isFree = data.shopId > 0 && GameDocument.Instance.ShopManager.GetShopConfig(data.shopId).freegetids.Contains(data.Id);
            if (isFree)
            {
                comRedPoint.SetPoint(RedTreeNodeName.SHOP_LEAF, data.shopId + "-" + data.Id);
            }
            else
            {
                comRedPoint.SetPoint("");
            }
            Lock.gameObject.SetActive(IsLock);
        }


    }
}