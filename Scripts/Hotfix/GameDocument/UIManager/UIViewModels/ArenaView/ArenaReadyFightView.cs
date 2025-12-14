using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    [UIViewModel("ArenaReadyFightView", EnumUIType.Window)]
    public partial class ArenaReadyFightView : UIViewModelBase
    {
        ArenaManager manager;
        string id;
        bool isRecordFrom = false;

        private Action<bool> JumpBattleAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArenaManager;
            Btn_Close.onClick.Add(Hide);
            CourageTrialBtn_ButtonEx.onClick.Add(OnChalleng);
            TeamBtn_ButtonEx.onClick.Add(OnTeamSet);
            JumpBattle.onValueChanged.Add((OnJumpBattle));
        }

        private void OnJumpBattle(bool obj)
        {
            manager.IsJumpbattle = JumpBattle.isOn;
        }

        protected override void OnShow()
        {
            var number = manager.ArenaConfig.dailyfreetimes - manager.TodayFreeChallengeTimes;
            timeRemainingTip.text = string.Format(GameDocument.Instance.StrLib[2630], number.ColorByCon(number > 0), manager.ArenaConfig.dailyfreetimes);
            if (number <= 0)
            {
                consumeBar_ConsumeBar.Show();
                consumeBar_ConsumeBar.SetCfgInfo(manager.ArenaConfig.challengeconsume, true, true);
                timeRemainingTip.gameObject.SetActive(false);
            }
            else
            {
                consumeBar_ConsumeBar.Hide();
                timeRemainingTip.gameObject.SetActive(true);
            }
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += OnPrepareWarUpdate;
            PrepareEmptySlotController.SetTeamNum(ArenaTeamEnum.Attack);
        }


        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= OnPrepareWarUpdate;
        }

        private void OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            if (typeEnum == TeamTypeEnum.TteArena)
                MyArenaChallengeItem_ArenaSelfPlayerItem.SetSelf();
        }

        private void PrepareWarManager_ChangeTeamOrderAction()
        {
            MyArenaChallengeItem_ArenaSelfPlayerItem.SetSelf();
        }
        public void SetInfo(ArenaOpponentTotalInfo info, bool isFromRecord, bool isShow = false, bool isJump = false, Action<bool> action = null)
        {
            ShowJumpBattle(isShow, isJump, action);
            this.isRecordFrom = isFromRecord;
            id = info.OpponnentInfo.SimpleInfo.PlayerIdx;
            OtherArenaChallengeItem_ArenaPlayerItem.SetInfo(info);
        }
        private void OnTeamSet()
        {
            var War = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            War.SetEnterType(BattleSubTypeEnum.BsteArena, TeamTypeEnum.TteArena, null, ArenaTeamEnum.Attack);
            War.SetArenaTeamLock(manager.GetSelfTeamCfg()[(int)War.CurTeamInfo.TeamNum]);
        }

        private void OnChalleng()
        {
            Hide();
            bool needSetting = false;
            if (!manager.IsSelfHasMultipleTeams())
            {
                if (GameDocument.Instance.PrepareWarManager.ArenaAttackTeams.First().PetMap.count == 0)
                {
                    needSetting = true;
                }
                if (needSetting)
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[2186]);
            }
            else
            {
                foreach (var it in GameDocument.Instance.PrepareWarManager.ArenaAttackTeams)
                {
                    if (it.PetMap.count == 0)
                    {
                        needSetting = true;
                        break;
                    }
                }
                if (needSetting)
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1192]);
            }
            if (needSetting)
            {
                var War = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                War.SetEnterType(BattleSubTypeEnum.BsteArena, TeamTypeEnum.TteArena, null, ArenaTeamEnum.Attack);
                War.SetArenaTeamLock(manager.GetSelfTeamCfg()[(int)War.CurTeamInfo.TeamNum]);
            }
            else
            {
                EnterFight(id, isRecordFrom);
            }
        }

        const string one = "1";
        const string zero = "0";
        private void EnterFight(string id, bool isRecordFrom)
        {
            GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteArena, JumpBattle.isOn, id, isRecordFrom ? one : zero);
        }

        public void ShowJumpBattle(bool isShow = false, bool isJump = false, Action<bool> action = null)
        {
            JumpBattle.gameObject.SetActive(isShow);
            JumpBattleAction = action;
            JumpBattle.isOn = isJump;

        }
    }
}
