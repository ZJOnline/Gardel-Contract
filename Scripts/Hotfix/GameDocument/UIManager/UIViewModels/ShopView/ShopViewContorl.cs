using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using ETHotfix.Proto;
using Excel;
using ETHotfix.GameManager;
using System.Linq;
using SuperScrollView;
using System;
using ETHotfix.PetUtils;

namespace ETHotfix
{

    public partial class ShopViewContorl : UIControllerBase
    {
        [UIFieldInit("handleRefresh")]
        GameObject handleRefresh;
        [UIFieldInit("refreshConsumeBar")]
        ConsumeBar refreshConsumeBar;
        [UIFieldInit("shopCenterScroll")]
        public ScrollRect shopCenterScroll;
        [UIFieldInit("shopCenterScroll")]
        public SuperScrollView.LoopListView shopCenterScroll_LoopListView;
        [UIFieldInit("leftBtn")]
        public UnityEngine.UI.Button leftBtn_Button;
        [UIFieldInit("rightBtn")]
        public UnityEngine.UI.Button rightBtn_Button;
        [UIFieldInit("shopName")]
        public GameClass.UI.LocalizationText shopName;
        [UIFieldInit("countDownPlayer")]
        public ETHotfix.CountDownPlayerCtrl countDownPlayer_CountDownPlayerCtrl;
        [UIFieldInit("refreshBtn")]
        public UnityEngine.UI.Button refreshBtn_Button;
        [UIFieldInit("remainCount")]
        public GameClass.UI.LocalizationText remainCount;
        [UIFieldInit("autoRefresh")]
        public UnityEngine.GameObject autoRefresh;
        [UIFieldInit("currencyBars")]
        public UnityEngine.UI.HorizontalLayoutGroup currencyBars;
        [UIFieldInit("LvlRange")]
        public UnityEngine.UI.Text LvlRange;
        [UIFieldInit("ShopLvl")]
        public UnityEngine.UI.Text ShopLvl;
        [UIFieldInit("Tip")]
        public UnityEngine.UI.Text Tip;


        private StrLib strLib;
        private ShopManager manager;
        private ShopConfig shopConfig;
        List<ShopigInfo> petShop;
        List<ShopigInfo> emptyPetShop = new List<ShopigInfo>();

        public delegate void OnShopIdDragHandle(int id);
        public event OnShopIdDragHandle OnShopIdDrag;
        LoopListViewHelper.LoopListOption listOption;
        public ShopTypeEnum shopId = ShopTypeEnum.StePet;
        string remainColorFormat = "#07e311";
        public ShopInfo ShopInfo
        {
            get
            {
                if (manager.ShopInfoDic.ContainsKey(shopId))
                {
                    return manager.ShopInfoDic[shopId];
                }
                return null;
            }
        }
        protected override void OnAwake()
        {

            manager = GameDocument.Instance.ShopManager;


            strLib = GameDocument.Instance.StrLib;

            leftBtn_Button.onClick.Add(() =>
            {
                listOption.RollToLastPage();
            });
            rightBtn_Button.onClick.Add(() =>
            {
                listOption.RollToNextPage();
            });
            refreshBtn_Button.onClick.Add(() =>
            {
                manager.TryReqRefreshShop(shopId);
            });
            leftBtn_Button.gameObject.SetActive(false);
            rightBtn_Button.gameObject.SetActive(false);
            shopCenterScroll_LoopListView.mOnSnapNearestChanged += OnSnapNearestChanged;
        }

        protected override void OnShow()
        {
            manager.RefreshShop += LoadShopingData;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            manager.MissionUpdateAction += Manager_MissionUpdateAction;
            if (shopConfig != null)
                SetRefreshInfo();
        }

        protected override void OnHide()
        {
            manager.RefreshShop -= LoadShopingData;
            manager.MissionUpdateAction -= Manager_MissionUpdateAction;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
        }


        private void Manager_MissionUpdateAction()
        {
            shopCenterScroll_LoopListView.RefreshAllShownItem();
        }
        private void PlayerManager_OnVipLevelUpdate()
        {
            SetRefreshInfo();
        }
        List<CurrecyBar> currecyBarItems = new List<CurrecyBar>();
        public void SetShopInfo(ShopTypeEnum shopId)
        {
            this.shopId = shopId;
            shopConfig = manager.GetShopConfig((int)shopId);
            foreach (CurrecyBar it in currecyBarItems)
            {
                it.Hide();
            }
            int i = 0;
            foreach (var it in shopConfig.showres)
            {
                CurrecyBar bar = null;
                if (currecyBarItems.Count > i)
                {
                    bar = currecyBarItems[i];
                }
                else
                {
                    bar = CreateChildController<CurrecyBar>("CurrencyBar", currencyBars.transform);
                    currecyBarItems.Add(bar);
                }
                bar.Show();
                bar.SetType((MoneyType)it[0], null, it[1]);
                i++;
            }
            shopName.text = strLib[shopConfig.shopname];
            petShop = emptyPetShop;
            if (ShopInfo != null && shopCenterScroll_LoopListView.IsInited)
            {
                UpdateView();
                shopCenterScroll_LoopListView.ResetListView();
            }
            leftBtn_Button.gameObject.SetActive(false);
            manager.TryReqShopInit(shopId);
        }

