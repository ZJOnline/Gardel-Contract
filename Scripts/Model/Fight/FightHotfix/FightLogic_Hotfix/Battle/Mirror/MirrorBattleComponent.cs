using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
/// <summary>
/// 右边阵营镜像处理工具类
/// </summary>
public class MirrorBattleComponent : BattleComponentBase
{
    public int GetMirrorSign(CampEnum camp)
    {
        return camp == CampEnum.Blue ? 1 : -1;
    }

    /// <summary>
    /// 获取镜像坐标
    /// </summary>
    /// <param name="xPos"></param>
    /// <returns></returns>
    private Fix64 GetMirrorPos(Fix64 xPos)
    {
        return _battleLogic.PathContext.EndPosX - (xPos - _battleLogic.PathContext.StartPosX);
    }

    public Fix64 GetMirrorPosByCamp(Fix64 xPos, CampEnum camp)
    {
        if (camp == CampEnum.Blue)
        {
            return xPos;
        }
        else
        {
            return GetMirrorPos(xPos);
        }
    }

    public bool IsGreaterByCamp(CampEnum camp, Fix64 xPos1, Fix64 xPos2)
    {
        if (camp == CampEnum.Blue)
        {
            return xPos1 > xPos2;
        }
        else
        {
            return xPos1 < xPos2;
        }
    }

    public bool IsGreaterByCamp(CampEnum camp, int xPos1, int xPos2)
    {
        if (camp == CampEnum.Blue)
        {
            return xPos1 > xPos2;
        }
        else
        {
            return xPos1 < xPos2;
        }
    }

    public bool IsGreaterBySelfCamp(Fix64 xPos1, Fix64 xPos2)
    {
        CampEnum selfCamp = _battleLogic.SelfCamp;
        return IsGreaterByCamp(selfCamp, xPos1, xPos2);
    }

    public Fix64 Add(CampEnum camp, Fix64 value1, Fix64 value2)
    {
        int sign = GetMirrorSign(camp);
        value1 += value2 * sign;
        return value1;
    }
}
