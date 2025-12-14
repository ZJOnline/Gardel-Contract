using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Data;

namespace ETHotfix.GameManager
{
    public class ReconnectManager : GameDocManagerBase
    {
        private FightManager _fightManager;
        private MistBattleManager _mistBattleManager;

        protected override void OnInit()
        {
            base.OnInit();
            _fightManager = GameDocument.Instance.FightManager;
            _mistBattleManager = GameDocument.Instance.MistBattleManager;
        }


        public override void Reset()
        {
        }

        public void OnBattleRevert(SC_BattleRevertData revertData)
        {
            if (!revertData.IsMistBattling)
            {
                ExitMist();
            }
            //服务端还在战斗中
            if (revertData.IsBattling)
            {
                //客户端也在战斗中
                if (_fightManager.IsInBattle)
                {
                    //不是同一场战斗
                    if (_fightManager.BattleId != revertData.EnterFightData.BattleId)
                    {
                        EnterCurBattle(revertData);
                    }
                    //同一场战斗
                    else
                    {
                        RevertDuringBattle(revertData);
                    }
                }
                //客户端不在战斗中
                else
                {
                    RevertEnterBattle(revertData);
                }
            }
            //服务端不在战斗中
            else
            {
                //如果客户端还在战斗中，退回主界面
                if (_fightManager.IsInBattle && _fightManager.PlayMode == BattlePlayMode.Normal && !_fightManager.IsClientBattle)
                {
                    ExitBattleScene(!revertData.IsMistBattling);
                }
                if (revertData.IsMistBattling)
                {
                    EnterMist();
                }
            }
        }


        private void EnterCurBattle(SC_BattleRevertData revertData)
        {
            _fightManager.FightLogicEnd();
            _fightManager.FightViewerEnd();
            RevertEnterBattle(revertData);
        }

        private void RevertDuringBattle(SC_BattleRevertData revertData)
        {
            //PVP追帧，PVE补发操作帧
            _fightManager.RevertCMDDuringBattle(revertData.EnterFightData.BattleId, revertData.FrameIndex, revertData.FrameData);
            //结束补发结算协议
            if (_fightManager.IsFinish)
            {
                _fightManager.TosFightResult();
            }
        }

        private void RevertEnterBattle(SC_BattleRevertData revertData)
        {
            _fightManager.FightStart(revertData.EnterFightData, revertData.FrameData, revertData.FrameIndex);
        }

        private void ExitBattleScene(bool needSwitchScene)
        {
            _fightManager.ExitFightScene(null, needSwitchScene);
        }

        private void ExitMist()
        {
            if (_mistBattleManager.MistEnv != null && !_mistBattleManager.MistEnv.ConnectVirtualServer)
            {
                _mistBattleManager.ExitMistBattle();
            }
        }

        private void EnterMist()
        {
            Log.Debug("断线重连恢复,等待迷雾森林恢复数据RoomInfo");
            GameDoc.ExecuteActionWhenLoginFlowOver(async () =>
            {
                await Awaiters.Until(() => _mistBattleManager.MistEnv != null);

                var battleUI = GameDoc.UIManager.GetUIViewModel<MistForestBattleUI>();
                if (battleUI == null || battleUI.UIState != UIObject.EnumViewState.Shown)
                    _mistBattleManager.SwitchToMistBattleSence();
            });
        }

    }
}