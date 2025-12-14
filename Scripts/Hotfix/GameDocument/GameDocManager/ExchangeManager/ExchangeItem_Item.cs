using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_Item : ExchangeItem, IExchangeFilter_ID
    {
        public override RewardTypeEnum ItemType => RewardTypeEnum.RteItem;

        public override long ItemCount => GameDocument.Instance.BagManager.GetItemNumber(ID);

        public int ID { get; set; }

        public ExchangeItem_Item(int itemId)
        {
            ID = itemId;
            GameDocument.Instance.BagManager.OnBagUpdate += BagManager_OnBagUpdate;
        }

        private void BagManager_OnBagUpdate()
        {
            RaiseItemCountChange();
        }
    }
}