        /// <summary>
        /// 商品实例化
        /// </summary>
        private void LoadShopingData(ShopTypeEnum sId)
        {
            if (shopId != (ShopTypeEnum)sId)
                return;
            petShop = manager.ShopDataInfoDic[shopId];
            rightBtn_Button.gameObject.SetActive(petShop.Count > shopCenterScroll.content.GetChild(0).childCount);
            shopCenterScroll_LoopListView.SetSnapTargetItemIndex(0);
            UpdateView();
        }
        public void UpdateView()
        {
            listOption = shopCenterScroll_LoopListView.UpdateList<ShopigInfo, ShopingItem>(this, petShop, (shopingItem) =>
            {
                shopingItem.shopingItemAction = BuyShop;
            });
            listOption.SetPageMode();
            SetRefreshInfo();
        }


        /// <summary>
        /// 商品操作
        /// </summary>
        /// <param name="item"></param>
        private void BuyShop(ShopingItem item)
        {
            if (item == null) { return; }
            if (item.IsLock)
            {
                buyShopingItem.InvokeByShop(item.ShopigInfo, shopId, null, item.ShopigInfo.lockTip);
                return;
            }
            if ((item.ShopigInfo.buyLimit > 0) && (item.ShopigInfo.residueCount <= 0))
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3036]);
                return;
            }
            buyShopingItem.InvokeByShop(item.ShopigInfo, shopId);
        }
        void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
        {
            SetLeftAndRightBtn();
        }
        public void SetLeftAndRightBtn()
        {
            int curNearestItemIndex = shopCenterScroll_LoopListView.CurSnapNearestItemIndex;
            leftBtn_Button.gameObject.SetActive(curNearestItemIndex >= 1);
            rightBtn_Button.gameObject.SetActive(curNearestItemIndex + 1 < shopCenterScroll_LoopListView.ItemTotalCount);
        }
        public int GetRefhcountevyday(ShopConfig shopConfig)
        {
            if (shopConfig.id == (int)ShopTypeEnum.SteBlackMarket)
            {
                return GameDocument.Instance.PlayerManager.VipAddition.boutiquemanualrefreshlimit;
            }
            return shopConfig.refhcountevyday;
        }
        public void SetRefreshInfo()
        {
            handleRefresh.SetActive(shopConfig.manualrefresh == 1);//手动刷新
            autoRefresh.gameObject.SetActive(shopConfig.autorefresh > 0);//自动刷新
            if (shopConfig.manualrefresh == 1)
            {
                List<ShopRefreshSpend> shopRefresh = null;
                if (manager.ShopRefreshs.TryGetValue((int)shopId, out shopRefresh))
                {
                    if (GetRefhcountevyday(shopConfig) < 0)
                    {
                        remainCount.text = "";
                    }
                    else
                    {
                        int remainRefresh = Mathf.Max(0, GetRefhcountevyday(shopConfig) - ShopInfo.ManualRefreshTimes);
                        int max = GetRefhcountevyday(shopConfig);
                        int currentCount = ShopInfo.ManualRefreshTimes;
                        int surplus = max - currentCount;
                        remainCount.text = string.Format(strLib[1247], (surplus + "/" + GetRefhcountevyday(shopConfig)).ColoredByUse(surplus > 0 ? ByUseColor.Sufficient : ByUseColor.Insufficient));
                    }
                    int count = Mathf.Clamp(ShopInfo.ManualRefreshTimes, 0, shopRefresh.Count - 1);
                    ShopRefreshSpend refreshSpend = shopRefresh[count];
                    refreshConsumeBar.SetCfgInfo(refreshSpend.spend);
                }
            }
            switch (shopConfig.autorefresh)
            {
                case 0://0不自动刷新
                    break;
                case 1:// 1可自动刷新，每日刷新，使用统一时间刷新
                    countDownPlayer_CountDownPlayerCtrl.SetRefreshEveryDay(GameDocument.Instance.GameConfig.resettime);
                    break;
                case 2://2自动刷新, 固定时间间隔刷新
                case 3://3每月一号刷新（一天的统一刷新时间）
                    countDownPlayer_CountDownPlayerCtrl.SetEndTime(ShopInfo.NextRefreshTime);
                    break;
            }
            ShopLvl.gameObject.SetActive(shopConfig.lvlrange.Count > 0);
            int playerLvl = GameDocument.Instance.PlayerManager.PlayerLv;
            int index = shopConfig.lvlrange.FindIndexEx((it) => (playerLvl >= it[0]) && (playerLvl <= it[1]));
            if (index >= 0)
            {
                int lvl = index + 1;
                LvlRange.text = string.Format(GameDocument.Instance.StrLib[1766], shopConfig.lvlrange[index][0], shopConfig.lvlrange[index][1]);
                ShopLvl.text = string.Format(GameDocument.Instance.StrLib[1765], lvl);
            }
            if (shopConfig.lvlrange.Count == 0 && shopConfig.tip > 0)
            {
                Tip.gameObject.SetActive(true);
                Tip.text = GameDocument.Instance.StrLib[shopConfig.tip];
            }
            else
            {
                Tip.gameObject.SetActive(false);
            }
        }

        //public void OnUpdate()
        //{
        //    if (Input.GetKeyDown(KeyCode.A))
        //    {//测试每天重置机制
        //        var dateTime = new DateTime(CommonTools.ServerTime.Year, CommonTools.ServerTime.Month, CommonTools.ServerTime.Day).AddHours(GameDocument.Instance.GameConfig.resettime - 1).AddMinutes(59).AddSeconds(50) - CommonTools.BaseTime;
        //        CommonTools.DoResetNowTime((long)dateTime.TotalMilliseconds);
        //        countDownPlayer_CountDownPlayerCtrl.SetRefreshEveryDay(GameDocument.Instance.GameConfig.resettime);
        //    }
        //}
    }
    public class CrossArenaShopInfo : ShopigInfo
    {
        public override int discount
        {
            get
            {
                int lvl = GameDocument.Instance.ContestArenaManager.LvGrade;
                var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(lvl);
                int discount = (int)ShopManager.DiscountRate;
                if (cfg == null)
                {

                }
                else
                {
                    var list = cfg.goodsdiscount.FirstOrDefault(s => s[0] == discounttype);
                    if (list == null)
                    {
                    }
                    else
                    {
                        discount = (int)(list[1] / PropertyUtil.PROPERTY_PERSENT_RATE);
                    }
                }
                return discount;
            }
        }
        public CrossArenaShopInfo() : base()
        {

        }
        public CrossArenaShopInfo(ShopSell config, int alreadBuyTimes = 0) : base(config, alreadBuyTimes)
        {
            temp = new List<int>(cfgPrice) { };
            originalPrice = new List<int>(cfgPrice) { };
        }
        public override List<int> price
        {
            get
            {
                temp[2] = (int)(cfgPrice[2] * (discount / PropertyUtil.PROPERTY_PERSENT_RATE1));
                return temp;
            }
        }
        public List<int> temp = new List<int>();

    }
    public class ShopigInfo
    {
        public int shopId { get; set; }

        public List<int> cfgPrice { get; set; }
        public virtual List<int> price { get => cfgPrice; }

        public List<int> originalPrice { get; set; }

        public string name { get; set; }

        public string shopingIcon { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public int residueCount { get; set; }

        public int Id { get; set; }

        public int rarity { get; set; }
        /// <summary>
        /// 一个商品里包含的物品数量
        /// </summary>
        public int itemCount { get; set; }
        /// <summary>
        /// 购买限制
        /// </summary>
        public int buyLimit { get; set; }

        public RewardTypeEnum goodsType { get; set; }

        public int itemId { get; set; }
        public int unlockCondition { get; set; }
        public string lockTip { get; set; }
        public int discounttype { get; set; }
        /// <summary>
        /// 相对于cfgprice的折扣
        /// </summary>
        public virtual int discount { get => 100; }

        public ShopigInfo()
        {

        }
        public ShopigInfo(ShopSell config, int alreadBuyTimes = 0)
        {
            shopId = config.shopid;
            cfgPrice = config.price;
            originalPrice = config.originalprice;
            name = GameDocument.Instance.StrLib[config.name];
            residueCount = config.buylimit - alreadBuyTimes;
            goodsType = (RewardTypeEnum)config.cargo[0];
            itemId = config.cargo[1];
            itemCount = config.cargo[2];
            Id = config.id;
            rarity = config.rarity;
            buyLimit = config.buylimit;
            unlockCondition = config.unlockcondtion;
            if (config.locktip.Count > 2)
            { //
                lockTip = string.Format(GameDocument.Instance.StrLib[config.locktip[0]], GameDocument.Instance.StrLib[config.locktip[2]]);
            }
            else
            {
                lockTip = config.locktip.Count > 1 ? string.Format(GameDocument.Instance.StrLib[config.locktip[0]], config.locktip[1]) : string.Empty;
            }
            discounttype = config.discounttype;
        }
        public static ShopigInfo CreateShopInfoFactory(ShopSell config, GoodsInfo goodsInfo = null)
        {
            switch ((ShopTypeEnum)config.shopid)
            {
                case ShopTypeEnum.SteCrossArenaVip:
                    return new CrossArenaShopInfo(config, goodsInfo.AlreadBuyTimes);
                default:
                    return new ShopigInfo(config, goodsInfo?.AlreadBuyTimes ?? 0);
            }
        }
    }


}
