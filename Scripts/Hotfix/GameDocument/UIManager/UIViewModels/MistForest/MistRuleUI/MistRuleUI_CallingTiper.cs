using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using BattlePlayerInfo = GameClass.BattlePlayerInfo;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_CallingTiper : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("CallingTips")]
        public Text Tips;
        [UIFieldInit("Btn_Red")]
        public Button CancelBtn;
        [UIFieldInit("Btn_Blue")]
        public Button OKBtn;
        [UIFieldInit("Text")]
        public Text OKButtonText;
        [UIFieldInit("root")]
        public GameObject root;

        private int remainTime = 0;
        private GPCommon.Timer timer;
        private long m_callerId;

        protected override void OnAwake()
        {
            CancelBtn.onClick.Add(OnClickCancel);
            OKBtn.onClick.Add(OnClickOK);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistLocalPlayerBeCalling, UpdateCallingUI);
        }

        protected override void OnHide()
        {
            if (timer != null)
            {
                timer.TryKill(); timer = null;
            }

            EventManager.UnRegist(EventId.OnMistLocalPlayerBeCalling, UpdateCallingUI);
        }

        private void OnClickCancel()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.EventInvoker.SendCallingResponse(m_callerId, false);
            root.SetActive(false);
        }

        private void OnClickOK()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.EventInvoker.SendCallingResponse(m_callerId, true);
            root.SetActive(false);
        }

        private void UpdateCallingUI()
        {
            var battleManager = GameDocument.Instance.MistBattleManager;
            var mistEnv = GameDocument.Instance.MistBattleManager.MistEnv;

            root.SetActive(false);
            long callerId = mistEnv.LocalPlayer.TheCallerId;
            if (callerId != 0)
            {
                var caller = mistEnv.GetUnitById(callerId) as PlayerUnit;
                if (caller != null)
                {
                    var playerInfo = battleManager.GetPlayerInfo(caller);
                    root.SetActive(true);
                    SetCallerInfo(playerInfo, callerId);
                }
            }
        }

        async void SetCallerInfo(BattlePlayerInfo callerInfo, long callerUnitId)
        {
            m_callerId = callerUnitId;
            Tips.text = string.Format(GameDocument.Instance.StrLib[2400], callerInfo.PlayerId);
            if (timer != null)
            {
                timer.TryKill(); timer = null;
            }
            remainTime = 10;
            OKButtonText.text = $"{GameDocument.Instance.StrLib[1]}({remainTime})";
            timer = GPCommon.Timer.EndlessRepeat(1, UpdateButtonText);

            await Awaiters.Until(() => callerInfo.IsValid);

            Tips.text = string.Format(GameDocument.Instance.StrLib[2400], callerInfo.PlayerName);
        }



        private void UpdateButtonText()
        {
            OKButtonText.text = $"{GameDocument.Instance.StrLib[1]}({remainTime})";
            remainTime = Mathf.Clamp(--remainTime, 0, 10);
        }

        public void Refresh()
        {
            UpdateCallingUI();
        }
    }
}
