using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarItemTip_MergeStuffItem : UIControllerBase
    {
        [UIFieldInit("CommItemWithName")]
        public CommItemWithName CommItem;
        [UIFieldInit("amount")]
        public Text amount;
        [UIFieldInit("Level")]
        public Text Level;
        [UIFieldInit("LackCount")]
        public Text LackCountTxt;

        public TheWarItem.MergeStuffForUI DataContext { get; private set; }

        public void SetData(TheWarItem.MergeStuffForUI m_stuffItem)
        {
            DataContext = m_stuffItem;
            if (DataContext.UseGold)
            {
                CommItem.SetData(new RewardView(new WarReward { RewardCount = 0, RewardType = ETModel.Proto.TheWarResourceType.TwrtWarGold, RewardId = 0 }));
                var currentCount = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.WarGold_Amount;
                amount.text = $"{currentCount.ColorByLack(DataContext.NeedCount > currentCount)}/{DataContext.NeedCount}";
                if (Level != null)
                {
                    Level.gameObject.transform.parent.gameObject.SetActiveEx(false);
                }
            }
            else
            {
                CommItem.SetData(new RewardView(Proto.RewardTypeEnum.RteTheWarItem, DataContext.CfgId, 0));
                var currentCount = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetItemCountByCfgId(DataContext.CfgId);
                amount.text = $"{currentCount.ColorByLack(DataContext.NeedCount > currentCount)}/{DataContext.NeedCount}";
                if (Level != null)
                {
                    Level.gameObject.transform.parent.gameObject.SetActiveEx(true);
                    var itemCfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarItemConfig>()["itemid"][DataContext.CfgId];
                    Level.text = ((itemCfg.quality - 1) / 2 + 1).ToString();
                }
            }
        }

        public void SetLackCountOnly()
        {
            amount.text = DataContext.GetLackCount().ToString();
        }
    }
}
