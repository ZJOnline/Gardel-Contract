using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class StarrySkyTreasureViewShowItem : UIControllerBase, IUIPool<StarTreasureChooseItem>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;

        private StarrySkyTreasureManager mgr = GameDocument.Instance.StarrySkyTreasureManager;
        public void PoolSetData(StarTreasureChooseItem data)
        {
            Reward reward = mgr.GetReward(data);
            CommItem.SetRes(reward);
        }
    }
}