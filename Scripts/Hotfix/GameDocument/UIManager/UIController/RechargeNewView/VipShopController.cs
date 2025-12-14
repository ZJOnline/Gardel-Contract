using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using SuperScrollView;

namespace ETHotfix
{
    public class VipShopController : UIControllerBase
    {
        const ShopTypeEnum CurShopId = ShopTypeEnum.SteVipShop;

        [UIFieldInit("shopCenterScroll")]
        public SuperScrollView.LoopListView shopCenterScroll_LoopListView;
        [UIFieldInit("shopCenterScroll")]
        public UnityEngine.UI.ScrollRect shopCenterScroll_ScrollRect;
        [UIFieldInit("shopCenterScroll")]
        public SimpleRaycast shopCenterScroll_SimpleRaycast;
        [UIFieldInit("autoRefresh")]
        public UnityEngine.GameObject autoRefresh;
        [UIFieldInit("handleRefresh")]
        public UnityEngine.GameObject handleRefresh;
        [UIFieldInit("countDownPlayer")]
        public GameClass.UI.LocalizationText countDownPlayer_LocalizationText;
        [UIFieldInit("countDownPlayer")]
        public ETHotfix.CountDownPlayerCtrl countDownPlayer_CountDownPlayerCtrl;
        [UIFieldInit("countDownPlayer")]
        public UnityEngine.UI.ContentSizeFitter countDownPlayer_ContentSizeFitter;
        [UIFieldInit("leftBtn")]
        public CImage leftBtn_Image;
        [UIFieldInit("leftBtn")]
        public ButtonEx leftBtn_ButtonEx;
        [UIFieldInit("leftBtn")]
        public DG.Tweening.DOTweenAnimation leftBtn_DOTweenAnimation;
        [UIFieldInit("rightBtn")]
        public CImage rightBtn_Image;
        [UIFieldInit("rightBtn")]
        public ButtonEx rightBtn_ButtonEx;
        [UIFieldInit("rightBtn")]
        public DG.Tweening.DOTweenAnimation rightBtn_DOTweenAnimation;
        [UIFieldInit("refreshConsumeBar")]
        public ETHotfix.ConsumeBar refreshConsumeBar_ConsumeBar;
        [UIFieldInit("refreshConsumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup refreshConsumeBar_HorizontalLayoutGroup;
        [UIFieldInit("refreshConsumeBar")]
        public UnityEngine.UI.ContentSizeFitter refreshConsumeBar_ContentSizeFitter;
        [UIFieldInit("refreshConsumeBar")]
        public SimpleRaycast refreshConsumeBar_SimpleRaycast;
        [UIFieldInit("CDButtonControl")]
        public CImage CDButtonControl_Image;
        [UIFieldInit("CDButtonControl")]
        public ButtonEx CDButtonControl_ButtonEx;
        [UIFieldInit("CDButtonControl")]
        public ETHotfix.CDButtonControl CDButtonControl_CDButtonControl;
        [UIFieldInit("remainCount")]
        public GameClass.UI.LocalizationText remainCount;





        List<ShopigInfo> petShop;
        List<ShopigInfo> emptyPetShop = new List<ShopigInfo>();
        private StrLib strLib;
        private ShopManager manager;
        LoopListViewHelper.LoopListOption listOption;
        protected override void OnAwake()
        {
            shopCenterScroll_LoopListView.gameObject.SetActive(false);
            manager = GameDocument.Instance.ShopManager;
            strLib = GameDocument.Instance.StrLib;
            leftBtn_ButtonEx.onClick.Add(() =>
            {
                listOption.RollToLastPage();
            });
            rightBtn_ButtonEx.onClick.Add(() =>
            {
                listOption.RollToNextPage();
            });
            CDButtonControl_ButtonEx.onClick.Add(() =>
            {
                manager.TryReqRefreshShop(CurShopId);
            });
            leftBtn_ButtonEx.gameObject.SetActive(false);
            rightBtn_ButtonEx.gameObject.SetActive(false);
            shopCenterScroll_LoopListView.mOnSnapNearestChanged += OnSnapNearestChanged;
        }

        protected override void OnShow()
        {
            manager.RefreshShop += LoadShopingData;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            Init();
        }
        void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
        {
            SetLeftAndRightBtn();
        }
        public void SetLeftAndRightBtn()
        {
            int curNearestItemIndex = shopCenterScroll_LoopListView.CurSnapNearestItemIndex;
            leftBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex >= 1);
            rightBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex + 1 < shopCenterScroll_LoopListView.ItemTotalCount);
        }
        private void PlayerManager_OnVipLevelUpdate()
        {
           // SetRefreshInfo();
        }
        private void LoadShopingData(ShopTypeEnum sId)
        {
            if (CurShopId != (ShopTypeEnum)sId)
                return;
            petShop = manager.ShopDataInfoDic[CurShopId];
            rightBtn_ButtonEx.gameObject.SetActive(petShop.Count > shopCenterScroll_ScrollRect.content.GetChild(0).childCount);
            shopCenterScroll_LoopListView.SetSnapTargetItemIndex(0);
            UpdateView();
        }
        protected override void OnHide()
        {
            manager.RefreshShop -= LoadShopingData;
            GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
        }

        public ShopInfo ShopInfo
        {
            get
            {
                if (manager.ShopInfoDic.ContainsKey(CurShopId))
                {
                    return manager.ShopInfoDic[CurShopId];
                }
                return null;
            }
        }
        private ShopConfig shopConfig;
        private void Init() 
        {
            shopConfig = manager.GetShopConfig((int)CurShopId);

            petShop = emptyPetShop;

            if (ShopInfo != null && shopCenterScroll_LoopListView.IsInited)
            {
                UpdateView();
                shopCenterScroll_LoopListView.ResetListView();
            }
            leftBtn_ButtonEx.gameObject.SetActive(false);
            manager.TryReqShopInit(CurShopId);
        }

        public void UpdateView()
        {
            shopCenterScroll_LoopListView.gameObject.SetActive(true);
            listOption = shopCenterScroll_LoopListView.UpdateList<ShopigInfo, ShopingItem>(this, petShop, (shopingItem) =>
            {
                shopingItem.shopingItemAction = BuyShop;
            });
            listOption.SetPageMode();
            SetRefreshInfo();
        }

        public void SetRefreshInfo()
        {
            handleRefresh.SetActive(shopConfig.manualrefresh == 1);//手动刷新
            autoRefresh.gameObject.SetActive(shopConfig.autorefresh > 0);//自动刷新
            if (shopConfig.manualrefresh == 1)
            {
                List<ShopRefreshSpend> shopRefresh = null;
                if (manager.ShopRefreshs.TryGetValue((int)CurShopId, out shopRefresh))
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
                    refreshConsumeBar_ConsumeBar.SetCfgInfo(refreshSpend.spend);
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

        }
        public int GetRefhcountevyday(ShopConfig shopConfig)
        {
            if (shopConfig.id == (int)ShopTypeEnum.SteBlackMarket)
            {
                return GameDocument.Instance.PlayerManager.VipAddition.boutiquemanualrefreshlimit;
            }
            return shopConfig.refhcountevyday;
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
                buyShopingItem.InvokeByShop(item.ShopigInfo, CurShopId, null, item.ShopigInfo.lockTip);
                return;
            }
            if ((item.ShopigInfo.buyLimit > 0) && (item.ShopigInfo.residueCount <= 0))
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3036]);
                return;
            }
            buyShopingItem.InvokeByShop(item.ShopigInfo, CurShopId);
        }
    }
}
