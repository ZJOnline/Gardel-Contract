using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("TimeLimitGiftView", EnumUIType.Window)]
    public partial class TimeLimitGiftView : UIViewModelBase
    {
        private GPCommon.Timer timer;

        private TimeLimitGiftInfo dataInfo;
        private List<int> costList;
        protected override void OnAwake()
        {
            Btn_Close1.onClick.Add(() => { Hide(); });
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                if (costList != null && ResUtil.TryUseResNotShowTip(costList))
                {
                    GameDocument.Instance.TimeLimitGiftManager.BuyTimeLimitGift(dataInfo.ConfigItem.id, () => { Hide(); });
                }
            });
        }

        protected override void OnShow()
        {
        
        }

        private void clickItem(TimeLimitGiftInfo info)
        {
            SetData(info);
        }

        public void SetData(TimeLimitGiftInfo info)
        {
            if (info != null && info.ConfigItem != null)
            {
                dataInfo = info;
                Title.text = GameDocument.Instance.StrLib[info.ConfigItem.name];
                DescText.text = GameDocument.Instance.StrLib[info.ConfigItem.desc];
                costList = info.ConfigItem.price;
                var cost = new RewardView(info.ConfigItem.price);
                CostImage_Image.SetSprite(cost.Icon);
                PriceValue_Text.text = cost.Num.ToString();
                var discount = new RewardView(info.ConfigItem.discount);
                DiscountValue.text = discount.Num.ToString();
                percentage_Text.text = $"{info.ConfigItem.rate}%";
                var span = info.endTime - CommonTools.ServerTime;
                timer.TryKill();
                if (span.TotalSeconds > 0)
                {
                    ShowTime();
                    timer = GPCommon.Timer.Repeat((float)span.TotalSeconds, 1f, ShowTime);

                }
                var reward = GameDocument.Instance.TimeLimitGiftManager.GetRewardsByRewardId(info.ConfigItem.reward);
                GirdImg_UIControlPool.UpdateList<RewardView, CommItem>(reward);

                TitleScrollView.gameObject.SetActive(GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos.Count > 1);
                if (GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos.Count>1)
                {
                     LimitTextNode.gameObject.transform.localPosition = new Vector3(LimitTextNode.gameObject.transform.localPosition.x, 242.4f, 0);
                    var infos = GameDocument.Instance.TimeLimitGiftManager.timeLimitGiftInfos;
                    TitleNode_UIControlPool.UpdateList<TimeLimitGiftInfo, TimeLimitGiftBtn>(infos, (item) =>
                    {
                        item.ClickAction = clickItem;
                        item.Select(info);
                    });
                }
                else
                {
                    LimitTextNode.gameObject.transform.localPosition = new Vector3(LimitTextNode.gameObject.transform.localPosition.x,200f, 0);

                }

            }
        }

        private void ShowTime()
        {
            if (dataInfo != null)
            {
                var timespace = dataInfo.endTime - CommonTools.ServerTime;
                if (Time_LocalizationText != null)
                {
                    Day.text = timespace.Days.ToString();
                    Time_LocalizationText.text = $"{timespace.Hours:00}:{timespace.Minutes:00}:{timespace.Seconds:00}";
                }
            }
        }

        protected override void OnHide()
        {
            timer.TryKill();
            GameDocument.Instance.TimeLimitGiftManager.ShowOverEvent();
        }
    }
}
