using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("StarrySkyRewardView", EnumUIType.Window)]
    public partial class StarrySkyRewardView : UIViewModelBase
    {
        private readonly StarrySkyTreasureManager mgr = GameDocument.Instance.StarrySkyTreasureManager;
        
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            Btn_Back_ButtonEx.onClick.AddListener(Hide);
            Btn_Sure_ButtonEx.onClick.AddListener(OnClickSure);
        }

        private void OnClickSure()
        {
            if (!mgr.IsChooseAllFull())
            {
                TipsView.ShowTipsView(5004060);
                return;
            }            
            
            MessageBox.Invoke(null, GameDocument.Instance.StrLib[5004058],
                MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                flag =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        mgr.ReqChooseStarTreasureItem();
                        Hide();
                    }
                });
        }

        protected override void OnShow()
        {
            // mgr.ChooseClear();
            
            RefreshItems();
        }

        private void OnActionPoolItem(StarrySkyRewardViewPoolItem poolItem)
        {
            poolItem.OnClickItem += OnClickItem;
        }
        
        private void OnClickItem(StarrySkyRewardViewPoolItem item)
        {
            // mgr.AddChooseItem(item.Data);
        }

        public void RefreshItems()
        {
            Rewards_UIControlPool.UpdateList<ClientStarTreasureRewardPool, StarrySkyRewardViewPoolItem>(
                mgr.StarTreasureInfo.StarTreasureInfo.RewardPool,OnActionPoolItem);
        }
    }
}