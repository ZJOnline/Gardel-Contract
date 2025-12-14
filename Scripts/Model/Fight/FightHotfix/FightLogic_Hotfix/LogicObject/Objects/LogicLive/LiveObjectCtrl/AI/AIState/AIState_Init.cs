using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState
{
    public class AIState_Init : State<LogicLiveObject>
    {
        private FixVector3 _pathGap = FixVector3.Zero;
        public AIState_Init(LogicLiveObject owner) : base(owner)
        {
        }

        public override void OnEnter(object param)
        {
            base.OnEnter(param);
            if(Owner.IsSkillExecuting)
            {
                FSM.ForceChangeState<AIState_Attack>();
                return;
            }
                
            SkillReleaseData skillReleaseData = Owner.ChooseAvaiableSkill();
            //无可用技能
            if (skillReleaseData == null)
            {
                if (Owner.CanPath)
                {
                    LogicBasement logicBasement = SelectTargetBasement();
                    if (logicBasement == null || !logicBasement.IsSelectable)//sb了
                    {
                        FSM.ForceChangeState<AIState_Idle>();
                    }
                    else//往敌方基地跑哇
                    {
                        PathToTarget(logicBasement);
                    }
                }
                else
                {
                    FSM.ForceChangeState<AIState_Idle>();
                }
            }
            else
            {
                LogicLiveObject target = Owner.GetAggroTarget();//优先选择仇恨目标
                if (target == null)
                {
                    target = Owner.BattleLogic.LogicObjectManager.SeekSkillTarget(Owner, skillReleaseData.logicSkill.SkillInfo, true);
                }

                if (target != null)
                {
                    //能移动时，即使基地在攻击范围内，也优先寻找其他目标
                    if (target.LogicObjectType == LogicObjectType.Basement && target != skillReleaseData.target && Owner.CanPath)
                    {
                        PathToTarget(skillReleaseData.target);
                    }
                    else
                    {
                        //距离合适，放技能哇
                        //目标可能在一帧内跑掉咯，所以立即释放技能
                        SkillReleaseData data = new SkillReleaseData();
                        data.logicSkill = skillReleaseData.logicSkill;
                        data.target = target;
                        AttackTarget(data);
                    }
                }
                else if (Owner.CanPath)
                {
                    //目标太远，往目标跑哇
                    PathToTarget(skillReleaseData.target);
                }
                else
                {
                    FSM.ForceChangeState<AIState_Idle>();
                }
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void Update()
        {
            base.Update();
        }

        private LogicBasement SelectTargetBasement()
        {
            if (Owner.HasSpecialState(FightSpecialStateEnum.Enchantment))
            {
                return Owner.BattleLogic.GetBasement(Owner.Camp);
            }
            else
            {
                return Owner.BattleLogic.GetEnemyBasement(Owner.Camp);
            }
        }

        private void PathToTarget(LogicLiveObject target)
        {
            if (target.LogicObjectType == LogicObjectType.Basement)
            {
                PathToBasement(target);
            }
            else
            {
                PathToPet(target);
            }
        }

        private void PathToBasement(LogicLiveObject target)
        {
            FSM.ForceChangeState<AIState_Path>(target.LogicPos);
        }

        private void PathToPet(LogicLiveObject target, Fix64 gap = default)
        {
            if (gap == default)
            {
                gap = target.RangeRadias + Owner.RangeRadias;
            }
            if (Owner.LogicPosX <= target.LogicPosX)
            {
                _pathGap.x = gap * -1;
            }
            else
            {
                _pathGap.x = gap;
            }
            FSM.ForceChangeState<AIState_Path>(target.LogicPos + _pathGap);
        }

        private void AttackTarget(SkillReleaseData data)
        {
            //if (data.target != Owner && FSM.PreviousState is AIState_Attack)
            //{
            //    Fix64 skillRange = (Fix64)data.logicSkill.SkillInfo.skillRange;
            //    if (skillRange > Fix64.Zero)
            //    {
            //        Fix64 gap = Fix64.Min(skillRange, (Owner.RangeRadias + data.target.RangeRadias));
            //        var distance = FixVector3.Distance(Owner.LogicPos, data.target.LogicPos);
            //        if (distance < gap)
            //        {
            //            PathToPet(data.target, gap);
            //            return;
            //        }
            //    }
            //}
            FSM.ForceChangeState<AIState_Attack>(data);
        }
    }
}
