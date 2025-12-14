/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/23 14:47:46
* 文件名：PetAdvanceResourcesItem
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
    public class PetAdvanceResourcesItem : UIControllerBase, IUIPool<PetAdvanceResources>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;

        public void PoolSetData(PetAdvanceResources data)
        {
            if (data.IsPet)
            {
                CommPetItem.Show();
                CommItem.Hide();
                var pet = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(data.PetId);
                CommPetItem.SetPet(pet);
            }
            else
            {
                CommPetItem.Hide();
                CommItem.Show();
                RewardView rewardView = new RewardView(RewardTypeEnum.RteItem, data.ItemId, 1);
                CommItem.SetData(rewardView);
            }
        }
    }
}