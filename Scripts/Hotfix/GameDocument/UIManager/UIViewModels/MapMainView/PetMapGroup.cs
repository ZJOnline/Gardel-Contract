/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/5 10:38:25
* 文件名：PetMapGroup
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.PetUtils;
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
    /// 宠物图鉴分组列表
    /// </summary>
    public class PetMapGroup : UIControllerBase, IUIPool<Vector2Int>
    {
        [UIFieldInit("TypeName")]
        public GameClass.UI.LocalizationText TypeName_LocalizationText;
        [UIFieldInit("TypeName")]
        public UnityEngine.UI.LayoutElement TypeName_LayoutElement;
        [UIFieldInit("pets")]
        public UnityEngine.UI.VerticalLayoutGroup pets_VerticalLayoutGroup;
        [UIFieldInit("pets")]
        public ETHotfix.UIControlPool pets_UIControlPool;

        [UISerializable]
        public int columnCount;

        PetMapController m_host;
        PetMapManager mapManager;
        List<List<PetInfo>> petInfos = new List<List<PetInfo>>();
        protected override void OnAwake()
        {
            mapManager = GameDocument.Instance.PetMapManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(Vector2Int data)
        {
            var list = mapManager.GetPetListByPetCoreAndType(data);
            int listCount = list.Count;
            int rowCount = listCount / columnCount + 1;
            int lastColumnRowCount = listCount % columnCount;//最后一行的列数
            petInfos.Clear();
            for (int i = 0; i < rowCount; i++)
            {
                int index = i * columnCount;
                int count = i == rowCount - 1 ? lastColumnRowCount : columnCount;
                if (count > 0)
                    petInfos.Add(list.GetRange(index, count));

            }
            pets_UIControlPool.UpdateList<List<PetInfo>, PetMapLoaderItem>(petInfos);
            TypeName_LocalizationText.text = GameDocument.Instance.StrLib[data.x.GetPetCoreConfig().name];
        }
        public void Init(PetMapController controller)
        {
            m_host = controller;
            pets_UIControlPool.Forech<PetMapLoaderItem>((s) => s.Init(m_host));
        }
    }
}