using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.FSM;
using GameClass;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    #region AI
    public abstract class GoblinAIBase
    {
        protected GoblinUnit _goblinUnit;
        protected StateMachine _sm;
        private IState _curState;


        protected abstract void InitSM();
        public GoblinAIBase(GoblinUnit goblinUnit)
        {
            _goblinUnit = goblinUnit;
            InitSM();
        }

        public void Dispose()
        {
            _sm.Destroy();
            _sm = null;
            _goblinUnit = null;
            _curState = null;
        }

        public void OnUpdate()
        {
            _sm.Update();
            SelectSayWordConfig();
        }

        private void SelectSayWordConfig()
        {
            if (_curState != _sm.CurrentState)
            {
                _curState = _sm.CurrentState;
                int wordId = 0;
                switch (_curState)
                {
                    case GoblinAIState_Empty _:
                    case GoblinAIState_Idle _:
                    case GoblinAIState_Guard _:
                        wordId = _goblinUnit.GoblinConfig.idleword;
                        break;
                    case GoblinAIState_Escape _:
                        wordId = _goblinUnit.GoblinConfig.escapeword;
                        break;
                    case GoblinAIState_QuickEscape _:
                        wordId = _goblinUnit.GoblinConfig.quickescapeword;
                        break;
                    case GoblinAIState_Dead _:
                        wordId = _goblinUnit.GoblinConfig.deadword;
                        break;
                }
                if (_curState is GoblinAIState_QuickEscape)
                {
                    MistBattleEnvironment.Instance.LocalPlayer?.AutoSay(wordId);
                }
                else
                {
                    _goblinUnit.AutoSay(wordId);
                    MistBattleEnvironment.Instance.LocalPlayer?.AutoSay(0);
                }
            }
        }

        public void DoQuickEscape()
        {
            _sm.ForceChangeState<GoblinAIState_QuickEscape>();
        }

        public void DoDead()
        {
            _sm.ForceChangeState<GoblinAIState_Dead>();
        }

        public bool CheckCurState<T>() where T : IState
        {
            return _sm.CheckCurrentState<T>();
        }
    }

    public class GoblinAINormal : GoblinAIBase
    {
        public GoblinAINormal(GoblinUnit goblinUnit) : base(goblinUnit)
        {
        }

        protected override void InitSM()
        {
            _sm = new StateMachine(true, name: "GoblinAINormal");
            List<IState> list = new List<IState>();
            list.Add(new GoblinAIState_Guard(_goblinUnit));
            list.Add(new GoblinAIState_Escape(_goblinUnit));
            list.Add(new GoblinAIState_QuickEscape(_goblinUnit));
            list.Add(new GoblinAIState_Idle(_goblinUnit));
            list.Add(new GoblinAIState_Dead(_goblinUnit));
            _sm.Init<GoblinAIState_Guard>(list);
        }
    }

    public class GoblinAINewbee : GoblinAIBase
    {
        public GoblinAINewbee(GoblinUnit goblinUnit) : base(goblinUnit)
        {
        }

        protected override void InitSM()
        {
            _sm = new StateMachine(name: "GoblinAINeebee");
            List<IState> list = new List<IState>();
            list.Add(new GoblinAIState_Empty(_goblinUnit));
            list.Add(new GoblinAIState_QuickEscape(_goblinUnit));
            list.Add(new GoblinAIState_Dead(_goblinUnit));
            _sm.Init<GoblinAIState_Empty>(list);
        }
    }
    #endregion

    #region State
    public class GoblinAIState_Base : State<GoblinUnit>
    {
        private const float GuardDistance = 3;
        protected PlayerUnit LocalPlayer => MistBattleEnvironment.Instance.LocalPlayer;

        public GoblinAIState_Base(GoblinUnit owner) : base(owner)
        {
        }

        protected bool IsInGuardRange()
        {
            return Vector2.Distance(LocalPlayer.Position, Owner.Position) <= GuardDistance;
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);

        }

        public override void Update()
        {
            base.Update();
        }
    }

    public class GoblinAIState_Empty : GoblinAIState_Base
    {
        public GoblinAIState_Empty(GoblinUnit owner) : base(owner)
        {
        }
    }

    public class GoblinAIState_Guard : GoblinAIState_Base
    {
        public GoblinAIState_Guard(GoblinUnit owner) : base(owner)
        {
        }

        public override void Update()
        {
            base.Update();
            bool needCheck = Time.frameCount % 10 == 0;
            if (!needCheck)
                return;
            if (IsInGuardRange())
            {
                FSM.PendingChangeState<GoblinAIState_Escape>();
            }
        }
    }


    public class GoblinAIState_Escape : GoblinAIState_Base
    {
        public GoblinAIState_Escape(GoblinUnit owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            StartEscape();
        }

        public override void Update()
        {
            base.Update();
            if (!Owner.IsMoving)
            {
                if (IsInGuardRange())
                {
                    StartEscape();
                }
                else
                {
                    FSM.PendingChangeState<GoblinAIState_Guard>();
                }
            }
        }

        private void StartEscape()
        {
            var isSucc = SelectTargetPos(out Vector2Int selectGridPos);
            if (isSucc)
            {
                Owner.PathToByAStar(selectGridPos);
            }
            else
            {
                FSM.PendingChangeState<GoblinAIState_Idle>();
            }
        }

        private bool SelectTargetPos(out Vector2Int selectGridPos)
        {
            bool isSelect = false;
            float distance = 0;
            selectGridPos = Vector2Int.zero;
            Vector2Int gridPos = MistUnit.LogicPos2GridPos(Owner.Position);
            for (var i = -1; i <= 1; i++)
            {
                for (var j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                        continue;
                    Vector2Int targetGridPos = new Vector2Int(gridPos.x + i, gridPos.y + j);
                    if (MistBattleEnvironment.Instance.IsNeighbourNodeWalkable(gridPos, targetGridPos))
                    {
                        isSelect = true;
                        float newDistance = SimpleDistance(LocalPlayer.Position, MistUnit.GridPos2LogicPos(targetGridPos));
                        if (newDistance > distance)
                        {
                            selectGridPos = targetGridPos;
                            distance = newDistance;
                        }
                    }
                }
            }
            return isSelect;
        }

        private float SimpleDistance(Vector2 pos1, Vector2 pos2)
        {
            return Mathf.Abs(pos2.x - pos1.x) + Mathf.Abs(pos2.y - pos1.y);
        }
    }

    public class GoblinAIState_QuickEscape : GoblinAIState_Base
    {
        private const float SPEED_UP = 10;
        private const float TOTAL_DELAY_FRAME = 5;
        private float _delayFrame;
        public GoblinAIState_QuickEscape(GoblinUnit owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            _delayFrame = TOTAL_DELAY_FRAME;
            Owner.MoveSpeedFactor *= SPEED_UP;
            PathToRandomPos();
        }

        public override void OnExit()
        {
            base.OnExit();
            Owner.MoveSpeedFactor /= SPEED_UP;
        }

        public override void Update()
        {
            base.Update();
            if (_delayFrame > 0)
            {
                _delayFrame--;
                return;
            }
            if (!Owner.IsMoving)
            {
                if (Owner.IsNewbee)
                {
                    FSM.PendingChangeState<GoblinAIState_Empty>();
                }
                else
                {
                    FSM.PendingChangeState<GoblinAIState_Guard>();
                }
            }
        }

        private void PathToRandomPos()
        {
            Vector2Int randomPos = GetRandomPos();
            Owner.PathToByLine(randomPos);
        }

        private Vector2Int GetRandomPos()
        {
            var config = Owner.GoblinConfig;
            var index = UnityEngine.Random.Range(0, config.escapepos.Count);
            var pos = config.escapepos[index];
            return new Vector2Int(pos[0], pos[1]);
        }
    }

    public class GoblinAIState_Idle : GoblinAIState_Base
    {
        public GoblinAIState_Idle(GoblinUnit owner) : base(owner)
        {
        }

        public override void Update()
        {
            base.Update();
            if (Time.frameCount % 20 == 0)
            {
                FSM.PendingChangeState<GoblinAIState_Guard>();
            }
        }
    }

    public class GoblinAIState_Dead : GoblinAIState_Base
    {
        public GoblinAIState_Dead(GoblinUnit owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            Owner.AbortMove(MistMoveAbortReason.None);
        }
    }
    #endregion
}