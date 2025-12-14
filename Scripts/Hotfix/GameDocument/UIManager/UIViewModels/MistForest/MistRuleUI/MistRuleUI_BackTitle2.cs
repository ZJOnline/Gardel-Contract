using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BackTitle2 : UIControllerBase
    {
        [UIFieldInit("mapName")]
        public GameClass.UI.LocalizationText mapName;
        [UIFieldInit("BackBtn")]
        public ButtonEx BackBtn_ButtonEx;
        [UIFieldInit("BackBtn")]
        public SimpleRaycast BackBtn_SimpleRaycast;


        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;

        private PlayerUnit m_localPlayer;
        private PlayerUnit LocalPlayer
        {
            get { return m_localPlayer; }
            set
            {
                m_localPlayer = value;
            }
        }
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() =>
            {
                if (m_localPlayer == null) return;
                    if (m_localPlayer.IsUnderControl)
                    {
                        EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransformBackToSafeRegionByUnderControll, null);
                        return;
                    }
                    else
                    {
                    MessageBox.Invoke(
                        GameDocument.Instance.StrLib[333],
                        GameDocument.Instance.StrLib[GameDocument.Instance.MistBattleManager.GetCurrentMistRule().ExitTip],
                        MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, async (flag) =>
                        {
                            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                m_battleManager.TosLeaveMistForest();
                            }
                        });
                }
            });

        }

        protected override void OnShow()
        {
            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;
            UpdateUIForSafeRegion();
        }

        private void UpdateUIForSafeRegion()
        {
            if (m_localPlayer == null) return;

            if (mapName != null && mapName.gameObject != null)
            {
               mapName.text = GameDocument.Instance.StrLib[GameDocument.Instance.MistBattleManager.GetCurrentMistRule().RuleName];
            }
        }
    }
}
