using FightLogic_Hotfix.Scripts.LogicObject;

public class UnitMagicCircle : UnitBase
{
    private LogicMagicCircle _logicMagicCircle;
    private Effect _effect;
    public UnitMagicCircle(UnitType unitType) : base(unitType)
    {
    }

    protected override void OnSetData(LogicObjectBase logicObject)
    {
        _logicMagicCircle = logicObject as LogicMagicCircle;
        CreatEffect();
    }

    protected override void OnDispose()
    {
        _logicMagicCircle = null;
        DisposeEffect();
        base.OnDispose();
    }

    private void CreatEffect()
    {
        _effect = EffectUtil.CreateFollowEffect(_logicMagicCircle.Gid, _logicMagicCircle.Caster.Gid, _logicMagicCircle.MagicCircleData.circleInfo.effectInfo);
    }

    private void DisposeEffect()
    {
        if (_effect != null)
        {
            _effect.OnDispose();
            _effect = null;
        }
    }
}
