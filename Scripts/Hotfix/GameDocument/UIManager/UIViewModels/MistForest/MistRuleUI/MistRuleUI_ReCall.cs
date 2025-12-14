using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using ETModel.Proto;

namespace ETHotfix
{
    public class MistRuleUI_ReCall : UIControllerBase
    {
        [UIFieldInit("ReCallBtn")]
        public CImage ReCallBtn_Image;
        [UIFieldInit("ReCallBtn")]
        public ButtonEx ReCallBtn_ButtonEx;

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
            ReCallBtn_ButtonEx.onClick.Add(() =>
            {
                if (m_localPlayer == null) return;

                if (m_localPlayer.IsUnderControl)
                {
                    EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransformBackToSafeRegionByUnderControll, null);
                    return;
                }
                else if (m_localPlayer.IsBossWaiting)
                {
                    EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransformBackToSafeRegionByBossKey, null);
                    return;
                }
                else if(m_localPlayer.BeWanted)
                {
                    EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransfomBackToSafeRegionByBeWanted, null);
                    return;
                }
                else if (m_localPlayer.AttackMode == MistAttackModeEnum.EameAttack && !m_localPlayer.EnableCancelAttack)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[3669],
                        GameDocument.Instance.StrLib[3670],
                         MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                         (flag) =>
                         {
                             if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                             {
                                 m_battleManager.MistEnv.EventInvoker.RequestBackToSafeRegion(m_localPlayer);
                             }
                         }
                        );
                    return;
                }

                m_battleManager.MistEnv.EventInvoker.RequestBackToSafeRegion(m_localPlayer);

            });
        }
        protected override void OnShow()
        {
            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;
            EventManager.Regist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, safeRegionStateChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, safeRegionStateChanged);
        }
        private Action<object> safeRegionStateChanged;
    }
}
