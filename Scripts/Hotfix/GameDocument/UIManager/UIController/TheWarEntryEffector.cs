using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using Coffee.UIExtensions;

namespace ETHotfix
{
    public class TheWarEntryEffector : UIControllerBase
    {
        static bool userEntried;

        [UIFieldInit("EffectNode")]
        public UnityEngine.GameObject EffectNode;
        [UIFieldInit("WarEntryBtn")]
        public ButtonEx WarEntryBtn_ButtonEx;
        [UIFieldInit("Shiny")]
        public UIShiny Shiny;

        protected override void OnAwake()
        {
            WarEntryBtn_ButtonEx.onClick.Add(OnClickEntry);
        }

        private void OnClickEntry()
        {
            userEntried = true;
            OnShow();
        }

        protected override void OnShow()
        {
            if (!userEntried)
            {
                if (GameDocument.Instance.TheWarManager.CurrentPlan.State == TheWarPlan.PlanStateEnum.Activity &&
                    !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.TheWar)
                    )
                {
                    EffectNode.gameObject.SetActiveEx(true);
                    Shiny.enabled = true;
                }
                else
                {
                    EffectNode.gameObject.SetActiveEx(false);
                    Shiny.enabled = false;
                }
            }
            else
            {
                EffectNode.gameObject.SetActiveEx(false);
                Shiny.enabled = false;
            }
        }
    }
}
