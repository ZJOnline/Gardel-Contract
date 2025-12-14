/* ========================================================================
* 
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
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public static class ConditionTools
    {
        /// <summary>
        /// 根据条件表达式判断是否满足条件，格式：{条件类型,操作类型,目标参数}
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public static bool IsConditon(this List<int> condition)
        {
            if (condition.Count < 3)
            {
                Debug.LogError("条件表达式数量过少");
                return true;
            }
            return IsConditon((ConditionType)condition[0], condition[1],(ConditionOperation)condition[2], condition.Count > 3? condition[3]:0);
        }

        public static bool IsConditon(ConditionType arg0,int arg1, ConditionOperation arg2,int arg3=0)
        {
            ConditionType conditionType =arg0;
            int conditionTarget = arg1;
            ConditionOperation conditionOp =arg2;
            int parameter = arg3;
            switch (conditionOp)
            {
                case ConditionOperation.Greater:
                    return GameDocument.Instance.ConditionManager.GetOriginByCondition(conditionType, parameter) > conditionTarget;
                case ConditionOperation.Less:
                    return GameDocument.Instance.ConditionManager.GetOriginByCondition(conditionType, parameter) < conditionTarget;
                case ConditionOperation.Equal:
                    return GameDocument.Instance.ConditionManager.GetOriginByCondition(conditionType, parameter) == conditionTarget;
                case ConditionOperation.GreaterEqual:
                    return GameDocument.Instance.ConditionManager.GetOriginByCondition(conditionType, parameter) >= conditionTarget;
                case ConditionOperation.LessEqual:
                    return GameDocument.Instance.ConditionManager.GetOriginByCondition(conditionType, parameter) <= conditionTarget;
                case ConditionOperation.Contains:
                    return GameDocument.Instance.ConditionManager.GetOriginListByCondition(conditionType, parameter).Contains(conditionTarget);
                case ConditionOperation.NotContains:
                    return !GameDocument.Instance.ConditionManager.GetOriginListByCondition(conditionType, parameter).Contains(conditionTarget);
                default:
                    Debug.LogError($"条件操作错误：{conditionOp}");
                    return false;
            }
        }
    }
}
