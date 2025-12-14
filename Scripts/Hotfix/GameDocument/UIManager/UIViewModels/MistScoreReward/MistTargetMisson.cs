using ETModel;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("MistTargetMisson", EnumUIType.Window)]
    public partial class MistTargetMisson : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistMapTargetMissionChanged, InitShowUI);
            InitShowUI();

        }

        private void InitShowUI()
        {
            var iMissInfoItems = new List<iMissInfoItem>();
            var enterMap = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetEnterMapMistInfo();
            foreach (var item in enterMap.MapTargetMissions)
            {
                iMissInfoItems.Add(new MissInfoItem()
                { Id = item.MisisonId, Describ = item.Describ, MaxStep = item.MaxStep, MissionStatus = item.MissionStatus, MissionTargetType = item.MissionTargetType, Setp = item.Step, rewards = item.RewardList });
            }
            ScrollRect_LoopListView.UpdateList<iMissInfoItem, MissInfoItemUI>(this, iMissInfoItems, (item) =>
            {
                item.action = ReceiveGo;
            });
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistMapTargetMissionChanged, InitShowUI);
        }

        private void ReceiveGo(iMissInfoItem infoItem)
        {
            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.ClaimMistTargetMissionReward(infoItem.Id);
        }
    }
}
