/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 15:00:27
* 文件名：CrossArenaHonor_Content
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
    /// 擂台赛成就内容组件
    /// </summary>
    public class CrossArenaHonor_Content : UIControllerBase
    {
        [UIFieldInit("Content")]
        public UnityEngine.UI.HorizontalLayoutGroup Content_HorizontalLayoutGroup;
        [UIFieldInit("Content")]
        public ETHotfix.UIControlPool Content_UIControlPool;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView;

        CrossArenaHonorManager manager;
        CrossArenaHonorGroupCfg grouCfg;
        List<CrossArenaHonorBigTypeCfg> cfgList = new List<CrossArenaHonorBigTypeCfg>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
            grouCfg = manager.GetCrossArenaHonorGroupCfg(1);
            foreach (int bigType in grouCfg.bigtypelist)
            {
                CrossArenaHonorBigTypeCfg bigCfg = manager.GetCrossArenaHonorBigTypeCfg(bigType);
                cfgList.Add(bigCfg);
            }
        }
        protected override void OnShow()
        {
            Content_UIControlPool.UpdateList<CrossArenaHonorBigTypeCfg, CAHonor_Content_Entrance>(cfgList);
        }

        protected override void OnHide()
        {
        }
    }
}