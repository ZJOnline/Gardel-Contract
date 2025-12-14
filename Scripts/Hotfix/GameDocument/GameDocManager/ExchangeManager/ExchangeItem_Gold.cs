using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_Gold : ExchangeItem
    {
        public override RewardTypeEnum ItemType => RewardTypeEnum.RteGold;

        public override long ItemCount => GameDocument.Instance.PlayerManager.Gold;

        public ExchangeItem_Gold()
        {
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Gold) RaiseItemCountChange();
        }
    }
}
