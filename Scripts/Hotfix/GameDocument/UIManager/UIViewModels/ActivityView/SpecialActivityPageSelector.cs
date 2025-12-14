using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class SpecialActivityPageSelector : UIControllerBase
    {
        /// <summary>
        /// 超值礼包
        /// </summary>
        private const string PremiumGiftActivityView = "PremiumGiftActivityView";
        /// <summary>
        /// 限购礼包
        /// </summary>
        private const string ActivityLimitGiftView = "ActivityLimitGiftView";
        public const string GrowthFundView = "GrowthFundView";
        Dictionary<string, UIControllerBase> activitys = new Dictionary<string, UIControllerBase>();
        protected override void OnAwake()
        {
        }
        void HideAllActivitys()
        {
            foreach (var page in activitys)
                page.Value.Hide();
        }
        protected override void OnShow()
        {
            //HideAllActivitys();
        }
        public void SetPageActivity(IShowActivity activity)
        {
            //Debug.Log("SetPageActivity" + activity.PageNodeName);
            HideAllActivitys();
            UIControllerBase controller = null;
            if (!activitys.ContainsKey(activity.PageNodeName))
            {
                //if (activity.PageNodeName == AssetList.ActivityNoviceCreditView)
                //{
                //    controller = CreateChildController<ActivityNoviceCreditView>(activity.PageNodeName, gameObject.transform);
                //}
                //else 
                if (activity.PageNodeName == PremiumGiftActivityView)
                {
                    ActivityGiftView createChildController = CreateChildController<ActivityGiftView>(activity.PageNodeName, gameObject.transform);
                    createChildController.type = 1;
                    controller = createChildController;
                }
                else if (activity.PageNodeName == ActivityLimitGiftView)
                {
                    ActivityGiftView createChildController = CreateChildController<ActivityGiftView>(activity.PageNodeName, gameObject.transform);
                    createChildController.type = 2;
                    controller = createChildController;
                }
                else if (activity.PageNodeName == AssetList.AlienRequestPage)
                {
                    controller = CreateChildController<AlienRequestPage>(activity.PageNodeName, gameObject.transform);
                    ((AlienRequestPage)controller).SetInfo((AlienRequestActivity)activity);
                }
                else if (activity.PageNodeName == AssetList.BossBattlePage)
                {
                    controller = CreateChildController<BossBattlePage>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ScratchFunPage)
                {
                    controller = CreateChildController<ScratchFunPage>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.LimitInstancePage)
                {
                    controller = CreateChildController<LimitInstancePage>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.RankActivityPage)
                {
                    controller = CreateChildController<RankActivityPage>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == GrowthFundView)
                {
                    controller = CreateChildController<ActivityCommTemplate>(AssetList.ActivityCommTemplate, gameObject.transform);
                    ((ActivityCommTemplate)controller).SetInfo(GameDocument.Instance.ActivityManager.GrowthFundActivity);
                }
                else if (activity.PageNodeName == AssetList.SevenDaySignIn)
                {
                    controller = CreateChildController<SevenDaySignInView>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ActivityBuyItemTemplate)
                {
                    controller = CreateChildController<ActivityCommTemplate>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ActivityCommTemplate)
                {
                    controller = CreateChildController<ActivityCommTemplate>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ActivityCumulativeRechargeView)
                {
                    controller = CreateChildController<CumulativeRechargeView>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ActivitySimpleExchangeView)
                {
                    controller = CreateChildController<ActivitySimpleExchangeView>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ActivityCumuSignIn)
                {
                    controller = CreateChildController<ActivityCumuSignIn>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.AdsActivityControll)
                {
                    controller = CreateChildController<AdsActivityControll>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.DailyRechargeActivityPage)
                {
                    controller = CreateChildController<DailyRechargeActivityPage>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.ZeroBuyActivityControll)
                {
                    controller = CreateChildController<ZeroBuyActivityControll>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.RechargeRebateActivityControll)
                {
                    controller = CreateChildController<RechargeRebateActivityControll>(activity.PageNodeName, gameObject.transform);
                }
                else if (activity.PageNodeName == AssetList.LimitedTimeDiscountStorePage)
                {
                    controller = CreateChildController<LimitedTimeDiscountStorePage>(activity.PageNodeName, gameObject.transform);
                }
                else if(activity.PageNodeName == AssetList.ActivityItemCard)
                {
                    controller = CreateChildController<ActivityItemCard>(activity.PageNodeName, gameObject.transform);
                }
                activitys.Add(activity.PageNodeName, controller);
            }
            var pageController = activitys[activity.PageNodeName];
            if (pageController is RankActivityPage rankPage) rankPage.SetActivity(activity as RankActivity);
            if (activity.PageNodeName == AssetList.ActivityBuyItemTemplate)
            {
                ((ActivityCommTemplate)pageController).SetInfo((GeneralActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.ActivityCommTemplate)
            {
                ((ActivityCommTemplate)pageController).SetInfo((GeneralActivity)activity);
            }
            else if (activity.PageNodeName == GrowthFundView)
            {
                ((ActivityCommTemplate)pageController).SetInfo((GrowthFundActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.ActivityCumulativeRechargeView)
            {
                ((CumulativeRechargeView)pageController).SetInfo((GeneralActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.ActivitySimpleExchangeView)
            {
                ((ActivitySimpleExchangeView)pageController).SetInfo((GeneralActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.AlienRequestPage)
            {
                ((AlienRequestPage)pageController).SetInfo((AlienRequestActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.LimitedTimeDiscountStorePage)
            {
                ((LimitedTimeDiscountStorePage)pageController).SetInfo((LimitedTimeDiscountStoreActivity)activity);
            }
            else if (activity.PageNodeName == AssetList.ActivityItemCard)
            {
                ((ActivityItemCard)pageController).SetInfo((GeneralActivity)activity);
            }
            pageController.Show();
        }
    }
}
