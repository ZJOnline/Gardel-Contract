using ETHotfix.GameManager;
using Excel;

namespace ETHotfix
{
    public class ContestArenaHonorListViewItem : UIControllerBase, IUIPool<CrossArenaVipModuleCfg>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("Icon")]
        public CImage Icon;
        
        public void PoolSetData(CrossArenaVipModuleCfg data)
        {
            Icon.SetSprite(data.icon);
            Text.text = GameDocument.Instance.StrLib[data.desc];
        }
    }
}