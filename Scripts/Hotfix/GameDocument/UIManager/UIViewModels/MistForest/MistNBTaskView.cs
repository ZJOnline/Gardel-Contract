using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    [UIViewModel("MistNBTaskView", EnumUIType.Window)]
    public partial class MistNBTaskView : UIViewModelBase
    {
        public List<List<int>> rewrads = new List<List<int>>();
        protected override void OnAwake()
        {
            foreach (MistNewbieTaskConfig item in GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistNewbieTaskConfig)
            {
                var mission = GameDocument.Instance.MissionManager.GetMissionByID(item.missionid);
                if (mission != null)
                {
                    rewrads.AddRange(mission.finishreward);
                }

            }

            Btn_Close_ButtonEx.onClick.Add(OnClose);

            Btn_Refuse_ButtonEx.onClick.Add(OnClose);

            Btn_Accept_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.AcceptMistNewbieTask();
                Hide();
            });

            Btn_Receive_ButtonEx.onClick.Add(async () =>
            {
                var ret = await GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.ClaimmistNewbieTaskReward();
                if (ret)
                {
                    Hide();
                }
            });

        }

        private void OnClose()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8000138], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    Hide();
                }
            });
        }
        protected override void OnClickMask()
        {

        }

        protected override void OnShow()
        {
            acceptNode.gameObject.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.HasAcceptedTask == false);
            submitNode.gameObject.SetActive(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.HasAcceptedTask && GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NewBieTaskData != null && GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NewBieTaskData.Status == MissionStatusEnum.MseFinished);
            RewardGird_UIControlPool.UpdateList<List<int>, CommItem>(rewrads);
        }

    }
}
