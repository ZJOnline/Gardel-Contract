using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("CrazyBattleRecordView", EnumUIType.Window)]
    public partial class CrazyBattleRecordView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
        }

        public void SetData(List<CrazyBattleRecord> list)
        {
            NoDataTips.gameObject.SetActive(list.Count == 0);
            RecordNode_LoopListView.gameObject.SetActive(list.Count > 0);
            if (list.Count > 0)
            {
                RecordNode_LoopListView.UpdateList<CrazyBattleRecord, CrazyBattleRecordViewItem> (this,list);
            }
        }
    }
}
