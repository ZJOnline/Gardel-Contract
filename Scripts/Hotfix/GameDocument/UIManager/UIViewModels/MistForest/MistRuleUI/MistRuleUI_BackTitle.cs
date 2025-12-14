using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETModel.Proto;
using System;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MistRuleUI_BackTitle : UIControllerBase, IMistRuleUI, IHeedCallUI
    {
        [UIFieldInit("BackBtn")]
        public ButtonEx BackBtn_ButtonEx;
        [UIFieldInit("BackBtn")]
        public SimpleRaycast BackBtn_SimpleRaycast;
        [UIFieldInit("mapName")]
        public GameClass.UI.LocalizationText mapName;
        [UIFieldInit("Icon")]
        public CImage Icon;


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

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistRuleUI_BackBtn };

        public IPointerClickHandler InterableUI => BackBtn_ButtonEx;

        protected override void OnAwake()
        {
            safeRegionStateChanged = new Action<object>(
             (unitId_obj) =>
             {
                 UpdateUIForSafeRegion();
             });
            BackBtn_ButtonEx.onClick.Add( async () =>
            {
                if (m_localPlayer == null) return;

                #region 以前的逻辑
                //if (m_localPlayer.IsInSafeRegion)
                //{
                //    if (MistBattleEnvironment.Instance.ConnectVirtualServer)
                //    {
                //        m_battleManager.ExitMistBattle();
                //    }
                //    else
                //    {
                //        MessageBox.Invoke(
                //            GameDocument.Instance.StrLib[333],
                //            GameDocument.Instance.StrLib[GameDocument.Instance.MistBattleManager.GetCurrentMistRule().ExitTip],
                //            MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, async (flag) =>
                //            {
                //                if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //                {
                //                    List<List<int>> temp = new List<List<int>>();
                //                    var lootPack = m_battleManager.GetCurrentMistLootPack();
                //                    if (lootPack != null)
                //                    {
                //                        //显示迷雾森林战利品背包中的奖励
                //                        foreach (var item in lootPack.GetAllItems())
                //                        {
                //                            temp.Add(new List<int> { item.RewardType, item.RewardId, item.Amount });
                //                        }
                //                    }
                //                    var response = await ETModel.Proto.MessageSendHelper.CsLeavemistforest(new CS_LeaveMistForest());
                //                    if (response.RetCode == MistRetCode.MrcSuccess || response.RetCode == MistRetCode.MrcNotInMistForest)
                //                    {
                //                        await m_battleManager.ExitMistBattle();

                //                        if (temp.Count > 0)
                //                            CommGetView.Invoke(temp);
                //                    }
                //                    else
                //                    {
                //                        TipsView.ShowTipsView(response.RetCode);
                //                    }
                //                }
                //            });
                //    }
                //}
                //else
                //{
                //    if (m_localPlayer.IsUnderControl)
                //    {
                //        EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransformBackToSafeRegionByUnderControll, null);
                //        return;
                //    }
                //    else if (m_localPlayer.IsBossWaiting)
                //    {
                //        EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedTransformBackToSafeRegionByBossKey, null);
                //        return;
                //    }
                //    else if (m_localPlayer.AttackMode == MistAttackModeEnum.EameAttack && !m_localPlayer.EnableCancelAttack)
                //    {
                //        MessageBox.Invoke(GameDocument.Instance.StrLib[3669],
                //            GameDocument.Instance.StrLib[3670],
                //             MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                //             (flag) =>
                //             {
                //                 if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //                 {
                //                     m_battleManager.MistEnv.EventInvoker.RequestBackToSafeRegion(m_localPlayer);
                //                 }
                //             }
                //            );
                //        return;
                //    }

                //    m_battleManager.MistEnv.EventInvoker.RequestBackToSafeRegion(m_localPlayer);
                //}
                #endregion

                 if (m_localPlayer.IsBossWaiting)
                {
                    EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, EnumErrorOp.NotAllowedExitByBossKey, null);
                    return;
                }
                m_battleManager.TosLeaveMistForest();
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

        private void UpdateUIForSafeRegion()
        {
            if (m_localPlayer == null) return;

            if (mapName != null && mapName.gameObject != null)
            {
                if (Icon != null && Icon.gameObject != null)
                {
                    //mapName.text = GameDocument.Instance.StrLib[m_localPlayer.IsInSafeRegion ? GameDocument.Instance.MistBattleManager.GetCurrentMistRule().RuleName : 100420];
                    //Icon.SetSprite(m_localPlayer.IsInSafeRegion ? UISpriteLoader.UIBase._common_button_fanhui : UISpriteLoader.MistForestBattleUI._mwsl_fanhui);

                    //mapName.text = GameDocument.Instance.StrLib[GameDocument.Instance.MistBattleManager.GetCurrentMistRule().RuleName];
                   // Icon.SetSprite(UISpriteLoader.UIBase._common_button_fanhui);
                }
            }
        }
        public void Refresh()
        {

            UpdateUIForSafeRegion();
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return CanHeedtype.Contains(heedCallType);

        }
    }
}
