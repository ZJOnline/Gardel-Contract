using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ShuraLogView", EnumUIType.Window)]
    public partial class ShuraLogView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {

        }

        public void SetData(List<MagicThronRecord> data)
        {
            awardScrollView_LoopListView.UpdateList<MagicThronRecord, ShuraLogItem>(this, data);
        }

        protected override void OnHide()
        {
            awardScrollView_LoopListView.SetListItemCount(0);
        }
    }
}
