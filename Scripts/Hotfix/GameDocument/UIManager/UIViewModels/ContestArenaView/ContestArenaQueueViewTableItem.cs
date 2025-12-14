using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class ContestArenaQueueViewTableItem : UIControllerBase, ILoopListItem<CrossArenaOneInfo>
    {
        [UIFieldInit("NumText")]
        public UnityEngine.UI.Text NumText;
        [UIFieldInit("WinningText")]
        public UnityEngine.UI.Text WinningText;
        [UIFieldInit("DefAvatarController")]
        public ETHotfix.AvatarController DefAvatarController;
        [UIFieldInit("DefBattlePower")]
        public UnityEngine.UI.Text DefBattlePower;
        [UIFieldInit("DefNameText")]
        public UnityEngine.UI.Text DefNameText;
        [UIFieldInit("AttAvatarController")]
        public ETHotfix.AvatarController AttAvatarController;
        [UIFieldInit("AttNameText")]
        public UnityEngine.UI.Text AttNameText;
        [UIFieldInit("AttBattlePower")]
        public UnityEngine.UI.Text AttBattlePower;
        [UIFieldInit("CurrStatusText")]
        public UnityEngine.UI.Text CurrStatusText_Text;
        [UIFieldInit("CurrStatusText")]
        public Coffee.UIExtensions.UIShadow CurrStatusText_UIShadow;
        [UIFieldInit("Btn_Detail")]
        public CImage Btn_Detail_Image;
        [UIFieldInit("Btn_Detail")]
        public ButtonEx Btn_Detail_ButtonEx;
        [UIFieldInit("QueueText")]
        public UnityEngine.UI.Text QueueText;
        [UIFieldInit("Winning")]
        public CImage Winning;

        private ContestArenaManager mgr;
        private Timer cdTimer;
        private DateTime stateEndDT;
        private CrossArenaOneInfo data;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            Btn_Detail_ButtonEx.onClick.AddListener(OnClickDetail);
        }

        protected override void OnShow()
        {

        }

        protected override void OnHide()
        {
            // RemoveAndKillTimer(cdTimer);
            // cdTimer?.TryKill();
            cdTimer = null;
        }

        private void OnClickDetail()
        {
            mgr.ReqCrossArenaTableDetail(data.TableId);
        }

        private void SetStatus()
        {
            stateEndDT = CommonTools.BaseTime.AddMilliseconds(data.StateEndTime);
            CheckStatusCdTimer();
        }
        
        private void CheckStatusCdTimer()
        {
            var ts = stateEndDT - CommonTools.ServerTime;
            if (ts < TimeSpan.Zero)
            {
                cdTimer?.TryKill();
                cdTimer = null;
                CurrStatusText_Text.text = $"{data.State.GetText()} --";
                return;
            }

            CurrStatusText_Text.text = $"{data.State.GetText()} {ts.ToStr(ShowTimeType.AutoDayOrHMS)}";
            
            if (cdTimer == null)
            {
                cdTimer = Timer_EndlessRepeat(1, CheckStatusCdTimer);
            }
        }        
        public void SetData(CrossArenaOneInfo data)
        {
            this.data = data;
            NumText.text = data.TableSort.ToString();
            ContestArenaUtil.SetWinning(Winning,null,data.DefWinNum);
            WinningText.text = $"{data.DefWinNum}{GameDocument.Instance.StrLib[7710]}";
            
            DefAvatarController.SetData(data.PlayerDef.AvatarBorder, data.PlayerDef.Avatar,
                data.PlayerDef.AvatarBorderRank);
            DefNameText.text = data.PlayerDef.PlayerName;
            DefBattlePower.text = data.PlayerDef.Power.ToKMString();
            
            AttAvatarController.SetData(data.PlayerAtt.AvatarBorder, data.PlayerAtt.Avatar,
                data.PlayerAtt.AvatarBorderRank);
            AttNameText.text = data.PlayerAtt.PlayerName;
            AttBattlePower.text = data.PlayerAtt.Power.ToKMString();        
            
            var sceneCfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];

            QueueText.text = $"{data.Queue.Count}/{sceneCfg.queuenum}";
            
            // QueueText.text = $"{GameDocument.Instance.StrLib[82009]} {}/{}"
            SetStatus();
        }
    }
}