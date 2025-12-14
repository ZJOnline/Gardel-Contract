using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;

public class Halo_TargetEnter : Halo_Base
{
    private static readonly Fix64 CHECK_INTERVAL = Fix64.One;
    private Fix64 _tick;
    private Dictionary<long, LogicLiveObject> _targetDic = new Dictionary<long, LogicLiveObject>();
    private List<LogicLiveObject> _removeList = new List<LogicLiveObject>();

    public override HaloType HaloType => HaloType.TargetEnter;

    protected override void OnInit()
    {
        _tick = Fix64.Zero;
    }

    protected override void OnDispose()
    {
        foreach (var target in _targetDic.Values)
        {
            foreach (var skillEffect in _skillEffectList)
            {
                skillEffect.Undo(Owner, target, 1);
            }
        }
        _targetDic.Clear();
        _removeList.Clear();
    }

    public override void OnUpdate(Fix64 deltaTime)
    {
        base.OnUpdate(deltaTime);
        _tick -= deltaTime;
        if (_tick <= Fix64.Zero)
        {
            _tick = CHECK_INTERVAL;
            List<LogicLiveObject> list = _ctrl.LogicLiveObject.BattleLogic.LogicObjectManager.GetLiveListInCircle(
                _ctrl.LogicLiveObject.LogicPos, _range,
                _ctrl.LogicLiveObject.Gid, _ctrl.LogicLiveObject.Camp,
                _campMask, true);
            list = list.ToList();
            _removeList = _targetDic.Values.ToList();
            for (int i = 0, count = list.Count; i < count; i++)
            {
                if (!CheckTargetCondition(list[i]))
                    continue;
                if (_targetDic.ContainsKey(list[i].Gid))
                {
                    _removeList.Remove(list[i]);
                }
                else
                {
                    if (_config.maxtargetnum <= 0 || _targetDic.Count < _config.maxtargetnum)
                    {
                        DoSkillEffectList(list[i], false);
                        _targetDic.Add(list[i].Gid, list[i]);
                    }
                }
            }
            for (int i = 0, count = _removeList.Count; i < count; i++)
            {
                UndoSkillEffectList(_removeList[i]);
                _targetDic.Remove(_removeList[i].Gid);
            }
        }
    }
}
