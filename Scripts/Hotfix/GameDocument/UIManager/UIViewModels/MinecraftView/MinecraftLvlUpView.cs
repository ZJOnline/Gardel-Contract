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
    [UIViewModel("MinecraftLvlUpView", EnumUIType.Window)]
    public partial class MinecraftLvlUpView : UIViewModelBase
    {
        public void SetLvl(int level)
        {
            Level_LocalizationText.text = level.ToString();
        }
    }
}