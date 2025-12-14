/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/10 14:21:05
* 文件名：RewardPetItemWithBtn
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
    /// 【本类功能简述】
    /// </summary>
    public class RewardPetItemWithBtn : UIControllerBase, IUIPool<IPetDisplay>
    {
        [UIFieldInit("RewardPetItem")]
        public CImage RewardPetItem_Image;
        [UIFieldInit("RewardPetItem")]
        public ETHotfix.RewardPetItem RewardPetItem_RewardPetItem;
        [UIFieldInit("RewardPetItemWithBtn")]
        public ButtonEx RewardPetItemWithBtn_ButtonEx;
        [UIFieldInit("RewardPetItemWithBtn")]
        public SimpleRaycast RewardPetItemWithBtn_SimpleRaycast;

        protected override void OnAwake()
        {
            if (RewardPetItemWithBtn_ButtonEx != null)
            {
                RewardPetItemWithBtn_ButtonEx.onClick.Add(OnItemClick);
            }
        }
        public void SetPet(IPetDisplay petDisplay)
        {
            petdata = petDisplay;
            RewardPetItem_RewardPetItem.SetPet(petDisplay);
        }
        public void PoolSetData(IPetDisplay data)
        {
            SetPet(data);
        }
        private IPetDisplay petdata;
        private bool showclick = false;
        public void IsShowClick(bool show)
        {
            showclick = show;
        }

        private void OnItemClick()
        {
            if (showclick)
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petdata.Id);
            }
        }
    }
}