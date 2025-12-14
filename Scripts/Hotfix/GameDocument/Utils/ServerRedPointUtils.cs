/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/5 9:43:12
* 文件名：ServerRedPointUtils
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 服务器红点工具类
    /// </summary>
    public static class ServerRedPointUtils
    {
        /// <summary>
        /// 第一层数量
        /// </summary>
        public const int StartLayerCount = 100;
        /// <summary>
        /// 子节点数量
        /// </summary>
        public const int ChildNodeNumber = 10;
        /// <summary>
        /// 获得与该数位数一样，最小的。。。首位为1的数
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static int GetMinFirstOneNumber(int id)
        {
            int digits = id.ToString().Length;//位数
            int number = (int)Mathf.Pow(10, digits - 1);
            return number;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static int GetParentId(this int Id)
        {
            int id = (int)Id;
            if (id < StartLayerCount)
            {
                return 0;
            }
            else if (id < StartLayerCount * ChildNodeNumber)
            {
                return id % StartLayerCount;
            }
            var number = GetMinFirstOneNumber(id);

            return id % number;
        }
    }
}