using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Core.FSM;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.AI.AIState;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class AIState_Fear : State<LogicLiveObject>
{
    private Fix64 _runRadiuas;
    private Fix64 _addSpeed;
    private Fix64 _minX;
    private Fix64 _maxX;
    private Fix64 _minZ;
    private Fix64 _maxZ;
    public AIState_Fear(LogicLiveObject owner) : base(owner)
    {
        _runRadiuas = LogicConfigManager.Instance.GameConfig.fearrunradius;
        _addSpeed = LogicConfigManager.Instance.GameConfig.fearaddspeed;
    }

    public override void OnEnter(object param)
    {
        base.OnEnter(param);
        Owner.StopPath();
        Owner.ChangeAttribute(AttributeEnum.Speed, _addSpeed, AttrParamEnum.Value2);
        _minX = Owner.LogicPosX - _runRadiuas;
        _maxX = Owner.LogicPosX + _runRadiuas;
        _minZ = Owner.LogicPosZ - _runRadiuas;
        _maxZ = Owner.LogicPosZ + _runRadiuas;
    }

    public override void OnExit()
    {
        base.OnExit();
        Owner.ChangeAttribute(AttributeEnum.Speed, -_addSpeed, AttrParamEnum.Value2);
    }

    public override void Update()
    {
        base.Update();
        if (!Owner.HasSpecialState(FightSpecialStateEnum.Fear))
        {
            FSM.ForceChangeState<AIState_Init>();
        }
        else if (!Owner.IsPathing)
        {
            var newPos = new FixVector3(Owner.BattleLogic.Random.Range(_minX, _maxX), Fix64.Zero, Owner.BattleLogic.Random.Range(_minZ, _maxZ));
            Owner.PathTo(newPos);
        }
    }
}
