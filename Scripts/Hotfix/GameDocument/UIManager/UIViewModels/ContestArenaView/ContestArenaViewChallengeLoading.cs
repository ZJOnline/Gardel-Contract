using ETHotfix.GameManager;

namespace ETHotfix
{
    public class ContestArenaViewChallengeLoading : UIControllerBase, ILoopListItem<ContestArenaScreenData>
    {
        [UIFieldInit("IndexText")]
        public UnityEngine.UI.Text IndexText;

        protected override void OnShow()
        {
            
        }

        public void SetData(ContestArenaScreenData data)
        {
            IndexText.text = data.ScreenId.ToString();
        }
    }
}