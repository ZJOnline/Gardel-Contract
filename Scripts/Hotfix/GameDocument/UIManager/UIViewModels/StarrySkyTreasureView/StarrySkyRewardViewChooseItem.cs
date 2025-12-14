using System;
using ETHotfix.Proto;
using GPCommon;

namespace ETHotfix
{
    public class StarrySkyRewardViewChooseItem : UIControllerBase, IUIPool<Reward>, IUIPoolIndex
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("ChooseFlag")]
        public CImage ChooseFlag;


        private int poolIndex;
        private Reward data;
        public Action<int,bool> OnClick;

        private StarTreasureChooseItem itemInfo;
        protected override void OnAwake()
        {
            ChooseFlag.gameObject.SetActiveEx(false);
            CommItem.OnClick += OnClickItem;
        }

        private void OnClickItem()
        {
            var isChoose = !ChooseFlag.gameObject.activeSelf;
            // 选中 && 已满 = 跳出
            // 选中 && 未满 = 执行
            // 取消选中 && 已满 = 
            if (isChoose && GameDocument.Instance.StarrySkyTreasureManager.IsChooseRewardFull(itemInfo))
            {
                TipsView.ShowTipsView(5004057);
                return;
            }
            
            ChooseFlag.gameObject.SetActiveEx(isChoose);
            OnClick?.Invoke(poolIndex,isChoose);
        }

        public void PoolSetData(Reward data)
        {
            this.data = data;
        }

        public void SetIndex(int index)
        {
            poolIndex = index;
        }

        public void SetData(ENUMStarTreasureRewardPoolColor poolColor)
        {
            CommItem.SetRes(data);

            if (itemInfo == null)
            {
                itemInfo = new StarTreasureChooseItem();
            }

            itemInfo.PoolColor = poolColor;
            itemInfo.PoolIndex = poolIndex;

            var isChoose = GameDocument.Instance.StarrySkyTreasureManager.IsChooseReward(itemInfo);
            ChooseFlag.gameObject.SetActiveEx(isChoose);
        }
    }
}