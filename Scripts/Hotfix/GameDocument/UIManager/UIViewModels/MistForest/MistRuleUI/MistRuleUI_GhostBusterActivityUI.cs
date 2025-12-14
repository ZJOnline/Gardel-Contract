using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MistRuleUI_GhostBusterActivityUI : UIControllerBase,IMistRuleUI
    {
        [UIFieldInit("TimeValue")]
        public UnityEngine.UI.Text TimeValue_Text;
        [UIFieldInit("TimeValue")]
        public UnityEngine.UI.Outline TimeValue_Outline;
        [UIFieldInit("TimeValue")]
        public ETHotfix.RemainTimeCounter TimeValue_RemainTimeCounter;
        [UIFieldInit("TipNode")]
        public CImage TipNode;
        [UIFieldInit("EndRemain")]
        public UnityEngine.UI.Text EndRemain_Text;
        [UIFieldInit("EndRemain")]
        public ETHotfix.RemainTimeCounter EndRemain_RemainTimeCounter;
        [UIFieldInit("StartTimeNode")]
        public UnityEngine.GameObject StartTimeNode;
        [UIFieldInit("ActivityPanelRoot")]
        public CImage ActivityPanelRoot;

        public void Refresh()
        {
            InitInfo();
        }

        private void InitInfo()
        {
            var state = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.CurRoomState;
            var endTime= GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.CurStateEndTime;
            var timeSpan = CommonTools.TimestampToDateTime(endTime) - CommonTools.ServerTime;
            switch (state)
            {
                case ETModel.Proto.GhostBusterRoomState.GbrsCloseState:
                    InitFalse();
                    break;
                case ETModel.Proto.GhostBusterRoomState.GbrsReadyState:
                    StartTimeNode.gameObject.SetActive(true);
                    TimeValue_RemainTimeCounter.StartCount(timeSpan);
                    break;
                case ETModel.Proto.GhostBusterRoomState.GbrsFightingState:
                    ActivityPanelRoot.gameObject.SetActive(true);
                    EndRemain_RemainTimeCounter.StartCount(timeSpan);
                    break;
                default:
                    InitFalse();
                    break;
            }
        }

        protected override void OnAwake()
        {
            TipNode.AddListener(EventTriggerType.PointerClick, (baseData) =>
            {
                if (baseData is PointerEventData pData)
                {
                    TipNode.gameObject.SetActive(false);
                }
            });

            TimeValue_RemainTimeCounter.OnTimeCounterOver += OnTimeCounterOver;
            InitFalse();
        }


        private async void OnTimeCounterOver()
        {
            StartTimeNode.gameObject.SetActive(false);
            TipNode.gameObject.SetActive(true);
            await Awaiters.Seconds(2f);
            TipNode.gameObject.SetActive(false);
        }
        private void InitFalse()
        {
            ActivityPanelRoot.gameObject.SetActive(false);
            TipNode.gameObject.SetActive(false);
            StartTimeNode.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistGhostBusterRoomStateChaned, InitInfo);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistGhostBusterRoomStateChaned, InitInfo);
        }
    }
}
