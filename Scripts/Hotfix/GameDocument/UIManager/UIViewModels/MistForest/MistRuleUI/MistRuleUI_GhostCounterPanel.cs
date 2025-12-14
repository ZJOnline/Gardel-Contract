using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_GhostCounterPanel : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("title")]
        public GameClass.UI.LocalizationText title_LocalizationText;
        [UIFieldInit("title")]
        public UnityEngine.UI.ContentSizeFitter title_ContentSizeFitter;
        [UIFieldInit("title")]
        public UnityEngine.UI.LayoutElement title_LayoutElement;
        [UIFieldInit("GhostItemGroup")]
        public UnityEngine.UI.HorizontalLayoutGroup GhostItemGroup_HorizontalLayoutGroup;
        [UIFieldInit("GhostItemGroup")]
        public UnityEngine.UI.ContentSizeFitter GhostItemGroup_ContentSizeFitter;
        [UIFieldInit("GhostItemGroup")]
        public ETHotfix.UIControlPool GhostItemGroup_UIControlPool;

        public void Refresh()
        {
            UpdateUI();
        }


        private void UpdateUI()
        {
            //var mapConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistWorldMapConfig>()["mapid"][GameDocument.Instance.MistBattleManager.MapId];
            //if (mapConf != null)
            //{

            //}
            GhostItemGroup_UIControlPool.UpdateList<int, MistRuleUI_GhostCounter>(GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostCountType);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistGhostBusterCountStateChaned, UpdateUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistGhostBusterCountStateChaned, UpdateUI);
        }
    }
}
