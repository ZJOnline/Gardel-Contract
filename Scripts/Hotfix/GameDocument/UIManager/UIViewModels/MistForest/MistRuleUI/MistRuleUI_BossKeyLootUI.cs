using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_BossKeyLootUI : UIControllerBase
    {
        [UIFieldInit("EffectNode")]
        public GameObject EffectNode;

        protected override void OnAwake()
        {
            EffectNode.gameObject.SetActiveEx(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistLocalPlayerLootBossKey, OnLootedBossKey);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistLocalPlayerLootBossKey, OnLootedBossKey);
        }

        private async void OnLootedBossKey()
        {
            EffectNode.gameObject.SetActiveEx(true);
            await 1f;
            if (EffectNode.gameObject != null)
                EffectNode.gameObject.SetActiveEx(false);
        }
    }
}
