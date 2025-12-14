/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 13:58:18
* 文件名：VibrationBuffView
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
    /// 共鸣技能查看
    /// </summary>
    [UIViewModel("VibrationBuffView", EnumUIType.Window)]
    public partial class VibrationBuffView : UIViewModelBase
    {
        List<int> indexList = new List<int>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnClickMask()
        {
            
        }
        public void SetInfo(VibrationInfo info, int petid)
        {
            indexList.Clear();
            for (int i = 0; i < info.Pets.Count; i++)
            {
                if(info.Pets[i].Id == petid)
                {
                    indexList.Insert(0, i);
                }
                else
                {
                    indexList.Add(i);
                }
            }
            VibrationSkillIcon_VibrationSkillIcon.SetData(info);
            name.text = info.Name;
            List<IPetDisplay> Pets = new List<IPetDisplay>();
            for (int i = 0; i < indexList.Count; i++)
            {
                Pets.Add(info.Pets[indexList[i]]);
            }
            pets_UIControlPool.UpdateList<IPetDisplay, RewardPetItem>(Pets, (item)=>
            {
                item.IsShowClick(petid == 0);
            });
            buffList_UIControlPool.UpdateList<int, VibrationBuffView_BuffItem>(indexList, (s) => s.SetInfo(info));

        }
    }
}