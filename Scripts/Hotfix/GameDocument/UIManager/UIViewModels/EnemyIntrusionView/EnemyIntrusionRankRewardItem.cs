using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class EnemyIntrusionRankRewardItem : UIControllerBase, ILoopListItem<ForeignInvasionRankingReward>
    {
        [UIFieldInit("Rank")]
        public Text RankText;
        [UIFieldInit("RankImg")]
        public Image RankImage;
        [UIFieldInit("CommItem")]
        public List<CommItem> comms;
        public void SetData(ForeignInvasionRankingReward data)
        {
            var manager = GameDocument.Instance.FightManager;
            // var rewards = manager.GetRewardConfig(data.rewards).win;

            int rewardId = 0;
            foreach (var item in data.rewards)
            {
                if (item.Count > 0)
                {
                    if (item[0] == GameDocument.Instance.EnemyIntrusionManager.DayOfWeek)
                    {
                        if (item.Count > GameDocument.Instance.EnemyIntrusionManager.OpenWeekNum)
                        {
                            rewardId = item[GameDocument.Instance.EnemyIntrusionManager.OpenWeekNum];
                        }
                        else
                        {
                            rewardId = item[item.Count - 1];
                        }
                        break;
                    }
                }
            }

            if (data != null && data.startranking != data.endranking)
            {
                RankText.text = string.Format("{0}-{1}", data.startranking, data.endranking);
                RankImage.gameObject.SetActive(false);
                RankText.gameObject.SetActive(true);
            }
            else if (data != null && data.startranking == data.endranking && data.startranking <= 3)
            {
                RankText.gameObject.SetActive(false);
                RankImage.gameObject.SetActive(true);
                switch (data.startranking)
                {
                    case 1: RankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }


            var rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardId];
            if (rewardConfig != null)
            {
                var listReward = CommonTools.GetRewardView(rewardConfig.showreward);
                for (int i = 0; i < comms.Count; i++)
                {
                    comms[i].gameObject.SetActive(i < listReward.Count);
                    if (i < listReward.Count)
                    {
                        comms[i].SetRewardView(listReward[i]);
                    }
                }
            }
            else
            {
                for (int i = 0; i < comms.Count; i++)
                {
                    comms[i].gameObject.SetActive(false);
                }
            }

        }
    }


}
