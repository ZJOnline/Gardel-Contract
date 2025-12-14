using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class GloryRoad_BetPage : UIControllerBase
    {
        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("NoBettingData")]
        public GameObject NoDataRoot;
        [UIFieldInit("CurrentSchedule")]
        public Text CurrentSchedule;
        [UIFieldInit("Time")]
        public CountDownPlayerCtrl Time_CountDownPlayerCtrl;
        [UIFieldInit("OverTip")]
        public GameObject OverTip;
        [UIFieldInit("BetLeft")]
        public GloryRoad_BetPage_Player LeftPlayer;
        [UIFieldInit("BetRight")]
        public GloryRoad_BetPage_Player RightPlayer;
        [UIFieldInit("ToggleFlyMsg")]
        public Toggle ToggleFlyMsg;
        [UIFieldInit("stateTxt_Toggle")]
        public Text ToggleFly_State;
        [UIFieldInit("ToggleOn")]
        public GameObject ToggleOn;
        [UIFieldInit("ToggleOff")]
        public GameObject ToggleOff;
        [UIFieldInit("FlyMsgNode")]
        public GameObject FlyMsgNode;
        [UIFieldInit("Btn_SendMsg")]
        public Button Btn_SendMsg;
        [UIFieldInit("InputField")]
        public InputField MsgInput;

        private GloryBettingManul bettingManul;

        private float m_lastSendMsgTime;
        protected override void OnAwake()
        {
            Btn_SendMsg.onClick.Add(OnClickSendMsg);
            ToggleFlyMsg.onValueChanged.Add((state) => UpdateFlyMsgUI());
        }

        private async void OnClickSendMsg()
        {
            if (bettingManul == null) return;
            if (MsgInput.text.IsNullOrAllSpace()) return;

            var cd = GameDocument.Instance.GloryRoadManager.BettingManul.CHATMSG_SEND_CD;
            if (Time.time - m_lastSendMsgTime < cd)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9270], cd);
                return;
            }

            if (await bettingManul.BeginSendChatMsg(MsgInput.text))
            {
                MsgInput.text = string.Empty;
                m_lastSendMsgTime = Time.time;
            }
        }

        protected override void OnShow()
        {
            UpdateUI();

            EventManager.Regist(HotfixEventId.OnGloryRoadBettingDataChanged, UpdateUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnGloryRoadBettingDataChanged, UpdateUI);
        }

        private void UpdateUI()
        {
            bettingManul = GameDocument.Instance.GloryRoadManager.BettingManul;
            var curBetting = bettingManul.CurrentBetting;
            if (curBetting == null)
            {
                root.SetActiveEx(false);
                NoDataRoot.SetActiveEx(true);
            }
            else
            {
                root.SetActiveEx(true);
                NoDataRoot.SetActiveEx(false);

                UpdateRaceScheduleUI(curBetting);
                UpdatePlayerUI(curBetting);
                UpdateFlyMsgUI();
            }
        }

        private void UpdateFlyMsgUI()
        {
            ToggleOn.SetActiveEx(ToggleFlyMsg.isOn);
            ToggleOff.SetActiveEx(!ToggleFlyMsg.isOn);
            FlyMsgNode.SetActiveEx(ToggleFlyMsg.isOn);
            ToggleFly_State.text = GameDocument.Instance.StrLib[ToggleFlyMsg.isOn ? 9257 : 9258];
        }

        private void UpdatePlayerUI(GloryBettingManul.BettingInstance curBetting)
        {
            var options = curBetting.GetOptins();
            GloryBettingManul.BettingOption left = null;
            GloryBettingManul.BettingOption right = null;
            if (options.Count > 0)
            {
                left = options[0];
            }
            if (options.Count > 1)
            {
                right = options[1];
            }
            LeftPlayer.SetData(left);
            RightPlayer.SetData(right);
        }

        private void UpdateRaceScheduleUI(GloryBettingManul.BettingInstance dataContext)
        {
            var schedule = dataContext.GetMatchSchedule();
            var manager = GameDocument.Instance.GloryRoadManager;

            var config = manager.GetGloryRoadStageConfig((int)schedule);
            CurrentSchedule.text = GameDocument.Instance.StrLib[config.name];
            OverTip.SetActiveEx(!dataContext.IsInOfTime);
            if (dataContext.IsInOfTime)
            {
                Time_CountDownPlayerCtrl.gameObject.SetActiveEx(true);
                Time_CountDownPlayerCtrl.SetEndTime(dataContext.BettingEndTime, (s) =>
                {
                    return string.Format(GameDocument.Instance.StrLib[9260], TimeSpan.FromMilliseconds(s).ToAutoDayOrHMS().SetColorByForamt(GloryRoadRaceView.colorFormat));
                });
            }
            else
            {
                Time_CountDownPlayerCtrl.gameObject.SetActiveEx(false);
            }
        }
    }
}
