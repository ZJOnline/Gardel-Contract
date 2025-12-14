using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using static GPPlatform.AntiAddictController;
using RetCode = GPPlatform.AntiAddictController.RetCode;
using System.Linq;
using GPCommon;
using GameClass.UI;

namespace ETHotfix
{
    public class RechargeController : UIControllerBase, IRevertableUI
    {
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;
        [UIFieldInit("Btn_Restore")]
        public UnityEngine.UI.Image Btn_Restore_Image;
        [UIFieldInit("Btn_Restore")]
        public ButtonEx Btn_Restore_ButtonEx;
        [UIFieldInit("RechargeRebateNode")]
        public UnityEngine.UI.Image RechargeRebateNode_Image;
        [UIFieldInit("RechargeRebateNode")]
        public UnityEngine.UI.VerticalLayoutGroup RechargeRebateNode_VerticalLayoutGroup;
        [UIFieldInit("RechargeRebateNode")]
        public UnityEngine.UI.ContentSizeFitter RechargeRebateNode_ContentSizeFitter;
        [UIFieldInit("RechargeRebateText")]
        public GameClass.UI.LinkImageText RechargeRebateText;


        protected override void OnAwake()
        {
            Btn_Restore_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.RechargeManager.Restore();
            });
        }
        private GPCommon.Timer timer;
        protected override void OnShow()
        {
            GameDocument.Instance.RechargeManager.OnRechargeUpdate += RechargeManager_OnRechargeUpdate;
            GameDocument.Instance.LuckRichManManager.OnUpdateRichManInfo += LuckRichManManager_OnRechargeUpdate;
            GameDocument.Instance.PlayerManager.RechargeWatch(1, "充值", 1);
            RechargeManager_OnRechargeUpdate();
            timer.TryKill();
            RechargeRebateNode_Image.gameObject.SetActive(GameDocument.Instance.ActivityManager.RechargeRebateActivity != null);
            if (GameDocument.Instance.ActivityManager.RechargeRebateActivity != null)
            {
                if (GameDocument.Instance.ActivityManager.RechargeRebateActivity.GetStateRelativeTimeSpan().TotalSeconds > 0)
                {
                    RechargeRebateNode_Image.gameObject.SetActive(true);
                    var startime = GameDocument.Instance.ActivityManager.RechargeRebateActivity.ActivityTime.start;
                    var endtime = GameDocument.Instance.ActivityManager.RechargeRebateActivity.ActivityTime.end;
                    var tips = string.Format(GameDocument.Instance.StrLib[4046], $"{startime.Month},{startime.Day}", $"{endtime.Month},{endtime.Day}", $"{GameDocument.Instance.ActivityManager.RechargeRebateActivity.RebateRate}");
                    RechargeRebateText.text = tips;

                    timer = GPCommon.Timer.DelayAction((float)GameDocument.Instance.ActivityManager.RechargeRebateActivity.GetStateRelativeTimeSpan().TotalSeconds, () =>
                     {
                         RechargeRebateNode_Image.gameObject.SetActive(false);
                     });
                }
            }
        }

        private void LuckRichManManager_OnRechargeUpdate(SC_UpdateRichManInfo obj)
        {
            RechargeManager_OnRechargeUpdate();
        }

        private void RechargeManager_OnRechargeUpdate()
        {
            var configs = GameDocument.Instance.RechargeManager.RechargeClientInfos.Where(s => s.rechargeType == 0 || s.rechargeType == 1 && CommonTools.ServerTime >= s.beginTime && CommonTools.ServerTime <= s.endTime).ToList();
            configs = configs.OrderByDescending(s => s.rechargeType * 10000 + 1000.0 / s.NumberOfDiamonds).ToList();
            ScrollView_LoopListView.UpdateList<RechargeClientInfo, RechargeViewItem>(this, configs, (item) =>
            {
                item.Clickaction = ClickPayRechargeViewItem;
            });
        }
        public void ClickPayRechargeViewItem(RechargeClientInfo recharge)
        {
             GameDocument.Instance.RechargeManager.Purchase(recharge);
        }

        protected override void OnHide()
        {
            timer.TryKill();
            GameDocument.Instance.RechargeManager.OnRechargeUpdate -= RechargeManager_OnRechargeUpdate;
            GameDocument.Instance.LuckRichManManager.OnUpdateRichManInfo -= LuckRichManManager_OnRechargeUpdate;
        }

        public void RevertUI()
        {
            RechargeManager_OnRechargeUpdate();
        }
    }
}
