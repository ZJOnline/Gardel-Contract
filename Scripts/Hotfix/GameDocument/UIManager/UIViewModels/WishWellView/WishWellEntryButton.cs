using ETModel;
using Excel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WishWellEntryButton : UIControllerBase
    {
        [UIFieldInit("NoWishNode")]
        public GameObject NoWishNode;
        [UIFieldInit("HasWishNode")]
        public GameObject HasWishNode;
        [UIFieldInit("WishIcon")]
        public Image WishIcon;
        [UIFieldInit("TipText")]
        public Text TipText;
        [UIFieldInit("Root")]
        public GameObject Root;
        [UIFieldInit("ClickBtn")]
        public Button ClickBtn;
        [UIFieldInit("point")]
        public GameObject point;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Text_simple")]
        public GameClass.UI.LocalizationText Text_simple_LocalizationText;
        [UIFieldInit("Text_simple")]
        public UnityEngine.UI.Outline Text_simple_Outline;
        [UIFieldInit("Text_simple")]
        public UnityEngine.UI.ContentSizeFitter Text_simple_ContentSizeFitter;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text_LocalizationText;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Outline Text_Outline;
        [UIFieldInit("Text")]
        public UnityEngine.UI.ContentSizeFitter Text_ContentSizeFitter;

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<WishWellView>());
            CommItem.OnClick += () => GameDocument.Instance.UIManager.ShowUI<WishWellView>();
        }

        protected override void OnShow()
        {
            UpdateUI();
        }

        WishData targetWish = null;
        public void UpdateUI()
        {
            targetWish = null;

            var activity = GameDocument.Instance.ActivityManager.WishWellActivity;
            if (activity == null)
            {
                gameObject.SetActiveEx(false);
                return;
            }

            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(Proto.EnumFunction.WishingWell))
            {
                gameObject.SetActiveEx(false);
                return;
            }

            if (activity.NeedPopBanner)
            {
                PlayerPrefsTool.WishBannerUI_PopTime.SetValue(CommonTools.DateTimeToTimestamp(DateTime.Now).ToString());
                GameDocument.Instance.UIManager.ShowWindowWithSequence<WishWellBanner>();
            }
            gameObject.SetActiveEx(true);

            point.SetActiveEx(activity.HasWishCanOption());

            targetWish = activity.GetTargetWish();

            if (targetWish == null)
            {
                var list = GameDocument.Instance.ExcelLoader.GetExcelData<WishWellConfig>().ToList();
                targetWish = activity.GetWishDataByDay(list[list.Count - 1].claimday);
            }


            NoWishNode.SetActiveEx(targetWish.CurrentSelectView == null);
            HasWishNode.SetActiveEx(targetWish.CurrentSelectView != null);
            if (targetWish.CurrentSelectView != null)
            {
                WishIcon.SetSprite(targetWish.CurrentSelectView.Icon);
                if (CommonTools.ServerTime < targetWish.BeginClaimTime)
                {
                    TipText.text = string.Format(GameDocument.Instance.StrLib[3469], (targetWish.BeginClaimTime - CommonTools.ServerTime).ToAutoDayOrHMS());
                    Text_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3469], (targetWish.BeginClaimTime - CommonTools.ServerTime).ToAutoDayOrHMS()+Environment.NewLine);
                    //这时候是许过愿，但是没到领取时间
                    Root.SetActive(true);
                    CommItem.gameObject.SetActive(false);
                    CommItem.SetInfo(targetWish.CurrentSelectView);
                    //CommItem.IsShowNumber = true;
                    //CommItem.SetNumber(targetWish.CurrentSelectView.Num);
                    Text_simple_LocalizationText.text = GameDocument.Instance.StrLib[1006 + targetWish.TargetDay];
                    //---------//
                }
                else
                {
                    TipText.text = GameDocument.Instance.StrLib[2607];
                    if (activity.HasWishCanOption())
                    {
                        Text_LocalizationText.text = GameDocument.Instance.StrLib[2607];
                    }
                    else
                    {
                        //全部都领取完了
                        Text_LocalizationText.text = GameDocument.Instance.StrLib[3460];
                    }
                    //这时候是许过愿，可领取
                    Root.SetActive(true);
                    CommItem.gameObject.SetActive(false);
                    //---------//
                }

            }
            else
            {
                Root.SetActive(true);
                CommItem.gameObject.SetActive(false);
                WishIcon.SetSprite(UISpriteLoader.UIBase._wenhao);
                if (CommonTools.ServerTime < targetWish.OpenWishTime)
                {
                    TipText.text = string.Format(GameDocument.Instance.StrLib[3468], (targetWish.OpenWishTime - CommonTools.ServerTime).ToAutoDayOrHMS());
                    Text_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3468], (targetWish.OpenWishTime - CommonTools.ServerTime).ToAutoDayOrHMS()); //GameDocument.Instance.StrLib[3460];
                }
                else
                {
                    TipText.text = GameDocument.Instance.StrLib[3471];
                    Text_LocalizationText.text = GameDocument.Instance.StrLib[3460];
                }
            }
        }
    }
}
