using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

[SkillEffect(SkillEffectType.Buff)]
public class SkillEffect_Buff : SkillEffectBase
{
    private int _buffId;
    //private Fix64 _debuffHitRate;
    private int _buffCount;
    private bool _isRecordHitCount;

    protected override void OnInit()
    {
        _buffId = (int)_args[2];
        //_debuffHitRate = (Fix64)_args[3];
        _buffCount = _args.Count > 4 ? (int)_args[4] : 1;
        _isRecordHitCount = _args.Count > 5 ? (int)_args[5] == 1 : false;
    }

    protected override void OnDo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count, SkillEffectParam param)
    {
        BuffConfig buffConfig = BuffManager.Instance.GetBuffConfig(_buffId);
        if (buffConfig == null)
        {
            Log.Error("Buff配置不存在：" + _buffId);
            return;
        }
        BuffProcessor.AttachBuff(target, _buffId, attacker, _buffCount * count);
    }

    protected override void OnUndo(LogicLiveObject target, LogicLiveObject attacker, LogicLiveObject defender, int count)
    {
        target.RemoveBuffByAttacker(attacker, _buffId, _buffCount * count);
    }

    protected override void OnDispose()
    {

    }

    public override bool IsRecordHitCount => _isRecordHitCount;
}
