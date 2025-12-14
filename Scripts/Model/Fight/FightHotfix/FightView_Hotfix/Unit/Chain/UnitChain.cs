using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using UnityEngine;

public class UnitChain : UnitBase
{
    private LogicChain _logicChain;
    private LineEffect _line;
    private UnitLive _src;
    private UnitLive _tar;
    public UnitChain(UnitType unitType) : base(unitType)
    {
    }

    protected override void OnDispose()
    {
        _logicChain = null;
        _line.Dispose();
        _line = null;
        base.OnDispose();
    }

    protected override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        UpdateLine(deltaTime);
    }

    protected override void OnSetData(LogicObjectBase logicObject)
    {
        _logicChain = logicObject as LogicChain;
        _src = UnitManager.Instance.GetUpdateUnit(_logicChain.Caster.Gid) as UnitLive;
        _tar = UnitManager.Instance.GetUpdateUnit(_logicChain.ChainData.target.Gid) as UnitLive;
        InitEffect();
    }

    private void InitEffect()
    {
        LineEffectData data = new LineEffectData();
        data.effectName = _logicChain.ChainData.chainInfo.chainFxName;
        data.owner = UnitManager.Instance.GetUpdateUnit(_src.Gid) as UnitLive;
        _line = new LineEffect();
        _line.SetData(data);
    }

    private void UpdateLine(float deltaTime)
    {
        int sign = _src.LogicLiveObject.Forward == FaceDir.Right ? 1 : -1;
        var initPosOffset = new Vector3(_logicChain.ChainData.chainInfo.initRelaPos.x * sign, _logicChain.ChainData.chainInfo.initRelaPos.y);
        var srcPos = _src.Position + initPosOffset;
        if(_logicChain.IsChain)
        {
            _line.Update(srcPos, _tar.GetHitPoint().position);
        }
        else
        {
            Vector3 offset = _tar.HitPos3D - Position3D;
            float distance = Vector3.Distance(_tar.HitPos3D, Position3D);
            float moveStep = deltaTime * _logicChain.ChainData.chainInfo.speed;
            if (distance > moveStep)
            {
                SetPosition3D(Position3D + Vector3.Normalize(offset) * moveStep);
            }
            else
            {
                SetPosition3D(_tar.HitPos3D);
            }
            _line.Update(srcPos, Position);
        }
    }
}
