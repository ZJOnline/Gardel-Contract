using GameClass;
using System;
using UnityEngine;
public enum MistMoveAbortReason
{
    None,
    MoveModeChange,
    PositionChange,
    Blink,
    Recall,
}

public interface IMistUnitMoveMode
{
    void Reactive(MovableUnit movableUnit, Action<Vector2> onCheckTouch, Func<Vector2, Vector2, float, (Vector2, bool)> onMoveCheckObstruct);
    void Dismiss();
    bool Update();
    void Abort(MistMoveAbortReason reason);

    bool IsFinish { get; }
    bool IsMoving { get; }
    float FrictionFactor { get; set; }
    bool CanSelectUnderControl { get; }
}


public abstract class MistUnitMoveMode : IMistUnitMoveMode
{
    protected MovableUnit _host;
    protected bool _isMoving;
    protected Action<Vector2> _onCheckTouch;
    protected Func<Vector2, Vector2, float, (Vector2, bool)> _onMoveCheckObstruct;
    public bool IsFinish { private set; get; }

    public virtual void Reactive(MovableUnit movableUnit, Action<Vector2> onCheckTouch, Func<Vector2, Vector2, float, (Vector2, bool)> onMoveCheckObstruct)
    {
        _host = movableUnit;
        _onCheckTouch = onCheckTouch;
        _onMoveCheckObstruct = onMoveCheckObstruct;
    }
    public virtual void Dismiss()
    {
        _host = null;
    }

    public bool Update()
    {
        IsFinish = OnUpdate();
        return IsFinish;
    }

    protected abstract bool OnUpdate();

    protected virtual bool MoveCheckObstructBySpeed(Vector2 direct, float speed)
    {
        return MoveCheckObstructByDistance(direct, speed * Time.deltaTime);
    }

    protected virtual bool MoveCheckObstructByDistance(Vector2 direct, float distance)
    {
        var result = _onMoveCheckObstruct(direct, _host.UnityPosition, distance);
        var position = result.Item1;
        _host.UnityPosition = position;
        _onCheckTouch.Invoke(position);
        return result.Item2;
    }

    public virtual void Abort(MistMoveAbortReason reason)
    {
    }

    public virtual float FrictionFactor
    {
        get => 0;
        set { }
    }

    public bool IsMoving => _isMoving;

    public virtual bool CanSelectUnderControl => false;
}
