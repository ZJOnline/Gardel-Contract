using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Excel;

namespace ETHotfix
{
    public class QualifyingRewardView_RankRewardItem : UIControllerBase
    {
        [UIFieldInit("RewardNameText")]
        public UnityEngine.UI.Text RewardNameText;
        [UIFieldInit("RankText")]
        public UnityEngine.UI.Text RankText;
        [UIFieldInit("NewTitleMark")]
        public ETHotfix.NewTitleMark NewTitleMark;



        QualifyingManager mgr;
        private MatchArenaDanConfig data;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.QualifyingManager;
        }

        protected override void OnShow()
        {
        }
        
        public void SetData(int rankRewardRangeId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<RankRewardRangeConfig>()["id"][rankRewardRangeId];
            if (conf != null)
            {
                var rankData = new RankRewardData() { RankEnd = conf.rangemax, RankStart = conf.rangemin };
                foreach (var rewardData in conf.reward)
                    rankData.RewardList.Add(new RewardView(rewardData));
                var titleData = rankData.RewardList[0];
                if (titleData.Type == RewardTypeEnum.RteNewTitleSystem)
                {

                }
                else //测试使用
                {
                    rankData.RewardList.Clear();
                    rankData.RewardList.Add(new RewardView(RewardTypeEnum.RteNewTitleSystem,Random.Range(1,10),1));
                    titleData = rankData.RewardList[0];
                }
                RankText.text = string.Format(GameDocument.Instance.StrLib[9317], rankData.RankEnd);
                RewardNameText.text = titleData.Name;
                NewTitleMark.SetInfo(titleData.Id);                    
            }
        }
    }
}
