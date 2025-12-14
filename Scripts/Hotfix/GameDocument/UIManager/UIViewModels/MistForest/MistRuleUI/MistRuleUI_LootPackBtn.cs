using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_LootPackBtn : UIControllerBase
    {
        [UIFieldInit("Btn")]
        public Button LootPackBtn;

        protected override void OnAwake()
        {
            LootPackBtn.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistLootPackView>();
            });
        }
    }
}
