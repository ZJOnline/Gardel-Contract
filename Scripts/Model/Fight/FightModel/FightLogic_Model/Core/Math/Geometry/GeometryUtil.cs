using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public static class GeometryUtil
{
    /// <summary>
    /// 点是否在矩形中
    /// </summary>
    /// <param name="point"></param>
    /// <param name="startPos">矩形左侧中心点</param>
    /// <param name="endPos">矩形右侧中心点</param>
    /// <param name="zLength">矩形宽度</param>
    /// <returns></returns>
    public static bool IsPointInRectangle(FixVector3 point, FixVector3 startPos, FixVector3 endPos, Fix64 zLength)
    {
        if (EqualOnXZ(point, startPos) || EqualOnXZ(point, endPos))
            return true;
        if (startPos.z == endPos.z)
        {
            return IsPointInHRectangle(point, startPos, endPos, zLength);
        }
        else
        {
            FixVector2 p = FV3ToFV2(point);
            FixVector2 sp = FV3ToFV2(startPos);
            FixVector2 ep = FV3ToFV2(endPos);

            FixVector2 v1 = ep - sp;
            FixVector2 v2 = p - sp;
            Fix64 dotProduct = FixVector2.Dot(v1, v2);
            if (dotProduct < Fix64.Zero)//方向相反，在矩形之外
            {
                return false;
            }
            else
            {
                Fix64 sqrM1 = FixVector2.SqrMagnitude(v1);
                if(sqrM1 == Fix64.Zero)
                {
                    return false;
                }
                Fix64 sqrM2 = FixVector2.SqrMagnitude(v2);
                Fix64 sqrProjection = dotProduct * dotProduct / sqrM1;
                if (sqrProjection > sqrM1)//投影大于矩形长度，在矩形之外
                {
                    return false;
                }
                else
                {
                    Fix64 halfWidth = zLength / 2;
                    if (sqrM2 <= sqrProjection)
                    {
                        return true;
                    }
                    else
                    {
                        Fix64 sqrDistance = sqrM2 - sqrProjection;
                        return sqrDistance <= halfWidth * halfWidth;
                    }
                }
            }
        }
    }

    public static bool IsPointInHRectangle(FixVector3 point, FixVector3 startPos, FixVector3 endPos, Fix64 zLength)
    {
        if (startPos.x == endPos.x)
        {
            return point.x == startPos.x;
        }

        Fix64 minX;
        Fix64 maxX;
        if (startPos.x > endPos.x)
        {
            minX = endPos.x;
            maxX = startPos.x;
        }
        else
        {
            minX = startPos.x;
            maxX = endPos.x;
        }

        Fix64 halfWidth = zLength / 2;
        Fix64 minZ = startPos.z - halfWidth;
        Fix64 maxZ = startPos.z + halfWidth;

        return IsPointInHRectangle(point.x, point.z, minX, maxX, minZ, maxZ);
    }

    /// <summary>
    /// 点是否在水平矩形中
    /// </summary>
    /// <returns></returns>
    public static bool IsPointInHRectangle(Fix64 x, Fix64 z, Fix64 minX, Fix64 maxX, Fix64 minZ, Fix64 maxZ)
    {
        return x >= minX && x <= maxX && z >= minZ && z <= maxZ;
    }

    public static FixVector2 FV3ToFV2(FixVector3 fv3)
    {
        return new FixVector2(fv3.x, fv3.z);
    }

    public static bool EqualOnXZ(FixVector3 fv3A, FixVector3 fv3B)
    {
        return fv3A.x == fv3B.x && fv3A.z == fv3B.z;
    }
}
