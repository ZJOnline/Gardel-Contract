using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using Excel;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ShuraDamageRewardView", EnumUIType.Window)]
    public partial class ShuraDamageRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {
            var list = GameDocument.Instance.ExcelLoader.GetExcelData<ShuraArenaBossDamageReward>().ToList();
            ScrollView_LoopListView.UpdateList<ShuraArenaBossDamageReward, ShuraDamageRewardItem>(this, list);
        }
    }
}
