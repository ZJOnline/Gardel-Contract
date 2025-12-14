using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("LevelUpShowFunctionView", EnumUIType.Window)]
    public partial class LevelUpShowFunctionView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetLevel(int level, List<ShowFunctionInfo> openList, List<ShowFunctionInfo> lockList)
        {
            NewLevel_Text.text = level.ToString();
            openList = openList.OrderBy(s => s.Level).ToList();
            lockList = lockList.OrderBy(s => s.Level).ToList();
            var first = lockList.FirstOrDefault();
            if (first!=null)
            {
                openList.AddRange(lockList.Where(s => s.Level == first.Level));
            }
            LoopListScrollView_LoopListView.UpdateList<ShowFunctionInfo, LevelUpShowFunctionViewItem>(this, openList);
           
            //LoopListScrollView2_LoopListView.UpdateList<ShowFunctionInfo, LevelUpShowFunctionViewItem>(this, lockList);
        }
    }
}
