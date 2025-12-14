using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETModel.Proto;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistItemShopView_ShopItem : UIControllerBase, ILoopListItem<MistItemShopView_ShopItem.ShopItemInfo>
    {

        public struct ShopItemInfo
        {
            public int ItemType;
            public int ItemId;
            public UnityEngine.Vector2Int ShopPos;
        }

        [UIFieldInit("Icon")]
        public Image MoneyIcon;
        [UIFieldInit("price")]
        public Text PriceValue;
        [UIFieldInit("ItemIcon")]
        public Image ItemIcon;
        [UIFieldInit("ItemName")]
        public Text ItemName;
        [UIFieldInit("ShopItem")]
        public Button BuyButton;
        [UIFieldInit("guang")]
        public Image ItemHalo;
        [UIFieldInit("ItemBorder")]
        public Image ItemBorder;

        [UIFieldInit("sellOut")]
        public CImage sellOut;
        [UIFieldInit("Discount")]
        public CImage Discount;
        [UIFieldInit("discountNumber")]
        public GameClass.UI.LocalizationText discountNumber_LocalizationText;
        [UIFieldInit("discountNumber")]
        public UnityEngine.UI.Outline discountNumber_Outline;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("residueBg")]
        public CImage residueBg;
        [UIFieldInit("residueText")]
        public GameClass.UI.LocalizationText residueText_LocalizationText;
        [UIFieldInit("residueText")]
        public UnityEngine.UI.Outline residueText_Outline;
        [UIFieldInit("residueText")]
        public UnityEngine.UI.ContentSizeFitter residueText_ContentSizeFitter;
        [UIFieldInit("residueNumber")]
        public GameClass.UI.LocalizationText residueNumber;


        protected override void OnAwake()
        {
            BuyButton.onClick.Add(() =>
            {
                if (isSellOut == false)
                {
                    GameDocument.Instance.UIManager.ShowUI<MistItemBuyView>().SetItemData(m_dataContext, m_dataContext.ShopPos);
                }
            });
        }

        private ShopItemInfo m_dataContext;
        private RewardView priceReward;
        private bool isSellOut;
        public void SetData(ShopItemInfo itemData)
        {
            isSellOut = false;
            m_dataContext = itemData;
            sellOut.gameObject.SetActive(false);
            Discount.gameObject.SetActive(false);
            residueBg.gameObject.SetActive(false);
            if (m_dataContext.ItemType == 0)
            {
                var itemConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistItem>()["itemid"][itemData.ItemId];
                if (itemConf != null)
                {
                    ItemIcon.SetSprite(itemConf.iconres);
                    ItemName.text = GameDocument.Instance.StrLib[itemConf.itemname];
                    ItemName.color = itemConf.quality.GetQualityColor();
                    ItemHalo.SetQualityHaloRes(itemConf.quality);
                    ItemBorder.SetQualityResBg(itemConf.quality);
                    if (itemConf.itemprice.Count >= 3)
                    {
                        RewardTypeEnum moneyType = (RewardTypeEnum)itemConf.itemprice[0];
                        int price = itemConf.itemprice[2];
                        switch (moneyType)
                        {
                            case RewardTypeEnum.RteDiamond: MoneyIcon.SetSprite(UISpriteLoader.Item._common_huobi_zuanshi); break;
                            case RewardTypeEnum.RteGold: MoneyIcon.SetSprite(UISpriteLoader.Item._icon_moshi); break;
                        }
                        priceReward = new RewardView(moneyType, 0, price);
                        PriceValue.text = price.ToString();
                    }
                }
            }
            else if (m_dataContext.ItemType == 1)
            {
                var shopShellConfig = GameDocument.Instance.ShopManager.GetShopSell(m_dataContext.ItemId);
                if (shopShellConfig != null)
                {
                    RewardView reward = new RewardView(shopShellConfig.cargo);
                    ItemIcon.SetSprite(reward.Icon);
                    ItemName.text = reward.Name;
                    ItemName.color = reward.Quality.GetQualityColor();
                    ItemHalo.SetQualityHaloRes(reward.Quality);
                    ItemBorder.SetQualityResBg(reward.Quality);
                    CommItem.SetData(reward);
                    if (shopShellConfig.price.Count >= 3)
                    {
                        RewardTypeEnum moneyType = (RewardTypeEnum)shopShellConfig.price[0];
                        int price = shopShellConfig.price[2];
                        switch (moneyType)
                        {
                            case RewardTypeEnum.RteDiamond: MoneyIcon.SetSprite(UISpriteLoader.Item._common_huobi_zuanshi); break;
                            case RewardTypeEnum.RteGold: MoneyIcon.SetSprite(UISpriteLoader.Item._icon_moshi); break;
                        }
                        priceReward = new RewardView(moneyType, 0, price);
                        PriceValue.text = price.ToString();
                    }

                    if (shopShellConfig.price.Count >= 3 && shopShellConfig.originalprice.Count >= 3)
                    {
                        var sale = (int)(shopShellConfig.price[2] * 1.0f / shopShellConfig.originalprice[2]);
                        var DiscountStr = CommonTools.GetDiscountStr(sale);
                        Discount.gameObject.SetActive(true);
                        discountNumber_LocalizationText.text = DiscountStr;
                    }
                    sellOut.gameObject.SetActive(false);
                    residueBg.gameObject.SetActive(true);
                    var dic = GameDocument.Instance.MistBattleManager.GetCurrentMistRule().GoodsTimesDic;
                    if (dic.ContainsKey(shopShellConfig.id))
                    {
                        sellOut.gameObject.SetActive(dic[shopShellConfig.id] >= shopShellConfig.maxbuyonetime);
                        isSellOut = dic[shopShellConfig.id] >= shopShellConfig.maxbuyonetime;
                        residueNumber.text =$"{shopShellConfig.maxbuyonetime - dic[shopShellConfig.id]}";
                    }
                    else
                    {
                        residueNumber.text = $"{shopShellConfig.maxbuyonetime}";
                    }
                   
                }
            }
            CommItem.gameObject.SetActive(m_dataContext.ItemType == 1);
            ItemBorder.gameObject.SetActive(m_dataContext.ItemType == 0);
        }
    }
}
