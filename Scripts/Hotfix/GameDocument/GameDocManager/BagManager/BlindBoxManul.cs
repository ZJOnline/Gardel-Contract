using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    public class BoxBonusItem
    {
        public ItemRarityEnum PoolType;
        public RewardView Bonus;
    }

    /// <summary> 盲盒管理类 </summary>
    public class BlindBoxManul
    {
        public readonly int BonusCount = 6;
        private Dictionary<int, List<BoxBonusItem>> m_blindBoxBonusInfoDict = new Dictionary<int, List<BoxBonusItem>>();

        public List<Reward> ShowReward=new List<Reward> ();
        public void Reset()
        {
            ShowReward.Clear();
            m_blindBoxBonusInfoDict.Clear();
        }


        public async ETTask<int> BeginWheelBonus(int boxItemCfgId,int num)
        {
            int wheelResult = -1000;
            Action<object> callBack = (obj) =>
            {
                if (obj is SC_ClaimBlindBoxReward msg)
                {
                    if (msg.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                    {
                        ShowReward = msg.Rewards.ToList();
                        wheelResult = msg.RewardIndex;
                        m_blindBoxBonusInfoDict.Remove(boxItemCfgId);
                    }
                    else
                    {
                        wheelResult = -1;
                    }
                }
            };
            MessageDispatcher.AddListener(MessageId.SC_ClaimBlindBoxReward, callBack);
            await MessageSendHelper.CsUseitem(new CS_UseItem { UseCount = num, ItemCfgId = boxItemCfgId });
            await Awaiters.Until(() => wheelResult != -1000);
            MessageDispatcher.RemoveListener(MessageId.SC_ClaimBlindBoxReward, callBack);
            return wheelResult;
        }

        public async ETTask<List<BoxBonusItem>> GetBonusInfo(int boxItemCfgId)
        {
            if (m_blindBoxBonusInfoDict.ContainsKey(boxItemCfgId))
                return m_blindBoxBonusInfoDict[boxItemCfgId];
            else
            {
                var response = await MessageSendHelper.CsBlindboxinfo(new CS_BlindBoxInfo { ItemCfgId = boxItemCfgId });
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    var bonusList = new List<BoxBonusItem>();
                    m_blindBoxBonusInfoDict[boxItemCfgId] = bonusList;
                    foreach (var bonusInfo in response.RewardList)
                    {
                        bonusList.Add(new BoxBonusItem { Bonus = new RewardView(bonusInfo.Reward), PoolType = bonusInfo.RewardRarity });
                    }

                    return bonusList;
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode);
                    return null;
                }
            }
        }

        public bool HasWheelBonusChance(int itemCfgId)
        {
            return
                GameDocument.Instance.BagManager.GetItemUseChance(itemCfgId) > 0 &&
                GameDocument.Instance.BagManager.GetItemNumber(itemCfgId) > 0;
        }
    }
}
