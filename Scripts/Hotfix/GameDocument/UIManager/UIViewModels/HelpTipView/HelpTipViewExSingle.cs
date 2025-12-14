using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("HelpTipViewExSingle", EnumUIType.Window)]
    public partial class HelpTipViewExSingle : UIViewModelBase
    {
        private List<int> contents;


        public void SetData(List<int> contents)
        {
            this.contents = contents;
            this.LoopListScrollView_LoopListView.UpdateList<int, HelpTipExContent>(this, this.contents);
        }

        protected override void OnAwake()
        {
            this.Btn_Close.onClick.Add(this.Hide);
        }
    }
}
