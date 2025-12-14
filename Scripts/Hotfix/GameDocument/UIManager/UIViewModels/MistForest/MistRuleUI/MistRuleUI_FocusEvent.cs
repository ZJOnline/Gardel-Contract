using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_FocusEvent : UIControllerBase
    {
        [UIFieldInit("ClickBtn")]
        public SimpleRaycast ClickBtn_SimpleRaycast;
        [UIFieldInit("ClickBtn")]
        public ButtonEx ClickBtn_ButtonEx;
        [UIFieldInit("ClickBtn")]
        public FloatTipInvoker ClickBtn_FloatTipInvoker;

        protected override void OnAwake()
        {
            ClickBtn_FloatTipInvoker.CommonType = (int)CommonTipEnum.MistRuleUIFocusEvent;
        }

        protected override void OnShow()
        {
        }
    }
}
