/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/2 14:21:53
* 文件名：EquipPlayerItem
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
    /// 
    /// </summary>
    public class EquipPetItem : UIControllerBase
    {
        [UIFieldInit("PetHeadItem")]
        public ETHotfix.PetHeadItem PetHeadItem;

        public void SetPetInfo(PetInfo petInfo)
        {
            if (petInfo == null)
            {
                Hide();
                return;
            }
            Show();
            PetHeadItem.SetPetInfo(petInfo);
        }
        public void SetPetIdx(string petId)
        {
            if (string.IsNullOrEmpty(petId))
            {
                Hide();
                return;
            }
            Show();
            PetHeadItem.SetPet(petId);
        }
    }
}