/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/6 15:39:20
* 文件名：ArtifactMapController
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
    /// 神器图鉴
    /// </summary>
    public class ArtifactMapController : UIControllerBase
    {
        [UIFieldInit("allIconScrollView")]
        public UnityEngine.UI.ScrollRect allIconScrollView;
        [UIFieldInit("content")]
        public CImage content_Image;
        [UIFieldInit("content")]
        public ETHotfix.UIControlPool content_UIControlPool;
        [UIFieldInit("content")]
        public UnityEngine.UI.ContentSizeFitter content_ContentSizeFitter;
        [UIFieldInit("content")]
        public UnityEngine.UI.GridLayoutGroup content_GridLayoutGroup;
        [UIFieldInit("artifactNumber")]
        public UnityEngine.UI.Text artifactNumber;

        ArtifactManager manager;
        string format = "{0}/{1}";
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArtifactManager;
        }
        protected override void OnShow()
        {
            content_UIControlPool.UpdateList<ArtifactObject, ArtifactMap_Item>(manager.ArtifactObjectMapList);
            var count = manager.GetAllArtifact().Where(s => s.IsLocked == false).Count();
            artifactNumber.text = string.Format(format, count, manager.ArtifactObjectMapList.Count);

            if (GameDocument.Instance.PetMapManager.ArtifactExps.Count > 0)
            {
                GameDocument.Instance.UIManager.ShowUI<MapExpGetView>().SetView( CollectionType.CtArtifact);
            }
        }
        protected override void OnHide()
        {
        }
    }
}