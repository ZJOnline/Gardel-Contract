/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 13:54:07
* 文件名：VibrationBuffView_BuffItem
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
    public class VibrationBuffView_BuffItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("PetItem")]
        public CImage PetItem_Image;
        [UIFieldInit("PetItem")]
        public ETHotfix.RewardPetItem PetItem_RewardPetItem;
        [UIFieldInit("buffDesc")]
        public UnityEngine.UI.Text buffDesc;
        public int index;

        public void PoolSetData(int data)
        {
            index = data;
        }
        public void SetInfo(VibrationInfo host)
        {
            PetItem_RewardPetItem.SetInfo(host.Pets[index]);
            buffDesc.text = host.GetBuffDescByIndex(index);
        }
    }
}