using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ContestArenaEventView", EnumUIType.Window)]
    public partial class ContestArenaEventView : UIViewModelBase
    {
        private ContestArenaManager mgr;
        private IList<CrossArenaEventMsg> data;
        private int currIdx;
        private Timer cdTimer;

        private DateTime endTimeDt;
        private CrossArenaEventMsg currMsg => data[currIdx];

        private CrossArenaEvent currEventCfg;
        private ContestArenaExeType currExeType;
        
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            
            Btn_Close.onClick.AddListener(Hide);
            GoBtn_ButtonEx.onClick.AddListener(OnClickGo);
            EitherOrBtn1_ButtonEx.onClick.AddListener(OnClickEitherOr1);
            EitherOrBtn2_ButtonEx.onClick.AddListener(OnClickEitherOr2);
            LeftBtn_ButtonEx.onClick.AddListener(OnClickLeft);
            RightBtn_ButtonEx.onClick.AddListener(OnClickRight);

            EitherOrBtnText1.text = GameDocument.Instance.StrLib[1];
            EitherOrBtnText2.text = GameDocument.Instance.StrLib[1];
        }

        protected override void OnShow()
        {
            mgr.OnCrossArenaEvent += OnCrossArenaEvent;
        }

        protected override void OnHide()
        {
            mgr.OnCrossArenaEvent -= OnCrossArenaEvent;
        }

        private void OnCrossArenaEvent(int evtId)
        {
            RemoveCurrentMsg(evtId);
        }

        private void AddCdTimer()
        {
            if (currMsg.EndTime == 0)
            {
                CdTimeText.transform.parent.gameObject.SetActiveEx(false);
                return;
            }

            CdTimeText.transform.parent.gameObject.SetActiveEx(true);

            endTimeDt = CommonTools.BaseTime.AddMilliseconds(currMsg.EndTime);
            var ts = endTimeDt - CommonTools.ServerTime;
            if (ts < TimeSpan.Zero)
            {
                TimeoutText();                
                return;
            }
            // CdTimeText.gameObject.SetActiveEx(true);
            cdTimer?.TryKill();
            cdTimer = Timer_Repeat(ts.Seconds, 1, OnUpdateCdTime);
            OnUpdateCdTime();
        }

        private void TimeoutText()
        {
            // for (int i = 0; i < data.Count; i++)
            // {
            //     var evt = data[i];
            //     if (evt.EventId == currMsg.EventId)
            //     {
            //         this.data.RemoveAt(i);
            //         break;
            //     }
            // }
            // this.data.Remove(currMsg.EventId);
            CdTimeText.text = GameDocument.Instance.StrLib[1000556];
        }
        private void OnUpdateCdTime()
        {
            var ts = endTimeDt - CommonTools.ServerTime;
            if (ts < TimeSpan.Zero)
            {
                TimeoutText();
                cdTimer?.TryKill();
                return;
            }
            
            CdTimeText.text = GameDocument.Instance.StrLib[9440].Format(ts.ToAutoHourMinuteSecondString());
        }

        private void RefreshShowBtn()
        {
            LeftBtn_ButtonEx.gameObject.SetActiveEx(currIdx != 0);
            RightBtn_ButtonEx.gameObject.SetActiveEx(currIdx != (data.Count - 1));
        }
        private void OnClickLeft()
        {
            currIdx--;
            if (currIdx < 0)
            {
                currIdx = 0;
            }
            SetCurrMsg();
        }
        private void OnClickRight()
        {
            currIdx++;
            if (currIdx >= data.Count)
            {
                currIdx = data.Count - 1;
            }
            SetCurrMsg();
        }

        private void ClickExeGo()
        {
            if (currExeType == ContestArenaExeType.Reward)
            {
                mgr.ReqCrossArenaEvent(currMsg.EventId);
            }
            else
            {
                ReadyFight(currMsg.EventId);
            }            
        }
        
        private void OnClickGo()
        {
            if (data.Count == 0)
            {
                return;
            }
            
            if (currMsg.EndTime == 0)
            {
                ClickExeGo();
                return;
            }
            var ts = endTimeDt - CommonTools.ServerTime;
            if (ts <= TimeSpan.Zero)
            {
                TipsView.ShowTipsView(1000556);
                return;
            }

            ClickExeGo();
        }

        private void OnClickEitherOr1()
        {
            mgr.ReqCrossArenaEvent(currMsg.EventId, "1");
        }

        private void OnClickEitherOr2()
        {
            mgr.ReqCrossArenaEvent(currMsg.EventId, "2");
        }
        
        private void ReadyFight(int evtId)
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneMatchArenaLeiTai1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9420], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队
                
                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
                    view.UseMainLineBestTeam();
                });
            }
            else
            {
                // var cfg = LogicConfigManager.Instance.CrossArenaEvent_id[evtId];
                GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrossArenaEvent, false, evtId.ToString());
                //
                // GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>()
                //     .SetData(BattleSubTypeEnum.BsteCrossArenaEvent,cfg.fightmakeid,evtId.ToString());
            }
        }

        private void SetReward()
        {
            List<RewardView> rewards = new List<RewardView>();
            for (int i = 0; i < currEventCfg.award.Count; i++)
            {
                rewards.Add(new RewardView(currEventCfg.award[i]));
            }
            CenterRewards_UIControlPool.UpdateList<RewardView,CommItem>(rewards);            
        }
        
        private void SetFightStatus()
        {
            CommBattlePower_HorizontalLayoutGroup.gameObject.SetActiveEx(true);
            EitherOrStatus.gameObject.SetActiveEx(false);
            GoBtn_ButtonEx.gameObject.SetActiveEx(true);
            CenterRewards_UIControlPool.gameObject.SetActiveEx(true);
            
            var power = FightPowerUtils.GetFightMakeSumFight(currEventCfg.fightmakeid);
            BattlePower.text = power.ToKMString();
            
            SetReward();
            
            GoBtnText.text = GameDocument.Instance.StrLib[608];
        }

        private void SetRewardStatus()
        {
            CommBattlePower_HorizontalLayoutGroup.gameObject.SetActiveEx(false);
            EitherOrStatus.gameObject.SetActiveEx(false);
            GoBtn_ButtonEx.gameObject.SetActiveEx(true);
            CenterRewards_UIControlPool.gameObject.SetActiveEx(true);
            
            SetReward();
            
            GoBtnText.text = GameDocument.Instance.StrLib[205];
        }

        private void SetEitherOrStatus()
        {
            CommBattlePower_HorizontalLayoutGroup.gameObject.SetActiveEx(false);
            EitherOrStatus.gameObject.SetActiveEx(true);
            GoBtn_ButtonEx.gameObject.SetActiveEx(false);
            CenterRewards_UIControlPool.gameObject.SetActiveEx(false);
            
            List<RewardView> rewards = new List<RewardView>();
            for (int i = 0; i < currEventCfg.award.Count && i < 3; i++)
            {
                rewards.Add(new RewardView(currEventCfg.award[i]));
            }
            EitherOrRewards1_UIControlPool.UpdateList<RewardView,CommItem>(rewards);
            
            rewards.Clear();
            for (int i = 0; i < currEventCfg.award2.Count && i < 3; i++)
            {
                rewards.Add(new RewardView(currEventCfg.award2[i]));
            }
            EitherOrRewards2_UIControlPool.UpdateList<RewardView,CommItem>(rewards);
        }
        
        private void SetCurrMsg()
        {
            if(currMsg == null)
                return;

            currEventCfg = LogicConfigManager.Instance.CrossArenaEvent_id[currMsg.EventId];
            if (currEventCfg == null)
            {
                return;
            }
            
            // TitleText_LocalizationText.text = GameDocument.Instance.StrLib[cfg.title];
            EventDesc.text = GameDocument.Instance.StrLib[currEventCfg.desc];
            currExeType = (ContestArenaExeType) currEventCfg.exetype; 
            if (currExeType == ContestArenaExeType.EitherOr)
            {
                SetEitherOrStatus();
            }else if (currExeType == ContestArenaExeType.Reward)
            {
                SetRewardStatus();
            }
            else
            {
                SetFightStatus();
            }
            RefreshShowBtn();
            AddCdTimer();
            mgr.OnSetCurrentEvent?.Invoke(currEventCfg);
        }

        private void RemoveCurrentMsg(int evtId)
        {
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].EventId == evtId)
                {
                    currIdx = i;
                    data.RemoveAt(i);
                    break;
                }
            }
            
            if (data.Count == 0)
            {
                Hide();
            }
            
            if (currIdx >= data.Count)
            {
                currIdx = data.Count - 1;
            }
            SetCurrMsg();
        }
        
        public void SetData(IList<CrossArenaEventMsg> data)
        {
            this.data = data;
            currIdx = 0;
            SetCurrMsg();
        }
    }
}