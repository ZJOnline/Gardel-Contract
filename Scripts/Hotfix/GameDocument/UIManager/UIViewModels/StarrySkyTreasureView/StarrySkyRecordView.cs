using System.Collections.Generic;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("StarrySkyRecordView", EnumUIType.Window)]
    public partial class StarrySkyRecordView : UIViewModelBase
    {
        protected override void OnShow()
        {
            GameDocument.Instance.StarrySkyTreasureManager.ReqStarTreasureRecord();
            GameDocument.Instance.StarrySkyTreasureManager.OnStarTreasureRecord += OnStarTreasureRecord;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.StarrySkyTreasureManager.OnStarTreasureRecord -= OnStarTreasureRecord;
        }

        private void OnStarTreasureRecord(IList<StarTreasureRecord> records)
        {
            LoopListScrollView_LoopListView.UpdateList<StarTreasureRecord, StarrySkyRecordViewItem>(this,records);
        }
    }
}