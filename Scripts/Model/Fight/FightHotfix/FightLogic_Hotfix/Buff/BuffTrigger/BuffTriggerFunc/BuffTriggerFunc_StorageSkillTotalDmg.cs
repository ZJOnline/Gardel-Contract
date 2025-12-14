using ETModel;
using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerFunc_StorageSkillTotalDmg : BuffTriggerFunc_Base
{
    protected override void OnInit()
    {
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        Fix64 totalDmg = Fix64.Zero;
        ComputeContext context = _context.computeContext;
        if (context == null)
        {
            Log.Error($"Buff触发器配置错误，此触发效果的触发时机只能是10。BuffId：{_buffBase.BuffConfigId}, 触发器Id：{_buffTrigger.Config.triggerid}, 效果类型：{_type}。");
        }
        else
        {
            for (var i = 0; i < context.skillResult.Count; i++)
            {
                totalDmg += context.skillResult[i].finalDamage;
            }
            _buffBase.StorageContext.AddTogetherValue(StorageValueType.Damage, totalDmg);
        }
    }
}
