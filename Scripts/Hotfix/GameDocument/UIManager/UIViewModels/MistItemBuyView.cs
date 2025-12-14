using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;
using ETModel.Proto;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using static ETHotfix.MistItemShopView_ShopItem;

namespace ETHotfix
{
    [UIViewModel("MistItemBuyView", EnumUIType.Window)]
    public partial class MistItemBuyView : UIViewModelBase
    {
        public ShopItemInfo DataContext { get; private set; }
        public Vector2Int ShopCellPos { get; private set; }

        protected override void OnAwake()
        {
            Ok_ButtonEx.onClick.Add(OnBuyButtonClick);
            Btn_Close.onClick.Add(Hide);
        }

        RewardView costReward;
        public void SetItemData(ShopItemInfo item, UnityEngine.Vector2Int shopCellPos)
        {
            DataContext = item;
            ShopCellPos = shopCellPos;
            if (DataContext.ItemType == 0)
            {
                var itemConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistItem>()["itemid"][item.ItemId];
                name_LocalizationText.text = GameDocument.Instance.StrLib[itemConf.itemname];
                name_LocalizationText.color = itemConf.quality.GetQualityColor();
                info_LocalizationText.text = GameDocument.Instance.StrLib[itemConf.itemdes];
                shopIcon.SetSprite(itemConf.iconres);
                shopIconBg.SetQualityResBg(itemConf.quality);
                if (itemConf.itemprice.Count >= 3)
                {
                    RewardTypeEnum moneyType = (RewardTypeEnum)itemConf.itemprice[0];
                    int price = itemConf.itemprice[2];
                    costReward = new RewardView(moneyType, 0, price);
                    consumeBar_ConsumeBar.SetRewardView(costReward, true, true);
                }
            }
            else if (DataContext.ItemType == 1)
            {
                var shopShellConfig = GameDocument.Instance.ShopManager.GetShopSell(DataContext.ItemId);
                if (shopShellConfig != null)
                {
                    RewardView reward = new RewardView(shopShellConfig.cargo);
                    shopIcon.SetSprite(reward.Icon);
                    shopIconBg.SetQualityResBg(reward.Quality);
                    name_LocalizationText.text = reward.Name;
                    name_LocalizationText.color = reward.Quality.GetQualityColor();
                    var detaildata= RewardView.GetDetailData(reward.Type,reward.Id);
                    CommItem.SetData(reward);
                    info_LocalizationText.text = detaildata.Desc;
                    if (shopShellConfig.price.Count >= 3)
                    {
                        RewardTypeEnum moneyType = (RewardTypeEnum)shopShellConfig.price[0];
                        int price = shopShellConfig.price[2];
                        costReward = new RewardView(moneyType, 0, price);
                        consumeBar_ConsumeBar.SetRewardView(costReward, true, true);
                    }
                }
            }
            shopIconBg.gameObject.SetActive(DataContext.ItemType == 0);
            CommItem.gameObject.SetActive(DataContext.ItemType == 1);
        }

        private async void OnBuyButtonClick()
        {
            if (costReward != null)
            {
                if (ResUtil.EnoughRes((int)costReward.Type, costReward.Id, costReward.Num))
                {
                    if (GameDocument.Instance.MistBattleManager.ItemShop.IsItemSlotFilledUp())
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2088]);
                        return;
                    }
                    Ok_ButtonEx.interactable = false;

                    var result = await
                        GameDocument.Instance.MistBattleManager.ItemShop.BuyItem(DataContext, ShopCellPos);

                    if (result != MistRetCode.MrcSuccess)
                        TipsView.ShowTipsView(result);

                    Ok_ButtonEx.interactable = true;
                    AudioManager.PlaySound(52);
                    Hide();
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[10072]);
                }
            }
        }
    }
}
