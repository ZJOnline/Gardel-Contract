using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;

public class BuffFuncView_SoulChain : BuffFuncView_Base
{
    protected BuffFunc_SoulChain _soulChain;
    private FightEffect _effectConfig;
    private LineEffect _line;
    private UnitLive _targetUnit;
    protected override void OnInit()
    {
        _soulChain = _buffBase.BuffFunc as BuffFunc_SoulChain;
        int effectConfigId = (int)_soulChain.Args[1];
        _effectConfig = LogicConfigManager.Instance.FightEffect_id[effectConfigId];
    }
    protected override void OnDispose()
    {
        DisposeLine();
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        UpdateLine();
    }

    private void CreateLine()
    {
        if(_line == null)
        {
            LineEffectData data = new LineEffectData();
            data.owner = _ctrl.UnitLive;
            data.effectName = _effectConfig.name;
            _line = new LineEffect();
            _line.SetData(data);
            _targetUnit = UnitManager.Instance.GetUpdateUnit(_soulChain.Target.Gid) as UnitLive;
        }
    }

    private void DisposeLine()
    {
        if(_line != null)
        {
            _line.Dispose();
            _line = null;
            _targetUnit = null;
        }
    }

    private void UpdateLine()
    {
        if (_soulChain.Target == null || (_targetUnit != null && _soulChain.Target.Gid != _targetUnit.Gid))
        {
            DisposeLine();
            return;
        }
        else
        {
            CreateLine();
        }
        _line.Update(_targetUnit.GetHitPoint().position, _ctrl.UnitLive.GetHitPoint().position);
    }
}
