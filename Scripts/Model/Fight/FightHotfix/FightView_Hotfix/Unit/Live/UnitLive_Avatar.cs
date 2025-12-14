using UnityEngine;

public partial class UnitLive
{
    public Transform GetEffectPoint(int effectPointId)
    {
        Transform point = null;
        if (effectPointId == -2)
        {
            return GetHudPoint();
        }
        else if (effectPointId == -1)
        {
            return GetHitPoint();
        }
        else
        {
            if (_avatarCtrl != null)
            {
                point = _avatarCtrl.GetPoint(effectPointId);
            }
            if (point == null)
            {
                point = Transform;
            }
        }
        return point;
    }

    public bool IsPointFollowBoneScale(int effectPointId)
    {
        if (_avatarCtrl != null)
        {
            return _avatarCtrl.IsPointFollowBoneScale(effectPointId);
        }
        return false;
    }

    public Transform GetHitPoint()
    {
        Transform point = null;
        if (_avatarCtrl != null)
        {
            point = _avatarCtrl.GetHitPoint();
        }
        if (point == null)
        {
            point = GetEffectPoint(0);
        }
        return point;
    }

    public Transform GetHudPoint()
    {
        Transform point = null;
        if (_avatarCtrl != null)
        {
            point = _avatarCtrl.GetHudPoint();
        }
        if (point == null)
        {
            point = GetEffectPoint(0);
        }
        return point;
    }

    public void SetMatFlash(int mainType, int type, float duration, bool autoRecover, object data = null)
    {
        _avatarCtrl?.SetMatFlash(mainType, type, duration, autoRecover, data);
    }

    public void StopMatFlash(int mainType, int type)
    {
        _avatarCtrl?.StopMatFlash(mainType, type);
    }

    public void ReserveBulletNumChange()
    {
        if (_avatarCtrl != null)
        {
            ReserveBulletData data = LogicLiveObject.ExtDataCenter.GetData<ReserveBulletData>();
            for (var i = 0; i < data.MaxNum; i++)
            {
                _avatarCtrl.SetSlotGroupVisible(i + 1, i < data.CurNum);
            }
        }
    }
}
