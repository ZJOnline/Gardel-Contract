using GameClass;
using static ETHotfix.GameManager.MistRule.CommonRule;

namespace ETHotfix
{
    [UIViewModel("MistLineTaskFinishView", EnumUIType.Window)]
    public partial class MistLineTaskFinishView : UIViewModelBase
    {
        public async void SetData(SweepTaskFinishFlag flag)
        {
            await 1f;
            if (flag == SweepTaskFinishFlag.Finish)
            {
                TipsView.ShowTipsView(6628);
            }
            else if (flag == SweepTaskFinishFlag.FinishLast)
            {
                TipsView.ShowTipsView(6629);
            }
            Hide();
        }
    }
}
