using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 定义层级
/// </summary>
public class DepthConst
{
    /*
     * 战斗单位层级 = 战斗单位逻辑z坐标 * 100
     * 战斗单位层级范围（BottomEffect~TopEffect）
     */

    /// <summary>背景层深度 </summary> 
    public const int BackGround = -10100;
    /// <summary>战斗层深度 </summary> 
    public const int BattleGround = -10000;
    /// <summary>前景层深度 </summary> 
    public const int FrontGround = 10000;

    /// <summary>辅助显示区域 </summary> 
    public const int AREA_RANGE_VISUAL = -9999;

    /// <summary>底层特效深度 </summary> 
    public const int BottomEffect = -1000;
    /// <summary>顶层特效深度 </summary> 
    public const int TopEffect = 1000;
    /// <summary>遮罩深度 </summary> 
    public const int Mask = -1100;

    /// <summary>每一层层级间隔 </summary> 
    public const int DepthPerLayer = 4000;


    public const int DepthScale = 100;
    public readonly Fix64 DepthStep = (Fix64)1 / DepthScale;

    public static int GetDepth3DPos(Vector3 pos)
    {
        return GetDepth3DPos(pos.z);
    }

    private static int GetDepth3DPos(float z)
    {
        return Mathf.RoundToInt((float)z * -DepthScale);
    }
}
