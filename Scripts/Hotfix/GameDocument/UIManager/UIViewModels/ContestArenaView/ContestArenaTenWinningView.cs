using ETHotfix.GameManager;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ContestArenaTenWinningView", EnumUIType.Window)]
    public partial class ContestArenaTenWinningView : UIViewModelBase
    {
        private ContestArenaManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.ContestArenaManager;
            Btn_Close.onClick.AddListener(Hide);
        }

        // private float GetTotalScore()
        // {
        //     float score = 0;
        //     for (int i = 0; i < mgr.EventTenWinningDatas.Count; i++)
        //     {
        //         score += mgr.EventTenWinningDatas[i].ScoreReward[2];
        //     }
        //
        //     return score;
        // }

        private float GetProgressValue()
        {
            float progress = 0;
            for (int i = 0; i < mgr.EventTenWinningDatas.Count; i++)
            {
                if (mgr.EventTenWinningDatas[i].CurStatus == ContestArenaTenEnum.Finish)
                {
                    progress += 0.2f;
                }
            }

            return progress;
        }
        protected override void OnShow()
        {
            ProgressSlider_Slider.value = GetProgressValue();
            
            ScoreList_UIControlPool.UpdateList<ContestArenaTenWinningData,ContestArenaTenWinningViewScoreItem>(mgr.EventTenWinningDatas);
            ChallengeList_UIControlPool.UpdateList<ContestArenaTenWinningData,ContestArenaTenWinningViewChallengeItem>(mgr.EventTenWinningDatas);
            
        }
    }
}