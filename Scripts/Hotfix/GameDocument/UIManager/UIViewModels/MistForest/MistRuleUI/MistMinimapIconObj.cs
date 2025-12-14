/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/13 14:10:44
* 文件名：MistMinnimapIconObj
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
    public enum MistMinimapIconEnum
    {
        /// <summary>
        /// 宝箱
        /// </summary>
        TreasureBox,
        /// <summary>
        /// npc
        /// </summary>
        NPC,
    }
    public class MistMinimapIconObjData
    {
        public string Icon;
        public Vector3 Pos;
        public MistMinimapIconEnum Type;
        public long id;
        public MistMinimapIconObjData(int type, long id, Vector3 pos)
        {
            var unitConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistUnitTypeConfig>()["unittype"][type];
            Icon = unitConfig.minimapicon;
            this.id = id;
            Pos = pos;
        }
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class MistMinimapIconObj : UIControllerBase, IUIPool<MistMinimapIconObjData>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;

        public void PoolSetData(MistMinimapIconObjData data)
        {
            Icon.SetSprite(data.Icon);
            gameObject.transform.localPosition = data.Pos;
        }
    }
}