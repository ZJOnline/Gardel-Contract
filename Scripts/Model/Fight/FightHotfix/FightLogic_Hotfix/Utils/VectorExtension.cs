using ETModel.Proto;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public static class VectorExtension
{
    /// <summary>
    /// 定点数向量转战斗协议向量
    /// </summary>
    /// <returns></returns>
    public static FightVector FixVToFightV(this FixVector3 fixV)
    {
        FightVector fightV = new FightVector();
        fightV.X = (float)fixV.x;
        fightV.Y = (float)fixV.z;
        return fightV;
    }

    public static FixVector3 FightVToFixV(this FightVector fightV)
    {
        return new FixVector3((Fix64)fightV.X, Fix64.Zero, (Fix64)fightV.Y);
    }
}
