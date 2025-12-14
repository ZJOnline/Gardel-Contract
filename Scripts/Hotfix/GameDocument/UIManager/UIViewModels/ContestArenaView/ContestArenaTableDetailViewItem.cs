using ETHotfix.Proto;

namespace ETHotfix
{
    public class ContestArenaTableDetailViewItem : UIControllerBase, IUIPool<CrossArenaQueue>
    {
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        
        private CrossArenaQueue data;
        public void PoolSetData(CrossArenaQueue data)
        {
            this.data = data;

            NameText.text = data.PlayerName;
            BattlePower_Text.text = data.Power.ToString();
        }
    }
}