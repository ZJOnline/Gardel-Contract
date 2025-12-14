using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FestivalBossView_DamageRewardItem : UIControllerBase, IUIPool<FestivalBossDamageReward>
    {
        [UIFieldInit("numberRange")]
        public UnityEngine.UI.Text numberRange;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;


        public void PoolSetData(FestivalBossDamageReward data)
        {
            if (data.DamageEnd > 0)
            {
                numberRange.text = string.Format(GameDocument.Instance.StrLib[5003004], data.DamageStart.ToKMString(), data.DamageEnd.ToKMString());
            }
            else
            {
                numberRange.text = string.Format(GameDocument.Instance.StrLib[5003003],data.DamageStart.ToKMString());
            }
            CommItem.SetInfo(new RewardView(data.Rewards[0]));
        }
    }
}
