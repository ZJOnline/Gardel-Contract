using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BulletDeathCtrl : LogicBulletCtrlBase
{
    private BulletEventDeath _eventDeath;

    public override void OnInitialize(LogicBullet bullet, IBulletEvent bulletEvent)
    {
        base.OnInitialize(bullet, bulletEvent);
        _eventDeath = bulletEvent as BulletEventDeath;
    }

    public bool Process()
    {
        if (_eventDeath.deathType == BulletDeathType.Bounce)
        {
            return ProcessBounce(_eventDeath.deathParam as BulletDeathParam_Bounce);
        }
        return false;
    }


    private bool ProcessBounce(BulletDeathParam_Bounce paramBounce)
    {
        // 检测弹射次数
        if (paramBounce.maxTimes <= 0)
            return false;

        // 检测弹射次数上限
        if (_bullet.BulletData.bounceCounter >= paramBounce.maxTimes)
            return false;

        //标记当前目标
        if (_bullet.BulletData.target == null)
            return false;
        _bullet.MarkBounceTarget(_bullet.BulletData.target.Gid);

        var target = FindBounceTarget(paramBounce);
        //找不到目标，跳出反弹
        if (target == null)
            return false;

        ////子弹反弹发射
        //_bullet.BulletData.bounceCounter++;
        //_bullet.BulletData.target = target;
        //return true;


        LogicBulletData logicBulletData = _bullet.BulletData;
        logicBulletData.bounceCounter = _bullet.BulletData.bounceCounter + 1;
        logicBulletData.target = target;

        LogicBullet newBullet = _bullet.BattleLogic.CreateLogicObject(logicBulletData) as LogicBullet;
        _bullet.CopyHitRecordTo(newBullet);
        _bullet.CopyBounceDataTo(newBullet);
        newBullet.LogicPos = _bullet.LogicPos;
        return false;
    }

    private LogicLiveObject FindBounceTarget(BulletDeathParam_Bounce bounceParam)
    {
        // 索敌
        Fix64 bounceSeekRange = (Fix64)bounceParam.seekRange;
        var targetList = _bullet.BattleLogic.LogicObjectManager.GetLiveListInCircle(
            _bullet.LogicPos,
            bounceSeekRange,
            _bullet.Caster.Gid,
            _bullet.Caster.Camp,
            TARGET_CAMP_TYPE.All,
            _bullet.skillConfig.nothitbasement);
        targetList = SkillSeekTargetUtil.SeekSkillTargets(_bullet.Caster, targetList, _bullet.BulletData.skillInfo.seekTargetInfo);
        if (targetList == null)
            return null;

        LogicLiveObject target = null;
        // 未弹射
        for (int i = 0; i < targetList.Count; i++)
        {
            var item = targetList[i];
            if (!_bullet.HasBounceMark(item.Gid))
            {
                target = item;
                break;
            }
        }

        // 清除标记弹射目标，进行新一轮弹射索敌
        if (bounceParam.clearMark && target == null)
        {
            _bullet.ClearBounceMark();
            _bullet.ClearHitRecord();
            for (int i = 0; i < targetList.Count; i++)
            {
                var item = targetList[i];
                if (item.Gid != _bullet.BulletData.target.Gid)
                {
                    target = item;
                    break;
                }
            }
        }

        return target;
    }
}
