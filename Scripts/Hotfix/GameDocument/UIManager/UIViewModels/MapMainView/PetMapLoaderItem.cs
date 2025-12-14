/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/5 10:36:54
* 文件名：PetMapLoaderItem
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
    /// 图鉴item加载器
    /// </summary>
    public class PetMapLoaderItem : UIControllerBase, IUIPool<List<PetInfo>>
    {
        [UIFieldInit("PetMapLoaderItem")]
        public MaskItem PetMapLoaderItem_MaskItem;
        [UIFieldInit("target")]
        public UnityEngine.UI.HorizontalLayoutGroup target;

        List<PetInfo> m_petInfos;
        public List<ETHotfix.PetMapItem> m_PetMapItems = new List<PetMapItem>();

        public PetMapController m_host;

        int columnIndex;
        protected override void OnAwake()
        {
            PetMapLoaderItem_MaskItem.enabled = false;;
            PetMapLoaderItem_MaskItem.OnEnterViewPort += PetItem_MaskItem_OnEnterViewPort;
            PetMapLoaderItem_MaskItem.OnExitViewPort += PetItem_MaskItem_OnExitViewPort;
        }

        private void ReleaseChildren()
        {
            if (m_PetMapItems.Count > 0)
            {
                m_host.ReleaseChildren(target.transform, this);
                m_PetMapItems.Clear();
            }
        }

        private void PetItem_MaskItem_OnExitViewPort()
        {
            ReleaseChildren();
        }

        private void LoadAndSetPetItems()
        {
            if (!PetMapLoaderItem_MaskItem.LastOverLap)
                return;
            if (m_host == null || m_petInfos == null || m_petInfos.Count == 0)
                return;
            if (m_PetMapItems.Count == 0)
            {
                foreach (var petInfo in m_petInfos)
                {
                    var PetMapItem = m_host.CreateItem<PetMapItem>(this, target.transform);
                    PetMapItem.gameObject.transform.Rest();
                    m_PetMapItems.Add(PetMapItem);

                    PetMapItem.SetPet(petInfo);
                }
            }
            else
            {

                for (int i = 0; i < m_petInfos.Count; i++)
                {
                    PetMapItem PetMapItem = null;
                    if (m_PetMapItems.Count <= i)
                    {
                        PetMapItem = m_host.CreateItem<PetMapItem>(this, target.transform, null);
                        PetMapItem.gameObject.transform.Rest();
                        m_PetMapItems.Add(PetMapItem);
                    }
                    else
                    {
                        PetMapItem = m_PetMapItems[i];
                    }
                    PetMapItem.SetPet(m_petInfos[i]);
                }
                while (m_PetMapItems.Count > m_petInfos.Count)
                {
                    int lastIndex = m_PetMapItems.Count - 1;
                    var PetMapItem = m_PetMapItems[lastIndex];
                    m_host.ReleaseItem(PetMapItem, this);
                    m_PetMapItems.RemoveAt(lastIndex);
                }
            }
        }

        private void PetItem_MaskItem_OnEnterViewPort()
        {
            if (m_PetMapItems.Count == 0)
            {
                LoadAndSetPetItems();
            }
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
            ReleaseChildren();
        }

        public void PoolSetData(List<PetInfo> petInfos)
        {
            m_petInfos = petInfos;
            LoadAndSetPetItems();
        }
        public void Init(PetMapController controller)
        {
            m_host = controller;
            PetMapLoaderItem_MaskItem.ViewPort = m_host.viewport;
        }
        public void SizeChangeEnd()
        {
            PetMapLoaderItem_MaskItem.enabled = true;
        }
    }
}