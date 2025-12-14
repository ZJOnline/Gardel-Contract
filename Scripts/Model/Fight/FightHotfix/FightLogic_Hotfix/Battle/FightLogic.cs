using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using System;
using System.Diagnostics;

namespace FightLogic_Hotfix.Scripts.Battle
{
    public class FightLogic
    {

        private BattleLogic _battleLogic;

        public BattleLogic FightBegin(FightStartData fightStartData, Action<int, object[]> eventDispatch)
        {
            //结束上一场
            FightEnd();
            //开始这一场
            _battleLogic = new BattleLogic();
            _battleLogic.InitCommonEvent(eventDispatch);
            _battleLogic.SetData(fightStartData);
            return _battleLogic;
        }

        public void FightEnd()
        {
            if (_battleLogic != null)
            {
                _battleLogic.Dispose();
                _battleLogic = null;
            }
        }

        public BattleLogic BattleLogic => _battleLogic;


        [Conditional("DEBUG_FIGHT")]
        public void LogMsg(object msg)
        {
            if(BattleLogic == null)
            {
                Log.Msg(msg, "<color=#00ffff>【战斗】</color>");
            }
            else
            {
                Log.Msg(msg, $"<color=#00ffff>【战斗:{BattleLogic.FrameCount}】</color>");
            }
        }
    }
}
