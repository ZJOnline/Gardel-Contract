using UnityEngine;
using UnityEngine.UI;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_GhostCounter : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("icon")]
        public CImage icon;
        [UIFieldInit("boxNum")]
        public UnityEngine.UI.Text boxNum_Text;
        [UIFieldInit("boxNum")]
        public UnityEngine.UI.ContentSizeFitter boxNum_ContentSizeFitter;
        [UIFieldInit("root")]
        public UnityEngine.GameObject root;

        public int GhostType;
        public void PoolSetData(int data)
        {
            GhostType = data;
            UpdateUI();
        }
        private void UpdateUI()
        {
            int ghostNum = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GetGhostNumberByType(GhostType);
            boxNum_Text.text = ghostNum.ToString();
            icon.SetSprite(GameDocument.Instance.GameConfig.mistghosticon[GhostType - 1]);
        }


    }
}
