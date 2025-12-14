using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class StarrySkyRewardViewPoolItem : UIControllerBase, IUIPool<ClientStarTreasureRewardPool>
    {
        [UIFieldInit("PoolText")]
        public UnityEngine.UI.Text PoolText;
        [UIFieldInit("RewardList")]
        public ETHotfix.UIControlPool RewardList_UIControlPool;
        [UIFieldInit("RewardList")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardList_HorizontalLayoutGroup;

        public ClientStarTreasureRewardPool Data { private set; get; }

        public Action<StarrySkyRewardViewPoolItem> OnClickItem;

        private StarrySkyTreasureManager mgr => GameDocument.Instance.StarrySkyTreasureManager;
        public string GetColorText(ENUMStarTreasureRewardPoolColor clr)
        {
            switch (clr)
            {
                case ENUMStarTreasureRewardPoolColor.EstrcBlue:
                    return GameDocument.Instance.StrLib[5004050];
                case ENUMStarTreasureRewardPoolColor.EstrcPurple:
                    return GameDocument.Instance.StrLib[5004051];
                case ENUMStarTreasureRewardPoolColor.EstrcOrange:
                    return GameDocument.Instance.StrLib[5004052];
                case ENUMStarTreasureRewardPoolColor.EstrcRed:
                    return GameDocument.Instance.StrLib[5004053];                  
            }

            return GameDocument.Instance.StrLib[5004049];
        }
        private void SetTitleText()
        {
            PoolText.text = GameDocument.Instance.StrLib[5004054].Format(GetColorText(Data.Color), Data.ChooseLimit);
        }
        public void PoolSetData(ClientStarTreasureRewardPool data)
        {
            Data = data;
            SetTitleText();
            RefreshRewards();
        }

        private void OnClickChooseItem(int idx,bool isChoose)
        {
            var chooseItem = new StarTreasureChooseItem
            {
                PoolColor = Data.Color,
                PoolIndex = idx,
                Status = ENUMStarTreasureItemStatus.SttStatusChoose
            };
            
            if (!isChoose)
            {
                mgr.UnChooseItem(chooseItem);
                return;
            }
            mgr.AddChooseItem(chooseItem);
        }

        private void OnActionChooseItem(StarrySkyRewardViewChooseItem item)
        {
            item.SetData(Data.Color);
            item.OnClick = OnClickChooseItem;
        }
        public void RefreshRewards()
        {
            RewardList_UIControlPool.UpdateList<Reward, StarrySkyRewardViewChooseItem>(Data.Items, OnActionChooseItem);
        }
    }
}