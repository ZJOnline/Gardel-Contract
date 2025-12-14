/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/10/11 17:42:35
* 文件名：BuffDisplayManager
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
    /// 【本类功能简述】
    /// </summary>
    public class BuffDisplayManager : GameDocManagerBase
    {
        private MultiKeyDictionary<BuffDisplayCfg> BuffDisplayCfg => GameDoc.ExcelLoader.GetExcelData<BuffDisplayCfg>();

        protected override void OnInit()
        {

        }
        public override void Reset()
        {

        }

        public BuffDisplayCfg GetBuffDispById(int id)
        {
            var config = BuffDisplayCfg["Id"][id];
            return config;
        }
    }
}