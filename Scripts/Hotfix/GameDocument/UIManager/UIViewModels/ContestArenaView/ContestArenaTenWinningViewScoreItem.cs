using System.Collections.Generic;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;

namespace ETHotfix
{
    public class ContestArenaTenWinningViewScoreItem : UIControllerBase, IUIPool<ContestArenaTenWinningData>
    {
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("CurrFlagImage")]
        public CImage CurrFlagImage;
        
        protected override void OnShow()
        {
            // consumeBar_ConsumeBar
        }
        
        public void PoolSetData(ContestArenaTenWinningData data)
        {
            CurrFlagImage.gameObject.SetActiveEx(data.CurStatus == ContestArenaTenEnum.Finish);
            consumeBar_ConsumeBar.SetCfgInfo(data.ScoreReward);
        }
    }
}