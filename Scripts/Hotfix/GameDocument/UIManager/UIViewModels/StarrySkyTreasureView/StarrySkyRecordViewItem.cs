using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class StarrySkyRecordViewItem : UIControllerBase, ILoopListItem<StarTreasureRecord>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;

        public void SetData(StarTreasureRecord data)
        {
            RewardView rewardView = new RewardView(data.Item);
            Text.text = GameDocument.Instance.StrLib[5004056]
                .Format(data.PlayerName, rewardView.Name + "x" + rewardView.Num);
        }
    }
}