using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CrazyScoreItem : UIControllerBase, ILoopListItem<CrazyDuelReward>
    {
        [UIFieldInit("TextScore")]
        public GameClass.UI.LocalizationTextEx TextScore;
        [UIFieldInit("Rewards")]
        public UnityEngine.UI.HorizontalLayoutGroup Rewards_HorizontalLayoutGroup;
        [UIFieldInit("Rewards")]
        public ETHotfix.UIControlPool Rewards_UIControlPool;
        [UIFieldInit("TextNum")]
        public GameClass.UI.LocalizationTextEx TextNum;

        public CrazyDuelReward data { get; private set; }

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(CrazyDuelReward _data)
        {
            data = _data;
            TextNum.text = data.id.ToString();
            TextScore.text = (data.lowerlimit + 1) + "-" + (data.upperlimit);
            List<RewardView> rvlist = new List<RewardView>();
            for (int i = 0; i < data.reward.Count; i++)
            {
                rvlist.Add(new RewardView(data.reward[i]));
            }
            Rewards_UIControlPool.UpdateList<RewardView, CommItem>(rvlist);
        }
    }
}
