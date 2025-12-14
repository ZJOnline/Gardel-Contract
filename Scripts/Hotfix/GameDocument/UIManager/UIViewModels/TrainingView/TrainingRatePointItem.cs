using ETHotfix.GameManager;
using GPCommon;

namespace ETHotfix
{
    public class TrainingRatePointItem : UIControllerBase, IUIPool<TrainingRatePoint>
    {
        [UIFieldInit("RateImg")]
        public CImage RateImg;

        private TrainingManager mgr;
        
        public void PoolSetData(TrainingRatePoint data)
        {
            //当data.Point 值为当前层最大积分或等于 0 时不显示
            gameObject.SetActiveEx(data.Point != mgr.GetCurrentTotalScore() && data.Point != 0);
            if (data.Point == 0)
            {
                return;
            }
            RateImg.SetSprite(TrainingUtil.RateCharRes(data.RateChar));
        }

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
        }
    }
}