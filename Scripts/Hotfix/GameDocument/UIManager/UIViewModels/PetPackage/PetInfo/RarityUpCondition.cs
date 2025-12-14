using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum RarityUpConditionType
{
    /// <summary>
    /// 固定条件为宠物id {id,品质,数量}
    /// </summary>
    FixedPetId = 100,
    /// <summary>
    /// 固定条件为品质 {品质,数量,族群}
    /// </summary>
    FixedRarity = 101

}
public struct RarityUpCondition
{
    /// <summary>
    /// 100 表示指定宠物 101随机宠物,固定品质
    /// </summary>
    public int Type;
    /// <summary>
    /// 100 宠物id 101 宠物品质
    /// </summary>
    public int P1;
    /// <summary>
    /// 100 宠物品质 101 数量
    /// </summary>
    public int P2;
    /// <summary>
    /// 100 数量 101 族群
    /// </summary>
    public int P3;
    /// <summary>
    /// 扩展参数
    /// </summary>
    public long ExParameter;
    public override bool Equals(object obj)
    {
        if (obj.GetHashCode() == GetHashCode())
        {
            if (obj is RarityUpCondition consume)
            {
                return (consume.Type == Type && consume.P1 == P1 && consume.P2 == P2 && consume.P3 == P3 && consume.ExParameter == ExParameter);
            }
        }
        return false;
    }

    public override int GetHashCode()
    {
        int hashCode = -1624406375;
        hashCode = hashCode * -1521134295 + Type.GetHashCode();
        hashCode = hashCode * -1521134295 + P1.GetHashCode();
        hashCode = hashCode * -1521134295 + P2.GetHashCode();
        hashCode = hashCode * -1521134295 + P3.GetHashCode();
        hashCode = hashCode * -1521134295 + ExParameter.GetHashCode();
        return hashCode;
    }


    public RarityUpCondition(List<int> list)
    {
        Type = list[0];
        P1 = list[1];
        P2 = list[2];
        P3 = list[3];
        ExParameter = default;
    }
    public RarityUpCondition(int type, int p1, int p2, int p3)
    {
        Type = type;
        P1 = p1;
        P2 = p2;
        P3 = p3;
        ExParameter = default;
    }
    public RarityUpCondition(RarityUpConditionType type, int rarity, int petId, int number, int petType)
    {
        Type = (int)type;
        switch (type)
        {
            case RarityUpConditionType.FixedPetId:
                P1 = petId;
                P2 = rarity;
                P3 = number;
                break;
            case RarityUpConditionType.FixedRarity:
                P1 = rarity;
                P2 = number;
                P3 = petType;
                break;
            default:
                P1 = rarity;
                P2 = number;
                P3 = petType;
                break;
        }
        ExParameter = default;
    }
    //public static bool operator ==(RarityUpCondition left, RarityUpCondition right)
    //{
    //    return left.Equals(right);
    //}

    //public static bool operator !=(RarityUpCondition left, RarityUpCondition right)
    //{
    //    return !(left == right);
    //}
}