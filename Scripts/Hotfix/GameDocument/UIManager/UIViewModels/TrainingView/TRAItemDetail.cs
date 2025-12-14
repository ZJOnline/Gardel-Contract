using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class TRAItemDetail : UIControllerBase
    {
        [UIFieldInit("TimeDuration")]
        public GameClass.UI.LocalizationTextEx TimeDuration;
        [UIFieldInit("ScrollViewReward")]
        public UnityEngine.UI.ScrollRect ScrollViewReward_ScrollRect;
        [UIFieldInit("ScrollViewReward")]
        public UnityEngine.UI.Image ScrollViewReward_Image;
        [UIFieldInit("ScrollViewReward")]
        public SuperScrollView.LoopListView ScrollViewReward_LoopListView;
        [UIFieldInit("ButtonRank")]
        public CImage ButtonRank_Image;
        [UIFieldInit("ButtonRank")]
        public ButtonEx ButtonRank_ButtonEx;

        TrainingMap data;

        protected override void OnAwake()
        {
            ButtonRank_ButtonEx.onClick.Add(OnClickRank);
        }

        protected override void OnShow()
        {
        }

        public void SetData(TrainingMap _data)
        {
            data = _data;
            int D = data.opentime / 60 / 24;
            TimeDuration.text = string.Format(GameDocument.Instance.StrLib[1662], D);
            var list = GameDocument.Instance.TrainingManager.GetAllRewards(data.mapid);
            ScrollViewReward_LoopListView.UpdateList<RewardView, CommItem>(this, list);
        }

        private void OnClickRank()
        {
            Debug.Log("查看排行数据");
        }
    }
}
