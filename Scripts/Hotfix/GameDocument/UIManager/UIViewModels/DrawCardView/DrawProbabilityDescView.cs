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
    [UIViewModel("DrawProbabilityDescView", EnumUIType.Window)]
    public partial class DrawProbabilityDescView : UIViewModelBase
    {
        protected override void OnShow()
        {
            DrawCard config = GameDocument.Instance.ThatCardManager.drawCardConfig;
            friend_UIControlPool.UpdateList<List<int>, DrawProbabilityItem>(config.friendview);
            common_UIControlPool.UpdateList<List<int>, DrawProbabilityItem>(config.commonview);
            super_UIControlPool.UpdateList<List<int>, DrawProbabilityItem>(config.highview); 
        }
    }
}