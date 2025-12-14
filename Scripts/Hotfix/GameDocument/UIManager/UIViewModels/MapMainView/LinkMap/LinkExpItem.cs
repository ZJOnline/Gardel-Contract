/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 17:17:59
* 文件名：LinkExpItem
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
    /// 链接经验
    /// </summary>
    public class LinkExpItem : UIControllerBase, ILoopListItem<LinkExp>
    {
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("LinkMapItem")]
        public ETHotfix.LinkMapItem LinkMapItem_LinkMapItem;
        [UIFieldInit("LinkMapItem")]
        public ButtonEx LinkMapItem_ButtonEx;
        [UIFieldInit("LinkMapItem")]
        public CImage LinkMapItem_Image;

        public void SetData(LinkExp data)
        {
            Number.text = data.Exp.ToKMString();
            if (GameDocument.Instance.PetMapManager.TryGetLinkCfg(data.CfgId, out var cfg))
            {
                LinkMapItem_LinkMapItem.SetCfg(cfg);
            }
        }
    }
}