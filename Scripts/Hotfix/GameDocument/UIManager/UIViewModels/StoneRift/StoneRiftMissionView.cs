using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("StoneRiftMissionView", EnumUIType.Window)]
    public partial class StoneRiftMissionView : UIViewModelBase
    {

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        protected override void OnAwake()
        {
            Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            manager.action_ReConnect += OnReconnect;
            manager.action_UpdateMission += OnUpdateUI;
            InitUI(true);
        }

        protected override void OnHide()
        {
            manager.action_ReConnect -= OnReconnect;
            manager.action_UpdateMission -= OnUpdateUI;
        }

        private void OnReconnect()
        {
            InitUI(true);
        }

        private void InitUI(bool repos)
        {
            var list = manager.MissionDic.Values.ToList();
            ScrollView_LoopListView.UpdateList<DailyMissionInfo, MissionViewItem>(this, list, (item) =>
            {
                item.action = OnClickMissionItem;
                item.goaction = OnClickMissionItemGo;
            }, repos);
        }

        private void OnUpdateUI()
        {
            InitUI(false);
        }

        private void OnClickMissionItem(DailyMissionInfo info)
        {
            if (info.MissionType == DailyMissionInfo.EnumMissionType.StoneRiftMission)
                GameDocument.Instance.StoneRiftManager.Send_CS_ClaimStoneRiftAchievementReward(info.MissionId);

        }

        private void OnClickMissionItemGo(DailyMissionInfo info)
        {
            GameDocument.Instance.MissionManager.MissionGo(info.MissionTargetType, () => { Hide(); });
        }
    }
}
