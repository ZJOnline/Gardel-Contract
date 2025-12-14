/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 19:15:07
* 文件名：LinkMapSkillItem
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
    /// 链接图鉴技能item
    /// </summary>
    public class LinkMapInfoView_SkillItem : UIControllerBase, IUIPool<LinkMapPetData>
    {
        [UIFieldInit("petName")]
        public UnityEngine.UI.Text petName;
        [UIFieldInit("skillDesc")]
        public UnityEngine.UI.Text skillDesc;

        public void PoolSetData(LinkMapPetData data)
        {
            var cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(data.BuffId);
            bool isUnlock = GameDocument.Instance.PetViewManager.HasPetEvolveLvByBookId(data.BookId);
            //skillDesc.text = isUnlock ? cfg.GetBuffDesc() : cfg.GetBuffDesc().SetColorByForamt(ColorStringUtil.grayFromat);
            skillDesc.text = cfg.GetBuffDesc();
            petName.text = GameDocument.Instance.StrLib[GameDocument.Instance.PetViewManager.FindPetCfgByBookId(data.BookId).petname];
            if (isUnlock)
            {
                gameObject.RecoveryInChildren();
            }
            else
            {
                gameObject.SetUIGrayInChildren();
            }
        }
    }
}