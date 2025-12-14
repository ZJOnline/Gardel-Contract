using FightLogic_Hotfix.Scripts.Battle.Trigger.SubTrigger;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Battle.Trigger
{
    /// <summary>
    /// 刷怪和胜负判定
    /// </summary>
    public class TriggerBattleComponent : BattleComponentBase
    {
        private BattleResultTrigger _resultTrigger;
        private MonsterTriggerBase _monsterTrigger;


        protected override void OnInit()
        {
            _resultTrigger = new BattleResultTrigger();
        }

        protected override void OnDispose()
        {
            _monsterTrigger.Dispose();
            _monsterTrigger = null;
            _resultTrigger.Dispose();
            _resultTrigger = null;
        }

        public void InitTrigger()
        {
            if(_battleLogic.FightStartData.virtualFightId > 0)
            {
                _monsterTrigger = new VirtualFightMonsterTrigger();
            }
            else
            {
                _monsterTrigger = new NormalMonsterTrigger();
            }
            _monsterTrigger.Init(_battleLogic);

            _resultTrigger.Init(_battleLogic);
        }

        public void TryTriggerMonster()
        {
            _monsterTrigger.TryTrigger();
        }

        public void OnUpdate(Fix64 deltaTime)
        {
            _monsterTrigger.OnUpdate(deltaTime);
        }


        public LogicPetData BossData => _monsterTrigger.BossData;
        public Fix64 BossCurHp => _monsterTrigger.BossCurHp;
        public Fix64 BossMaxHp => _monsterTrigger.BossMaxHp;
        public bool HasBoss => _monsterTrigger.HasBoss;
        public bool HasMonsterLeft => _monsterTrigger.HasMonsterLeft();
        public int LeftMonsterCount => _monsterTrigger.LeftMonsterCount;
        public List<LogicPetData> AllMonsterDataList => _monsterTrigger.AllMonsterDataList;
        public List<LogicPetData> ReadyMonsterDataList => _monsterTrigger.ReadyMonsterDataList;
        public List<LogicPetData> BattleMonsterDataList => _monsterTrigger.BattleMonsterDataList;
    }
}
