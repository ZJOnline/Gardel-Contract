/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/5 18:49:50
* 文件名：PetMapItem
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
    /// 宠物图鉴item
    /// </summary>
    public class PetMapItem : UIControllerBase
    {
        [UIFieldInit("CommPetItemSkin")]
        public ETHotfix.CommPetItem CommPetItemSkin;
        [UIFieldInit("PetMapItem")]
        public ButtonEx PetMapItem_ButtonEx;
        [UIFieldInit("PetMapItem")]
        public SimpleRaycast PetMapItem_SimpleRaycast;
        PetInfo m_petInfo;
        protected override void OnAwake()
        {
            PetMapItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.PetViewManager.SetShowMapViewInfo(m_petInfo.Id);
        }
        public void SetPet(PetInfo petInfo)
        {
            m_petInfo = petInfo;
            CommPetItemSkin.SetPet(petInfo, true);
            CommPetItemSkin.SetBalck(!GameDocument.Instance.PetMapManager.CollectedPets.Contains(petInfo.Id));
        }
    }
}