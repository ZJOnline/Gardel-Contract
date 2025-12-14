using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using GameClass.Effect;
using UnityEngine;

public class DepthControl : ITimer
{
    private I3DPos _owner;
    private EffectDepthType _depthType;
    private Renderer[] _renderers;
    private int _curDepth;
    private int _preDepth;
    private bool _isDone;
    public void SetDepth(Renderer[] renderers, EffectDepthType depthType, I3DPos owner)
    {
        _isDone = false;
        _renderers = renderers;
        _depthType = depthType;
        _owner = owner;

        if(_owner == null)
        {
            switch (_depthType)
            {
                case EffectDepthType.Bottom:
                    DoSetDepth(DepthConst.BottomEffect);
                    break;
                case EffectDepthType.Top:
                    DoSetDepth(DepthConst.TopEffect);
                    break;
            }
        }
        else
        {
            TimerManager.Instance.AddUpdateAction(this, OnUpdate);
            _curDepth = GetDepthByOwner();
            DoSetDepth(_curDepth);
        }
    }

    public void Disable()
    {
        _renderers = null;
        _owner = null;
        TimerManager.Instance.RemoveUpdateAction(this, OnUpdate);
    }

    private void OnUpdate()
    {
        if (_owner != null)
        {
            if (Time.frameCount % 6 == 0)
            {
                _curDepth = GetDepthByOwner();
                if (_curDepth != _preDepth || !_isDone)
                {
                    _isDone = true;
                    DoSetDepth(_curDepth);
                    _preDepth = _curDepth;
                }
            }
        }
    }

    private int GetDepthByOwner()
    {
        switch (_depthType)
        {
            case EffectDepthType.Bottom:
                return DepthConst.BottomEffect + _owner.GetLayerBaseDepth();
            case EffectDepthType.Top:
                return DepthConst.TopEffect + _owner.GetLayerBaseDepth();
            case EffectDepthType.Normal:
                return _owner.GetDepth();
        }
        return 0;
    }

    private void DoSetDepth(int depth)
    {
        if (_renderers != null && _renderers.Length > 0)
        {
            foreach (var renderer in _renderers)
            {
                renderer.sortingOrder = depth;
            }
        }
    }
}
