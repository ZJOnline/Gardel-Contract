/* ========================================================================
* 条件表达式，条件操作
* 
* 作者：zxl 时间：2021/8/3 14:10:39
* 文件名：ConditionHandler
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public enum ConditionType
    {
        [EnumLabel("无条件表示真")]
        NULL,
        //[EnumLabel("主线通关")]
        //MainLinePassNodes,///
        [EnumLabel("背包Item数量")]
        BagItemNum,
        [EnumLabel("战斗中宠物可以上阵数量")]
        InBattleSelfCanDropPetNum
    }

    public enum ConditionReturnType
    {
        Object,
        List
    }
    public enum ConditionOperation
    {

        [EnumLabel("包含")]
        Contains,//包含，针对于集合
        [EnumLabel("大于")]
        Greater,//>
        [EnumLabel("小于")]
        Less,//<
        [EnumLabel("等于")]
        Equal,//==
        [EnumLabel("大于等于")]
        GreaterEqual,//>=
        [EnumLabel("小于等于")]
        LessEqual,//<=
        [EnumLabel("不包含")]
        NotContains
    }
    public class ConditionAttribute : Attribute
    {
        ConditionType m_ConditionType;
        ConditionReturnType m_returnType;
        public ConditionAttribute(ConditionType type, ConditionReturnType returnType = ConditionReturnType.Object)
        {
            m_ConditionType = type;
            m_returnType = returnType;
        }

        public ConditionType ConditionType { get => m_ConditionType; set => m_ConditionType = value; }
        public ConditionReturnType ReturnType { get => m_returnType; set => m_returnType = value; }
    }
    /// <summary>
    /// 条件表达式注册
    /// </summary>
    public static class ConditionHandler
    {
        //[Condition(ConditionType.MainLinePassNodes, ConditionReturnType.List)]
        //public static List<int> GetMainlinePassNodes(int parameter)
        //{
        //    return GameDocument.Instance.MainLineManager.PassCheckNode;
        //}

        [Condition(ConditionType.BagItemNum, ConditionReturnType.Object)]
        public static int GetItemNum(int parameter)
        {
            return (int)GameDocument.Instance.BagManager.GetItemNumber(parameter);
        }
        [Condition(ConditionType.InBattleSelfCanDropPetNum, ConditionReturnType.Object)]
        public static int CanDropPetNum(int parameter)
        {
            if (GameDocument.Instance.FightManager.IsInBattle && !GameDocument.Instance.FightManager.IsFinish)
            {
                return GameDocument.Instance.FightManager.SelfCanDropPetNum;
            }
            else
            {
                return 0;
            }

        }
    }
}