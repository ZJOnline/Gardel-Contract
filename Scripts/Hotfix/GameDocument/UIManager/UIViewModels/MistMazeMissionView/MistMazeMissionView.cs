using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MistMazeMissionView", EnumUIType.Window)]
    public partial class MistMazeMissionView : UIViewModelBase,IUIUpdator
    {
        private MissionLoader missionLoader;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });
        }


        protected override void OnShow()
        {

        }

        public void SetData(MissionLoader loader)
        {
            missionLoader = loader;
            missionLoader.OnDataUpdated += DataUpdated;

            missionLoader.Sort();

            ScrollRect_LoopListView.UpdateList<DailyMissionInfo, MistMazeMissionViewItem>(this, missionLoader.dailyMissionInfos, (uiItem) =>
            {
                uiItem.action = OnClickMissionItem;
            });
            
        }

        private void DataUpdated()
        {
            if (missionLoader!=null)
            {
                missionLoader.OnDataUpdated -= DataUpdated;
            }
            SetData(missionLoader);

        }

        private void OnClickMissionItem(DailyMissionInfo dailyMissionInfo)
        {
            missionLoader.ClaimReward(dailyMissionInfo.MissionId);
        }

        protected override void OnHide()
        {
            missionLoader.OnDataUpdated -= DataUpdated;
        }

        public void OnUpdate()
        {
            BattleActivityTip.gameObject.SetActive(GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting);
            if (GameDocument.Instance.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting)
            {
                var timeSpan = GameDocument.Instance.ActivityManager.MistMazeActivity.GetStateRelativeTimeSpan();
                BattleActivityTip.text = $"{GameDocument.Instance.StrLib[8807]}{ timeSpan.ToStr(ShowTimeType.AutoDayOrHMS).ColoredByUse(ByUseColor.Sufficient)}";
            }
        }
    }
}
