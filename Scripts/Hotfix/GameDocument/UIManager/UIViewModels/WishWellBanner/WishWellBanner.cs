using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

using GPCommon;
using Excel;

namespace ETHotfix
{
    [UIViewModel("WishWellBanner", EnumUIType.Window)]
    public partial class WishWellBanner : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);
            Btn_Enter_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<WishWellView>();
                Hide();
            });

            //PlayerPrefsTool.WishBannerUI_PopTime.SetValue(CommonTools.DateTimeToTimestamp(DateTime.Now).ToString());

            UpdateUI();
        }

        private void UpdateUI()
        {
            var activity = GameDocument.Instance.ActivityManager.WishWellActivity;
            if (activity == null) return;

            var timeData = activity.ActivityTime;
            var startTime = timeData.start;
            var endTime = timeData.end;

            ActivityTime.text = string.Format(GameDocument.Instance.StrLib[3459], startTime.Month, startTime.Day, endTime.Month, endTime.Day);
            var list = GameDocument.Instance.ExcelLoader.GetExcelData<WishWellConfig>().ToList();
            var indexlist = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_GameConfig>()["id"][1].wishbannerin;
            var day2Rewards = activity.GetWishDataByDay(list[indexlist[0]].claimday).WishOptions;
            for (int i = 0; i < day2CommList.Count; i++)
            {
                var itemUI = day2CommList[i];
                var rewardData = day2Rewards.Count > i ? day2Rewards[i] : null;

                if (rewardData == null) itemUI.gameObject.SetActiveEx(false);
                else
                {
                    itemUI.gameObject.SetActiveEx(true);
                    itemUI.SetData(rewardData);
                }
            }

            var day3Rewards = activity.GetWishDataByDay(list[indexlist[1]].claimday).WishOptions;
            for (int i = 0; i < day3CommList.Count; i++)
            {
                var itemUI = day3CommList[i];
                var rewardData = day3Rewards.Count > i ? day3Rewards[i] : null;

                if (rewardData == null) itemUI.gameObject.SetActiveEx(false);
                else
                {
                    itemUI.gameObject.SetActiveEx(true);
                    itemUI.SetData(rewardData);
                }
            }
        }
    }
}
