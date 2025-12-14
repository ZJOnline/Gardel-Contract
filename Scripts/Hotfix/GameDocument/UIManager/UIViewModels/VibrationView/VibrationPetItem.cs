/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 16:43:05
* 文件名：VibrationPetItem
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
    public class VibrationPetItem : UIControllerBase, IUIPool<IPetDisplay>
    {
        [UIFieldInit("pet")]
        public CImage pet_Image;
        [UIFieldInit("pet")]
        public ETHotfix.RewardPetItem pet_RewardPetItem;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("btn")]
        public SimpleRaycast btn_SimpleRaycast;
        [UIFieldInit("Icon")]
        public CImage Icon;

        public System.Action<int> OnClck;
        public int id;
        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(OnClickBtn);
        }
        void OnClickBtn()
        {
            OnClck?.Invoke(id);
        }

        public void PoolSetData(IPetDisplay data)
        {
            id = data.Id;
            pet_RewardPetItem.PoolSetData(data);
            var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByBookId(data.Id);
            if(petinfo != null)
            {
                Icon.Recovery();
            }
            else
            {
                Icon.SetUIGray();
            }
        }
    }
}