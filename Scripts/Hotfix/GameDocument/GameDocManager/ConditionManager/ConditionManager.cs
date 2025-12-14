/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/3 14:08:12
* 文件名：ConditionManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 条件管理类
    /// </summary>
    public class ConditionManager : GameDocManagerBase
    {
        Dictionary<ConditionType, Func<int, int>> funcNumberDic = new Dictionary<ConditionType, Func<int, int>>();
        Dictionary<ConditionType, Func<int, List<int>>> funcNumberListDic = new Dictionary<ConditionType, Func<int, List<int>>>();
        protected override void OnInit()
        {

            Type type = typeof(ConditionHandler);
            foreach (var methodInfo in type.GetMethods())
            {
                var array = methodInfo.GetCustomAttributes(typeof(ConditionAttribute), true);
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] is ConditionAttribute condition)
                    {
                        switch (condition.ReturnType)
                        {
                            case ConditionReturnType.Object:
                                funcNumberDic.Add(condition.ConditionType, (insId) =>
                                {
                                    try
                                    {
                                        return (int)methodInfo.Invoke(null, new object[] { insId });
                                    }
                                    catch (Exception ex)
                                    {
                                        Debug.LogError("Condition注册异常:" + ex);
                                        throw (ex);
                                    }
                                });
                                break;
                            case ConditionReturnType.List:
                                funcNumberListDic.Add(condition.ConditionType, (insId) =>
                                {
                                    try
                                    {
                                        return (List<int>)methodInfo.Invoke(null, new object[] { insId });
                                    }
                                    catch (Exception ex)
                                    {
                                        Debug.LogError("Condition注册异常:" + ex);
                                        throw (ex);
                                    }
                                });
                                break;
                        }
                    }
                }
            }

        }
        public override void Reset()
        {

        }

        public int GetOriginByCondition(ConditionType type, int parameter = 0)
        {
            if (funcNumberDic.ContainsKey(type))
            {
                return funcNumberDic[type].Invoke(parameter);
            }
            else
            {
                Debug.LogError($"{type} Object 未注册");
            }
            return default;
        }
        public List<int> GetOriginListByCondition(ConditionType type, int parameter = 0)
        {

            if (funcNumberListDic.ContainsKey(type))
            {
                return funcNumberListDic[type].Invoke(parameter);
            }
            else
            {
                Debug.LogError($"{type} List 未注册 ");
            }
            return default;
        }
    }
}