
using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicHaloCtrl : LiveObjectCtrlBase
{
    private List<Halo_Base> _haloList = new List<Halo_Base>();
    public LogicHaloCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    protected override void OnDispose()
    {
        for (int i = 0, count = _haloList.Count; i < count; i++)
        {
            _haloList[i].Dispose();
            HaloManager.Instance.Free(_haloList[i]);
        }
        _haloList.Clear();
    }


    protected override void OnUpdate(Fix64 deltaTime)
    {
        for (int i = 0, count = _haloList.Count; i < count; i++)
        {
            _haloList[i].OnUpdate(deltaTime);
        }
    }

    internal void AddHalo(int haloConfigId)
    {
        PetSkillHaloConfig haloConfig = HaloManager.Instance.GetConfig(haloConfigId);
        Halo_Base halo = HaloManager.Instance.Obtain((HaloType)haloConfig.type);
        halo.Init(this, haloConfig);
        _haloList.Add(halo);
    }

    internal void RemoveHalo(int haloConfigId)
    {
        for (var i = 0; i < _haloList.Count; i++)
        {
            if(_haloList[i].ConfigId == haloConfigId)
            {
                RemoveHalo(_haloList[i]);
                break;
            }
        }
    }

    internal void RemoveHalo(Halo_Base halo)
    {
        if (_haloList.Contains(halo))
        {
            _haloList.Remove(halo);
        }
        halo.Dispose();
        HaloManager.Instance.Free(halo);
    }

    internal List<Halo_Base> GetAllHalos()
    {
        return _haloList;
    }
}
