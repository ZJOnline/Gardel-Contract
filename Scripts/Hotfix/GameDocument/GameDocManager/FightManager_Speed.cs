using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Data;
/// <summary>
/// 战斗速度相关接口
/// </summary>
namespace ETHotfix.GameManager
{
    public partial class FightManager
    {
        public ITimeSpace PlayTimeSpace => _battleDriver.TimeSpace;
        public void PauseFight()
        {
            _battleDriver.Pause();
        }

        public void ResumeFight()
        {
            _battleDriver?.Resume();
        }

        public void SetFightPlaySpeed(float speed)
        {
            if (_battleDriver != null && _battleDriver.TimeSpace != null)
            {
                _battleDriver.TimeSpace.TimeScale = speed * GameDocument.Instance.GameConfig.fightbasespeed;
            }
        }


        /// <summary>
        /// 战斗速度
        /// </summary>
        public float FightSpeed
        {
            get
            {
                return IsOpenSpeedUp() ? PlayerPrefsTool.FIGHT_SPEED.GetValue() : 1;
            }
            set
            {
                PlayerPrefsTool.FIGHT_SPEED.SetValue(value);
                SetFightPlaySpeed(value);
            }
        }

        public bool IsOpenSpeedUp()
        {
            return IsShowSpeedUpBtn() && IsSpeedUpUnlock();
        }

        public bool IsShowSpeedUpBtn()
        {
            return (PlayMode == BattlePlayMode.Normal || PlayMode == BattlePlayMode.ClientPlayback || PlayMode == BattlePlayMode.ServerPlayback)
                && BattleType == C_BattleTypeEnum.PVE
                && BattleSubType != BattleSubTypeEnum.BsteVirtualFight;
        }

        public bool IsSpeedUpUnlock()
        {
            return GameDocument.Instance != null
                && GameDocument.Instance.MainLineManager.MainLineHookCheckNode >= GameDocument.Instance.GameConfig.battlespeedupunlocknode;
        }

        public void PauseFightLogic()
        {
            _battleDriver?.PauseLogic();
        }

        public void ResumeFightLogic()
        {
            _battleDriver?.ResumeLogic();
        }
    }
}