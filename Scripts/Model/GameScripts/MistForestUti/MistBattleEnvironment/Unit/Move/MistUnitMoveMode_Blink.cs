using GameClass;
using UnityEngine;
/// <summary>
/// 闪现
/// </summary>
public class MistUnitMoveMode_Blink : MistUnitMoveMode
{
    public override bool CanSelectUnderControl => true;

    protected override bool OnUpdate()
    {
        return true;
    }

    public void Blink(float distance)
    {
        var collider = Physics2D.OverlapBox(_host.UnityPosition + distance * _host.Toward, _host.RectSize, 0, _host.ObstructLayerMask);
        if (collider != null)
        {
            if (distance > 1)
                Blink(distance - 1);
            else
            {
                var hitRes = Physics2D.BoxCast(_host.UnityPosition, _host.RectSize, 0, _host.Toward, distance, _host.ObstructLayerMask);
                if (hitRes.collider == null)
                {
                    _host.UnityPosition += _host.Toward * distance;
                }
                else
                {
                    _host.UnityPosition += _host.Toward * hitRes.distance;
                }
            }
        }
        else
        {
            _host.UnityPosition = _host.UnityPosition + distance * _host.Toward;
        }
    }
}
