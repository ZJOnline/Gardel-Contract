using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TrainingEventTipView", EnumUIType.Window)]
    public partial class TrainingEventTipView : UIViewModelBase
    {
        private int eventId;
        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.AddListener(Hide);

            // LeftName.text = GameDocument.Instance.StrLib[82022];
        }
        
        public void SetData(int data)
        {
            Image_DOTweenAnimation.DOPlay();
            
            eventId = data;
            var evtCfg = LogicConfigManager.Instance.TrainingMapEvent_id[eventId];
            dialogueText.text = GameDocument.Instance.StrLib[evtCfg.tips];

            IList<RewardView> rewards = new List<RewardView>();
            // for (int i = 0; i < evtCfg.trainitem.Count; i++)
            // {
            //     var id = evtCfg.trainitem[i];
            //     rewards.Add(new RewardView(RewardTypeEnum.RteItem,id,1));
            // }
            Rewards_UIControlPool.UpdateList<RewardView,CommItem>(rewards);
        }
    }
}