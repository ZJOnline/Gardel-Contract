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
    /// <summary>
    /// 擂台详情
    /// </summary>
    [UIViewModel("ContestArenaTableDetailView", EnumUIType.Window)]        
    public partial class ContestArenaTableDetailView : UIViewModelBase
    {
        private SC_CrossArenaTableOneInfo info;
        List<ReadyFightPetInfo> petInfos = new List<ReadyFightPetInfo>();

        private ContestArenaManager mgr;
        public int TableId => info.Table.TableId;

        private Timer cdTimer;
        private DateTime stateEndDT;
        private CrossArenaScene sceneCfg;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            
            Btn_Close.onClick.AddListener(Hide);
            Btn_OnTheArena_ButtonEx.onClick.AddListener(OnClickOnTheArena);
            Btn_Watch_ButtonEx.onClick.AddListener(OnClickWatch);            
        }

        protected override void OnShow()
        {
            mgr.OnCrossArenaInfo += OnCrossArenaInfo;
        }
        
        protected override void OnHide()
        {
            mgr.OnCrossArenaInfo -= OnCrossArenaInfo;
        }

        private void OnCrossArenaInfo()
        {
            SetOnTheArenaStatus();
        }
        
        private void OnClickWatch()
        {
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaViewFight(info.Table.TableId);
        }

        private void OnClickOnTheArena()
        {
            if (mgr.FreeAttRemainTimes <= 0 && !ResUtil.EnoughRes(sceneCfg.uptablexh))
            {
                TipsView.ShowTipsView(1719);
                return;
            }

            GameDocument.Instance.ContestArenaManager.ReqCrossArenaAttack(info.Table.TableId,OnAttackSuccess);
        }

        private void OnAttackSuccess()
        {
            // var view = GameDocument.Instance.UIManager.GetUIViewShowing<ContestArenaView>();
            // if (view!=null)
            // {
            //     view.OnQuickSuccess();
            // }
        }

        private void OnUpdateCdTimer()
        {
            var ts = stateEndDT - CommonTools.ServerTime;
            if (ts < TimeSpan.Zero)
            {
                cdTimer?.TryKill();
            }
            CurrStatusCdText.text = ts.ToStr(ShowTimeType.AutoDayOrHMS);
        }
        private void AddCdTimer()
        {
            stateEndDT = CommonTools.BaseTime.AddMilliseconds(info.Table.StateEndTime);
            var ts = stateEndDT - CommonTools.ServerTime;
            if (ts > TimeSpan.Zero)
            {
                cdTimer?.TryKill();
                cdTimer = Timer_EndlessRepeat(1, OnUpdateCdTimer);
                OnUpdateCdTimer();
            }
            else
            {
                CurrStatusCdText.text = "--";
            }
        }
        private void SetStatus()
        {
            CurrStatusText.text = info.Table.State.GetText();
            AddCdTimer();
        }

        private void SetOnTheArenaStatus()
        {
            if (mgr.FreeAttRemainTimes > 0)
            {
                OnTheArenaFreeText.gameObject.SetActiveEx(true);
                OnTheArenaConsumeBar_ConsumeBar.gameObject.SetActiveEx(false);
                OnTheArenaFreeText.text = GameDocument.Instance.StrLib[1800052].Format(mgr.FreeAttRemainTimes);
            }
            else
            {
                OnTheArenaConsumeBar_ConsumeBar.gameObject.SetActiveEx(true);
                OnTheArenaFreeText.gameObject.SetActiveEx(false);
                OnTheArenaConsumeBar_ConsumeBar.SetCfgInfo(sceneCfg.uptablexh);
            }
        }
        
        public void SetTableInfo(CrossArenaOneInfo tableInfo)
        {
            if (!info.DefBattleInfo.PlayerInfo.PlayerId.Equals(tableInfo.PlayerDef.PlayerId))
            {
                mgr.ReqCrossArenaTableDetail(info.Table.TableId);
                return;
            }
            info.Table = tableInfo;
            SetData(info);
        }
        public void SetData(SC_CrossArenaTableOneInfo msg)
        {
            info = msg;

            petInfos.Clear();
            for (int i = 0; i < msg.DefBattleInfo.PetList.Count; i++)
            {
                var petData = msg.DefBattleInfo.PetList[i];
                var petInfo = new PetInfo(petData.PetId,petData.PetCfgId,petData.PetRarity,petData.PetLevel);
                ReadyFightPetInfo readyFightPetInfo = new ReadyFightPetInfo(petInfo,BattleSubTypeEnum.BsteMatchArenaLeitai,0);
                petInfos.Add(readyFightPetInfo);
            }

            int skillId1 = 0, skillId2 = 0;
            var skillInfo1 = msg.DefBattleInfo.PlayerSkillIdList.ElementAtOrDefault(0);
            var skillInfo2 = msg.DefBattleInfo.PlayerSkillIdList.ElementAtOrDefault(1);
            if (skillInfo1 != null)
                skillId1 = skillInfo1.SkillId;
            if (skillInfo2 != null)
                skillId2 = skillInfo2.SkillId;

            ReadyFightRedTeamController.SetRedTeamInfo(petInfos, skillId1, skillId2);

            if (msg.Table.PlayerAtt != null && !string.IsNullOrEmpty(msg.Table.PlayerAtt.PlayerName))
            {
                AttackNameText.text = msg.Table.PlayerAtt.PlayerName;
                AttackAvatar.SetData(msg.Table.PlayerAtt.AvatarBorder, msg.Table.PlayerAtt.Avatar,
                    msg.Table.PlayerAtt.AvatarBorderRank);
            }
            else
            {
                AttackNameText.text = GameDocument.Instance.StrLib[2293];
                AttackAvatar.SetData(0,0,0);
            }
            this.sceneCfg = LogicConfigManager.Instance.CrossArenaScene_id[mgr.CrossArenaInfo.SceneId];
            
            ChallengeCountText.text = GameDocument.Instance.StrLib[82005]
                .Format(msg.Table.Queue.Count, sceneCfg.queuenum);
            Queue_UIControlPool.UpdateList<CrossArenaQueue,ContestArenaTableDetailViewItem>(msg.Table.Queue);
            
            TitleText_LocalizationText.text = GameDocument.Instance.StrLib[82010].Format(msg.Table.TableSort);
            SetOnTheArenaStatus();
            
            SetStatus();
        }
    }
}