using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using Excel;
using System.Linq;
using UnityEngine.UI;
using ETHotfix.Proto;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    interface IBuyItemDesc
    {
        void SetShopInfo(ShopSell shopSell);
        void SetItemInfo(RewardView item);
        void Hide();
        void Show();
    }
    enum BuyDescType
    {
        Noraml,
        Rune
    }
    [UIViewModel("buyShopingItem", EnumUIType.Window)]
    public partial class buyShopingItem : UIViewModelBase
    {
        private ShopManager manager;

        IBuyItemDesc buyItemDesc;
        private int shopShellId;
        private int residueCount;
        private int buylimit;
        private ShopSell shopSell;

        private StrLib strLib;

        private int count = 1;

        private int maxBuyOneTime;
        public List<int> cachePrice = new List<int>() { 0, 0, 0 };
        public List<int> price;
        private bool canBuyIt;
        System.Action<int> BuyAction;
        int discount = 100;
        int min = 1;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ShopManager;
            strLib = GameDocument.Instance.StrLib;

            add_RepeatedButton.onClick.Add(() =>
            {
                count++;
                if (maxBuyOneTime > 0 && count > maxBuyOneTime)
                {
                    count = maxBuyOneTime;
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1067], maxBuyOneTime));//已达单次最大上限
                }
                else if (residueCount >= 0 && count > residueCount)
                {
                    count = residueCount;
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1069]);//已达单次最大上限
                }
                RefreshView();
            });
            remove_RepeatedButton.onClick.Add(() =>
            {
                if (int.Parse(number_InputField.text) <= 1)
                {
                    return;
                }
                count--;
                RefreshView();
            });

            Ok_ButtonEx.onClick.Add(() =>
            {
                if (string.IsNullOrEmpty(number_InputField.text))
                {
                    return;
                }
                if (GameDocument.Instance.ShopManager.ShopInfoDic.ContainsKey(ShopTypeEnum))
                {
                    ShopConfig shopConfig = GameDocument.Instance.ShopManager.GetShopConfig((int)ShopTypeEnum);
                    if ((shopConfig.autorefresh > 0) && (GameDocument.Instance.ShopManager.ShopInfoDic[ShopTypeEnum].NextRefreshTime <= CommonTools.CurrentTimestamp))//有自动刷新功能的时间到了，需要请求消息
                    {
                        //Debug.Log("有自动刷新功能的时间到了，需要请求消息");
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[799], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                        {
                            GameDocument.Instance.ShopManager.ReqShopInit(ShopTypeEnum);
                        });
                        Hide();
                        return;
                    }
                }
                if (ResUtil.TryUseResNotShowTip(cachePrice))
                {
                    if (BuyAction != null)
                    {
                        BuyAction.Invoke(int.Parse(number_InputField.text));
                    }
                    else
                    {
                        manager.ReqBuy(ShopTypeEnum, shopShellId, int.Parse(number_InputField.text));
                    }
                }
                else
                {
                    Hide();
                    return;
                }
                Hide();
            });
            Btn_Close.onClick.Add(() => Hide());
            number_InputField.onValueChanged.Add(OnValueChangeed);
        }

        private void OnValueChangeed(string obj)
        {
            int number = 0;
            if (int.TryParse(obj, out number))
            {
                count = number;
            }
            else
            {
                if (string.IsNullOrEmpty(obj))
                {
                    count = 0;
                    return;
                }
            }
            RefreshView();
        }
        ShopTypeEnum ShopTypeEnum;
        #region 其他
        /// <summary>
        /// 活动
        /// </summary>
        /// <param name="buyItem"></param>
        /// <param name="buyAction"></param>
        public static void InvokeActivity(IActivityBuyItem buyItem, System.Action<int> buyAction = null)
        {
            var reward = buyItem.RewardList[0];
            List<int> price = new List<int>() { (int)buyItem.Price.Type, buyItem.Price.Id, (int)buyItem.Price.Num };
            InvokeNormal(reward.Type, reward.Id, (int)reward.Num, buyItem.LimitBuyCount - buyItem.AlreadBuyTimes, 100, -1, price, buyItem.LimitBuyCount, buyAction);
        }

        /// <summary>
        ///  普通物品购买界面（参数为ShopigInfo）
        /// </summary>
        /// <param name="shopigInfo"></param>
        /// <param name="buyAction"></param>
        public static void InvokeNormal(ShopigInfo ShopigInfo, System.Action<int> buyAction = null)
        {
            InvokeNormal(ShopigInfo.goodsType, ShopigInfo.itemId, ShopigInfo.itemCount, ShopigInfo.residueCount, 100, -1, ShopigInfo.price, ShopigInfo.buyLimit, buyAction);
        }

        public static void InvokeNormal(RewardTypeEnum cargoType, int itemId, int itemCount, int residueCount, int discount, int maxBuyOneTime, List<int> shopPrice, int buylimit, System.Action<int> buyAction)
        {
            var ui = GameDocument.Instance.UIManager.ShowUI<buyShopingItem>();
            ui.SetInfo(cargoType, itemId, itemCount, residueCount, discount, maxBuyOneTime, shopPrice, buylimit, buyAction);
        }


        /// <summary>
        /// 普通物品购买界面
        /// </summary>
        /// <param name="cargoType">商品类型</param>
        /// <param name="itemId">物品id</param>
        /// <param name="itemCount">物品数量</param>
        /// <param name="residueCount">剩余次数</param>
        /// <param name="discount">折扣</param>
        /// <param name="maxBuyOneTime">一次购买最大次数 -1表示没有限制</param>
        /// <param name="shopPrice">价格</param>
        /// <param name="buylimit">总的购买次数</param>
        /// <param name="buyAction">购买返回事件</param>
        private void SetInfo(RewardTypeEnum cargoType, int itemId, int itemCount, int residueCount, int discount, int maxBuyOneTime, List<int> shopPrice, int buylimit, System.Action<int> buyAction)
        {
            SetLockState(null);
            BuyAction = buyAction;
            this.shopShellId = itemId;
            this.residueCount = residueCount;
            this.discount = discount;
            this.buylimit = buylimit;
            this.maxBuyOneTime = maxBuyOneTime;
            price = shopPrice;
            count = 1;
            for (int i = 0; i < price.Count; i++)
            {
                cachePrice[i] = price[i];
            }
            cachePrice[2] = GetPrice();
            consumeBar_ConsumeBar.SetCfgInfo(cachePrice);
            number_InputField.text = count.ToString();
            if (cargoType == RewardTypeEnum.RteRune)
            {
                buyNumber.transform.gameObject.SetActive(false);
            }
            else
            {
                if (buylimit == 1)
                {
                    buyNumber.transform.gameObject.SetActive(false);
                }
                else if ((buylimit < 0) || (buylimit > 1))
                {
                    buyNumber.transform.gameObject.SetActive(true);
                }
            }
            LoadItemDesc(cargoType);
            buyItemDesc.SetItemInfo(new RewardView(cargoType, itemId, itemCount));
            RefreshView();
        }
        #endregion

        #region 商城
        /// <summary>
        /// 商城使用
        /// </summary>
        /// <param name="shopigInfo"></param>
        /// <param name="shopType"></param>
        /// <param name="buyAction"></param>
        public static void InvokeByShop(ShopigInfo shopigInfo, ShopTypeEnum shopType, System.Action<int> buyAction = null, string lockTip = null)
        {
            InvokeByShop(shopigInfo.Id, shopigInfo.residueCount, shopType, shopigInfo.discount, buyAction, lockTip);
        }
        public static void InvokeByShop(int shopShellId, int residueCount, ShopTypeEnum shopType, int discount = 100, System.Action<int> buyAction = null, string lockTip = null)
        {
            var ui = GameDocument.Instance.UIManager.ShowUI<buyShopingItem>();
            ui.SetInfoByShop(shopShellId, residueCount, shopType, discount, buyAction, lockTip);
        }

        private void SetLockState(string lockTip)
        {
            var isLock = !string.IsNullOrEmpty(lockTip);
            Ok_ButtonEx.gameObject.SetActive(!isLock);
            LockTip.gameObject.SetActive(isLock);
            if (isLock)
            {
                LockTip.text = lockTip;
            }
        }

        /// <summary>
        /// 根据商城显示
        /// </summary>
        /// <param name="shopShellId"></param>
        /// <param name="residueCount"></param>
        /// <param name="shopType"></param>
        /// <param name="discount"></param>
        /// <param name="buyAction"></param>
        public void SetInfoByShop(int shopShellId, int residueCount, ShopTypeEnum shopType, int discount = 100, System.Action<int> buyAction = null, string lockTip = null)
        {
            BuyAction = buyAction;
            this.shopShellId = shopShellId;
            this.residueCount = residueCount;
            this.discount = discount;
            ShopTypeEnum = shopType;
            shopSell = manager.GetShopSell(shopShellId);
            count = 1;
            if (shopSell != null)
            {

                RewardTypeEnum cargoType = (RewardTypeEnum)shopSell.cargo[0];
                maxBuyOneTime = shopSell.maxbuyonetime;
                price = shopSell.price;
                for (int i = 0; i < price.Count; i++)
                {
                    cachePrice[i] = price[i];
                }
                cachePrice[2] = GetPrice();
                consumeBar_ConsumeBar.SetCfgInfo(cachePrice);
                number_InputField.text = count.ToString();
                if (cargoType == RewardTypeEnum.RteRune)
                {
                    buyNumber.transform.gameObject.SetActive(false);
                }
                else
                {
                    if (shopSell.buylimit == 1)
                    {
                        buyNumber.transform.gameObject.SetActive(false);
                    }
                    else if ((shopSell.buylimit < 0) || (shopSell.buylimit > 1))
                    {
                        buyNumber.transform.gameObject.SetActive(true);
                    }
                }
                LoadItemDesc(cargoType);
                buyItemDesc.SetShopInfo(shopSell);
                RefreshView();
            }
            SetLockState(lockTip);

        }

        #endregion

        private int GetPrice()
        {
            return (int)(price[2] * discount / ShopManager.DiscountRate);
        }

        void RefreshView()
        {
            count = residueCount >= 0 ? Mathf.Min(residueCount, (maxBuyOneTime > 0 ? Mathf.Min(count, maxBuyOneTime) : count)) : (maxBuyOneTime > 0 ? Mathf.Min(count, maxBuyOneTime) : count);
            count = Mathf.Max(count, min);
            number_InputField.text = count.ToKMString();
            cachePrice[2] = GetPrice() * count;
            consumeBar_ConsumeBar.SetCfgInfo(cachePrice);
            canBuyIt = ResUtil.EnoughRes(cachePrice);
            number_InputField.caretColor = canBuyIt ? Color.white : Color.red;
        }
        Dictionary<BuyDescType, IBuyItemDesc> descDic = new Dictionary<BuyDescType, IBuyItemDesc>();
        public void LoadItemDesc(RewardTypeEnum rewardType)
        {
            if (buyItemDesc != null)
                buyItemDesc.Hide();
            BuyDescType descType;
            switch (rewardType)
            {
                case RewardTypeEnum.RteRune:
                    descType = BuyDescType.Rune;
                    break;
                default:
                    descType = BuyDescType.Noraml;
                    break;
            }

            if (!descDic.ContainsKey(descType))
            {
                switch (descType)
                {
                    case BuyDescType.Noraml:
                        buyItemDesc = CreateChildController<BuyNormalItemDesc>(AssetList.BuyNormalItemDesc, target.transform);
                        break;
                    case BuyDescType.Rune:
                        buyItemDesc = CreateChildController<BuyRuneDesc>(AssetList.BuyRuneDesc, target.transform);
                        break;
                }
                descDic.Add(descType, buyItemDesc);
            }
            else
            {
                buyItemDesc = descDic[descType];
                buyItemDesc.Show();
            }
        }

    }
}