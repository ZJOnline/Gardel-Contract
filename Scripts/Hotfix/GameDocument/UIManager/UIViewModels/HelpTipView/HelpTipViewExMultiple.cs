using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("HelpTipViewExMultiple", EnumUIType.Window)]
    public partial class HelpTipViewExMultiple : UIViewModelBase
    {
        private List<List<int>> contents;//有多页，每一页有content

        public void SetData(List<List<int>> contents)
        {
            this.contents = contents;
            this.LoopListScrollView_LoopListView.UpdateList<List<int>, HelpTipExPage>(this, this.contents);
        }

        protected override void OnAwake()
        {
            this.Btn_Close.onClick.Add(this.Hide);
        }
    }
}
