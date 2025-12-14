/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 19:46:47
* 文件名：LinkMapInfoView_PetItem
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
    /// 
    /// </summary>
    public class LinkMapInfoView_PetItem : UIControllerBase, IUIPool<LinkMapPetData>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;


        public void PoolSetData(LinkMapPetData data)
        {
            bool isUnlock = GameDocument.Instance.PetMapManager.CollectedPets.Contains(data.BookId);
            var cfg = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(data.BookId);
            CommPetItem.SetPetConfig(cfg, 0, cfg.startrarity, 1);
            CommPetItem.SetBalck(!isUnlock);
            if (!isUnlock)
            {
                CommPetItem.SetUIGray();
            }
            else
            {
                CommPetItem.Recovery();
            }
        }
    }
}