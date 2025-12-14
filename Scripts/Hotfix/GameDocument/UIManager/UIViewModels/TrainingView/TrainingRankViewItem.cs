using ETHotfix.GameManager;
using ETHotfix.Proto;
using GPCommon;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TrainingRankViewItem : UIControllerBase, ILoopListItem<TrainRankInfo>
    {
        [UIFieldInit("NickName")]
        public UnityEngine.UI.Text NickName;
        [UIFieldInit("Rank_Img")]
        public CImage Rank_Img;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt;
        [UIFieldInit("ScoreText")]
        public UnityEngine.UI.Text ScoreText;


        TrainRankInfo data;
        private TrainingManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
        }
        
        public void SetData(TrainRankInfo data)
        {
            this.data = data;

            //CommItem.gameObject.SetActiveEx(false);
            //SmallNewTitleMark.gameObject.SetActiveEx(false);
            
            NickName.text = data.Name;
            ScoreText.text = data.Jifen.ToString();
            SetRankUI(data.Rank);
            //SetRewards();
        }

        public void SetRewards(int mapid)
        {

            var conf = mgr.GetRankRewardCfg(mapid, data.Rank);
            if (conf == null)
            {
                return;
            }

            var rankData = new RankRewardData() { RankEnd = conf.rangemax, RankStart = conf.rangemin };
            foreach (var rewardData in conf.reward)
            {
                rankData.RewardList.Add(new RewardView(rewardData));
            }
            //var titleData = rankData.RewardList[0];
            //if (titleData.Type == RewardTypeEnum.RteNewTitleSystem)
            //{
            //    SmallNewTitleMark.gameObject.SetActiveEx(true);
            //    SmallNewTitleMark.SetInfo(titleData.Id);
            //}
            //else
            //{
            //    Rewards_UIControlPool.UpdateList<RewardView,CommItem>(rankData.RewardList);
            //}
        }
        private void SetRankUI(int ranking)
        {
            if (ranking > 3)
            {
                Rank_Img.gameObject.SetActiveEx(false);
                Rank_Txt.gameObject.SetActiveEx(true);

                Rank_Txt.text = ranking.ToString();
            }
            else
            {
                Rank_Img.gameObject.SetActiveEx(true);
                Rank_Txt.gameObject.SetActiveEx(false);

                switch (ranking)
                {
                    case 1: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
        }
    }
}
