using ETModel.Proto;
using GameClass;
using UnityEngine;
/// <summary>
/// 快照数据移动（其他玩家）
/// </summary>
public class MistUnitMoveMode_Shadow : MistUnitMoveMode
{
    private float _shadowMoveTime;
    private Vector2 _startPos;
    private Vector2 _shadowPos;
    private Vector2 _shadowDirect;
    private bool _isStart;

    public override bool CanSelectUnderControl => true;

    public override void Dismiss()
    {
        _isStart = false;
        _shadowMoveTime = default;
        _startPos = default;
        _shadowPos = default;
        _shadowDirect = default;
        base.Dismiss();
    }

    protected override bool OnUpdate()
    {
        if (_isStart)
        {
            _shadowMoveTime += Time.deltaTime;
            _host.Toward = Vector2.MoveTowards(_host.Toward, _shadowDirect, 0.1f);
            //0.1秒内完成这个状态快照采样点移动()
            _host.Position = Vector2.Lerp(_startPos, _shadowPos, _shadowMoveTime / MistBattleEnvironment.SNAPSHOT_SEND_INTERVAL);
        }
        return false;
    }

    public void SetSnapShot(UnitSnapShot snap)
    {
        _isStart = true;
        _shadowMoveTime = 0;
        _startPos = _host.Position;
        _shadowPos = snap.Pos.ToVector2();
        _shadowDirect = snap.Toward.ToVector2();
        _isMoving = snap.IsMoving;
    }
}
