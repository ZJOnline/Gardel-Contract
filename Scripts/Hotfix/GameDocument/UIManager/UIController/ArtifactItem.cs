/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/9 20:00:32
* 文件名：ArtifactItem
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
    /// 神器item
    /// </summary>
    public class ArtifactItem : UIControllerBase
    {
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("StarNode")]
        public ETHotfix.ArtifactView_StarBar StarNode_ArtifactView_StarBar;
        [UIFieldInit("StarNode")]
        public UnityEngine.UI.HorizontalLayoutGroup StarNode_HorizontalLayoutGroup;
        [UIFieldInit("StarNode")]
        public UnityEngine.UI.ContentSizeFitter StarNode_ContentSizeFitter;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(int id, int star)
        {
            var config = GameDocument.Instance.ArtifactManager.GetHotfix_ArtifactConfig(id);
            if (config != null)
            {
                PetRarity petRarity = ArtifactManager.ArtifactRarity.GetRarityInfo();
                QualityItem.SetInfo(config.icon, petRarity);
                StarNode_ArtifactView_StarBar.SetStar(star, config.starconfgid.Count - 1);
            }
        }
    }
}