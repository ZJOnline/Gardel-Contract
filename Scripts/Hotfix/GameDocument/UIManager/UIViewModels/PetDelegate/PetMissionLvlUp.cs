using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 宠物委托升级界面
    /// </summary>
    [UIViewModel("PetMissionLvlUp", EnumUIType.Window)]
    public partial class PetMissionLvlUp : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetLvl(int level)
        {
            Level_LocalizationText.text = level.ToString();
        }
    }
}