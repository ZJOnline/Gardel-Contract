/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/4 19:28:11
* 文件名：MapMainView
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
    public enum MapPage
    {
        /// <summary>
        /// 宠物
        /// </summary>
        Pet,
        /// <summary>
        /// 神器
        /// </summary>
        Artifact,
        /// <summary>
        /// 链接
        /// </summary>
        Link
    }
    /// <summary>
    /// 图鉴view
    /// </summary>
    [UIViewModel("MapMainView", EnumUIType.Page)]
    public partial class MapMainView : UIViewModelBase
    {
        PetMapManager mapManager;
        ArtifactMapController artifact;
        LinkMapController linkMapController;

        private void InitChoesBtn()
        {
            SetPageTypeInfo(m_mapPage);
        }

        protected override void OnAwake()
        {

            mapManager = GameDocument.Instance.PetMapManager;

            map_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                    SetPageTypeInfo(MapPage.Pet);
            });
            artifact_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                    SetPageTypeInfo(MapPage.Artifact);
            });

            link_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                    SetPageTypeInfo(MapPage.Link);
            });
            back_ButtonEx.onClick.Add(OnBack);
            map_CommToggle.ChoesIt();
            InitChoesBtn();

        }

        private void OnBack()
        {
            Reset();
            Hide();
        }
        private void Reset()
        {
            GameDocument.Instance.PetViewManager.currentSetting.filterType = PetType.All;
            GameDocument.Instance.PetViewManager.currentSetting.petBagPage = PetBagPage.PetBag;
            GameDocument.Instance.PetViewManager.currentSetting.RestPetRestore();
        }
        MapPage m_mapPage = MapPage.Pet;
        private void SetPageTypeInfo(MapPage map)
        {
            m_mapPage = map;
            switch (map)
            {
                case MapPage.Pet:
                    break;
                case MapPage.Artifact:
                    if (artifact == null)
                    {
                        artifact = CreateChildController<ArtifactMapController>(UIControllerBase.AssetList.ArtifactMapController, mapRoot.transform);
                    }
                    break;
                case MapPage.Link:
                    if (linkMapController == null)
                    {
                        linkMapController = CreateChildController<LinkMapController>(UIControllerBase.AssetList.LinkMapController, mapRoot.transform);
                    }
                    break;
                default:
                    break;
            }
            PetMapController.gameObject.gameObject.SetActive(map == MapPage.Pet);
            if (artifact != null)
            {
                artifact.gameObject.SetActive(map == MapPage.Artifact);
            }
            if (linkMapController != null)
            {
                linkMapController.gameObject.SetActive(map == MapPage.Link);
            }

        }

        protected override void OnShow()
        {
            InitChoesBtn();
            mapManager.UpdatePetCollectAction += OnUpdatePetCollect;
            if (!mapManager.IsInit)
                mapManager.PetCollectionRequest();
        }
        protected override void OnHide()
        {
            mapManager.UpdatePetCollectAction -= OnUpdatePetCollect;
        }

        private void OnUpdatePetCollect()
        {
            RefreshPetCollectInfo();
        }

        void RefreshPetCollectInfo()
        {
            petNumber.text = string.Format("{0}/{1}", mapManager.CollectedPetCount, GameDocument.Instance.PetViewManager.PetBasePropertyList.Where((it) => it.showmap == 1).Count());

        }
    }
}