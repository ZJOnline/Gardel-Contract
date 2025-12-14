using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("QualifyingTaskView", EnumUIType.Window)]
    public partial class QualifyingTaskView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MatchArenaLTManager.MissionUpData += InitView;

            InitView();
        }
        private void InitView()
        {
            var iMissInfoItems = new List<iMissInfoItem>();
            foreach (var item in GameDocument.Instance.MatchArenaLTManager.Missions)
            {
                iMissInfoItems.Add(new MissInfoItem()
                { Id = item.MisisonId, Describ = item.Describ, MaxStep = item.MaxStep, MissionStatus = item.MissionStatus, MissionTargetType = item.MissionTargetType, Setp = item.Step, rewards = item.RewardList });
            }
            ScrollRect_LoopListView.UpdateList<iMissInfoItem, QualifyingTaskItem>(this, iMissInfoItems, (item) =>
            {
                item.GoAction = gogogo;
                item.ReceiveAction = ReceiveGo;
            });
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MatchArenaLTManager.MissionUpData -= InitView;
        }

        private void gogogo(TargetTypeEnum targetType)
        {
            GameDocument.Instance.MissionManager.MissionGo(targetType,Hide);
        }

        private void ReceiveGo(iMissInfoItem infoItem)
        {
            GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaMissionReward(infoItem.Id);
        }
    }
}
