using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_Diamond : ExchangeItem
    {
        public override RewardTypeEnum ItemType => RewardTypeEnum.RteDiamond;
        public override long ItemCount => GameDocument.Instance.PlayerManager.Diamond;

        public ExchangeItem_Diamond()
        {
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Diamond) RaiseItemCountChange();
        }
    }
}
