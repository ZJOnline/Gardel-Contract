/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/17 15:55:47
* 文件名：GameVipSeting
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
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    ///  游戏里的所有vip相关设置包含擂台vip和主界面vip
    /// </summary>
    public static class Hotfix_GameVipSeting
    {
        #region 迷雾森林
        /// <summary>
        /// 点金石消耗减免千分比
        /// </summary>
        public static int Mist_PointGoldStoneReduction
        {

            get
            {
                var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(GameDocument.Instance.ContestArenaManager.LvGrade);
                if (cfg == null)
                    return 0;
                return cfg.mist_pointgoldstonereduction;
            }
        }
        public static int GetPointGoldConsume(int num)
        {
            return GetReductionConsume(num, Mist_PointGoldStoneReduction);
        }
        /// <summary>
        /// 点金石消耗减免千分比
        /// </summary>
        public static int Mist_BuyStaminaConsume
        {

            get
            {
                var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(GameDocument.Instance.ContestArenaManager.LvGrade);
                if (cfg == null)
                    return 0;
                return cfg.mist_buystaminaconsume;
            }
        }
        public static int GetBuyStaminaConsume(int num)
        {
            return GetReductionConsume(num, Mist_BuyStaminaConsume);
        }

        public static int GetReductionConsume(int num, int reduction)
        {
            return (int)(num * (Mathf.Max(0, (1000 - reduction)) / 1000f));
        }
        #endregion
    }
}