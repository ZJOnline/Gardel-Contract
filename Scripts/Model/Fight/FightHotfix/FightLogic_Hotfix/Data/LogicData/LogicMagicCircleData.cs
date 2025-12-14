using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicMagicCircleData : LogicDataBase
{
    public int skillId;
    public int skillLv;
    public LogicLiveObject caster;
    public MagicCircleInfo circleInfo;
    /// <summary>
    /// 固定位置
    /// </summary>
    public FixVector3? fixedLocation;
    public override LogicObjectType type => LogicObjectType.MagicCircle;
}
