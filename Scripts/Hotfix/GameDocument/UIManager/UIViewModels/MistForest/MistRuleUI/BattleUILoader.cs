using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class BattleUILoader : UIControllerBase
    {
        [UIFieldInit("RuleDefine")]
        public MistRuleDefiner Definer;

        public HashSet<EnumMistRuleKind> ListenType;

        [UISerializable]
        public string UIPrefabName = string.Empty;

        UIControllerBase m_loadedUI;

        protected override void OnAwake()
        {
            ListenType = new HashSet<EnumMistRuleKind>(Definer.SelectedRuleKind);
            CheckRule();

            EventManager.Regist(HotfixEventId.MistRuleLoaded, OnRuleLoadStateChanged);
            EventManager.Regist(HotfixEventId.MistRuleUnLoaded, OnRuleLoadStateChanged);
            EventManager.Regist(HotfixEventId.MistUIRefresh, OnBattleUIRefresh);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.MistRuleLoaded, OnRuleLoadStateChanged);
            EventManager.UnRegist(HotfixEventId.MistRuleUnLoaded, OnRuleLoadStateChanged);
            EventManager.UnRegist(HotfixEventId.MistUIRefresh, OnBattleUIRefresh);
        }

        private void OnBattleUIRefresh()
        {
            if (m_loadedUI is IMistRuleUI ruleUI) ruleUI.Refresh();
        }

        private void OnRuleLoadStateChanged(object rule_obj)
        {
            if (rule_obj is EnumMistRuleKind rule && ListenType.Contains(rule))
            {
                CheckRule();
            }
        }

        private void CheckRule()
        {
            if (GameDocument.Instance.MistBattleManager.RuleLoader.CheckRuleContains(ListenType))
            {
                if (m_loadedUI == null) LoadUI();
            }
            else
            {
                if (m_loadedUI != null) UnLoadUI();
            }
        }

        private void UnLoadUI()
        {
            m_loadedUI.Dispose();
            RemoveChild(m_loadedUI);
            m_loadedUI = null;
        }

        private void LoadUI()
        {
            m_loadedUI = CreateChildController(UIPrefabName, gameObject.transform);
            UIManager.SetRectTransParentWithStretchRootCanvas(m_loadedUI.gameObject.transform as RectTransform, gameObject.transform as RectTransform);
        }
    }

    public interface IMistRuleUI
    {
        void Refresh();
    }
}
