using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using GameClass.UI;

namespace ETHotfix
{
    public class ActivityIconItem : UIControllerBase
    {
        [UIFieldInit("ActivityIconItem")]
        LayoutElement layoutElement;
        [UIFieldInit("ActivityIconItem")]
        LayoutGroup layoutGroup;
        [UIFieldInit("button")]
        private ButtonEx button;
        [UIFieldInit("buttonText")]
        private Text buttonText;
        [UIFieldInit("Icon")]
        private LocalizationImage Icon;
        [UIFieldInit("tip")]
        private Text tip;
        ICumulativeOnlineActivity onlineActivity;
        Activity activity;
        public System.Action SizeChange;
        string icon;
        protected override void OnAwake()
        {
            button.onClick.Add(OnButton);
        }

        private void OnButton()
        {
            TargetManager.GoToView(TargetView.BuyGrowthFund);
        }
        protected override void OnShow()
        {
            if (onlineActivity != null)
            {
                onlineActivity.TimeUpdateActicon += OnUpdate;
            }
        }
        protected override void OnHide()
        {
            if (onlineActivity != null)
            {
                onlineActivity.TimeUpdateActicon -= OnUpdate;
            }
        }

        private float GetHeight()
        {
            return layoutGroup.padding.top + layoutGroup.padding.bottom + Icon.sprite.rect.height;
        }

        public void SetData(Activity info)
        {
            activity = info;
            if (onlineActivity != null)
            {
                onlineActivity.TimeUpdateActicon -= OnUpdate;
            }

            onlineActivity = null;
            if (Icon.sprite == null || icon != info.Icon)//相同的图片不再次设置
            {
                //if (info.UsLocalImg)
                //{
                //    Icon.SetSprite(info.Icon);
                //    if (layoutGroup != null)
                //    {
                //        if (layoutGroup != null)
                //        {
                //            if (layoutElement.minHeight < Icon.sprite.rect.height)
                //                (gameObject.transform as RectTransform).SetRectTransHeightSize(GetHeight());
                //            SizeChange?.Invoke();
                //        }
                //    }
                //}
                //else
                //{
                Icon.SetSpriteNameWithURL(info.Icon, () =>
                {
                    if (layoutGroup != null)
                    {
                        if (layoutElement.minHeight < Icon.sprite.rect.height)
                            (gameObject.transform as RectTransform).SetRectTransHeightSize(GetHeight());
                        SizeChange?.Invoke();
                    }
                }, (s) =>
                {
                    return activity.Icon == s;
                });
                //}
            }
            else
            {
                if (layoutGroup != null)
                {
                    if (layoutElement.minHeight < Icon.sprite.rect.height)
                        (gameObject.transform as RectTransform).SetRectTransHeightSize(GetHeight());
                }
                SizeChange?.Invoke();
            }
            button.gameObject.SetActive(false);
            tip.gameObject.SetActive(false);
            if (info is IPreconditionsByActivity preconditionActivity)
            {
                UpdateBtn(preconditionActivity);
            }
            //if (info is ICumulativeOnlineActivity onlineActivityData)
            //{
            //    this.onlineActivity = onlineActivityData;
            //    tip.gameObject.SetActive(true);
            //    tip.text = onlineActivityData.Tip;
            //    onlineActivityData.TimeUpdateActicon += OnUpdate;
            //}

            icon = info.Icon;
        }
        public void UpdateBtn(IPreconditionsByActivity preconditionActivity)
        {
            button.gameObject.SetActive(!preconditionActivity.IsContent);
            buttonText.text = preconditionActivity.Parameter[0];
        }

        public void OnUpdate()
        {
            //if (onlineActivity != null)
            //{
            //    tip.gameObject.SetActive(true);
            //    tip.text = onlineActivity.Tip;
            //}
        }
    }
}