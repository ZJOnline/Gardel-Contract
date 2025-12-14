using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class RechargeRebateActivityControll : UIControllerBase
    {
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.Text RemainTimeCounter_Text;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.ContentSizeFitter RemainTimeCounter_ContentSizeFitter;
        [UIFieldInit("RemainTimeCounter")]
        public ETHotfix.RemainTimeCounter RemainTimeCounter_RemainTimeCounter;
        [UIFieldInit("RechargeBtn")]
        public UnityEngine.UI.Image RechargeBtn_Image;
        [UIFieldInit("RechargeBtn")]
        public UnityEngine.UI.Button RechargeBtn_Button;
        [UIFieldInit("additional")]
        public GameClass.UI.LocalizationText additional;

        protected override void OnAwake()
        {
            RechargeBtn_Button.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.Recharge);
            });
        }

        protected override void OnShow()
        {
            if (GameDocument.Instance.ActivityManager.RechargeRebateActivity != null)
            {
                var timeSpan = GameDocument.Instance.ActivityManager.RechargeRebateActivity.GetStateRelativeTimeSpan();
                RemainTimeCounter_RemainTimeCounter.StartCount(timeSpan);
                additional.text = string.Format(GameDocument.Instance.StrLib[4043], $"{GameDocument.Instance.ActivityManager.RechargeRebateActivity.RebateRate}%");
            }
        }
    }
}
