/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/6 15:47:00
* 文件名：ArtifactMap_Item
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
    /// 神器图鉴item
    /// </summary>
    public class ArtifactMap_Item : UIControllerBase, IUIPool<ArtifactObject>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("StarNode")]
        public ETHotfix.ArtifactView_StarBar StarNode_ArtifactView_StarBar;
        [UIFieldInit("StarNode")]
        public UnityEngine.UI.HorizontalLayoutGroup StarNode_HorizontalLayoutGroup;
        [UIFieldInit("StarNode")]
        public UnityEngine.UI.ContentSizeFitter StarNode_ContentSizeFitter;
        [UIFieldInit("ArtifactMap_Item")]
        public CImage ArtifactMap_Item_Image;
        [UIFieldInit("ArtifactMap_Item")]
        public ButtonEx ArtifactMap_Item_ButtonEx;
        [UIFieldInit("Mask")]
        public CImage Mask;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;


        ArtifactObject m_data;
        ArtifactManager manager;
        protected override void OnAwake()
        {
            ArtifactMap_Item_ButtonEx.onClick.Add(OnClick);
            manager = GameDocument.Instance.ArtifactManager;
        }

        private void OnClick()
        {
            ArtifactView.ShowArtifactMap(m_data.Id);
        }

        public void PoolSetData(ArtifactObject data)
        {
            m_data = data;
            StarNode_ArtifactView_StarBar.SetStar(data.StarLevel, data.MaxStarLevel - 1);
            Icon.SetSprite(data.Conf.mapicon, true);

            bool locked = manager.GetArtifact(data.Id).IsLocked;
            if (locked)
            {
                gameObject.SetUIGrayInChildren();
            }
            else
            {
                gameObject.RecoveryInChildren();
            }
            Name.text = GameDocument.Instance.StrLib[data.Conf.name];
        }
    }
}