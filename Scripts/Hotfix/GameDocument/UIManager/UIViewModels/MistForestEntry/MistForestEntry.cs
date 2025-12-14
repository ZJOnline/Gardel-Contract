using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("MistForestEntry", EnumUIType.Page)]
    public partial class MistForestEntry : UIViewModelBase
    {
        private GPCommon.Timer remainUITimer;
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            BtnEnter_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.MistBattleManager.BeginJoinMistForest(EnumMistRuleKind.EmrkCommon);
            });

            Btn_Edit_ButtonEx.onClick.Add(ShowPrepareView);

            Btn_Reward_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistScoreReward>();
            });

            Btn_Sweep_ButtonEx.onClick.Add(() =>
            {
                var info = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetSweepMistInfo();
                if (info != null)
                {
                    if (ResUtil.EnoughRes(info.Sweepconsume))
                    {
                        var commonRule = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule;
                        if (commonRule.CurSweepMistMapId == commonRule.CurEnterMistMapId)
                        {
                            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SweepMistReward();
                        }
                        else
                        {
                            var strLib = GameDocument.Instance.StrLib;
                            MessageBox.Invoke(strLib[333], strLib[6553], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                            {
                                if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SweepMistReward();
                                }
                            });
                        }
                    }
                    else
                    {
                        TargetManager.GoToView(TargetView.BuyMistStamia);
                    }
                }
            });
        }

        private void ShowPrepareView()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            if (view != null)
            {
                view.SetEnterType(Proto.BattleSubTypeEnum.BsteMistForest, TeamTypeEnum.TteMistForest);
            }
        }

        protected override void OnShow()
        {
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            goldCurrencyBar.SetType(MoneyType.Gold);
            EventManager.Regist(HotfixEventId.MistLocalPlayerStaminaChanged, PlayerStaminaChanged);
            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CheckShowOpenFlag();
            GameDocument.Instance.MistBattleManager.SelectMapId = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            UpdateView();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLocalPlayerStaminaChanged, PlayerStaminaChanged);
            GameDocument.Instance.MistBattleManager.SelectMapId = 0;
            remainUITimer?.TryKill();
            remainUITimer = null;
        }

        private void UpdateView()
        {
            var CurInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistWordMapInfoManager.GetEnterMapInfo();
            TitleLoopListScrollView_LoopListView.UpdateList<MapInfo, MistForestEntryTitleItem>(
                this,
                GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistWordMapInfoManager.MapInfoList,
                (item) =>
                {
                    item.OnSelectItem = OnSelectItem;
                });
            TitleLoopListScrollView_LoopListView.MovePanelToItemIndex(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistWordMapInfoManager.MapInfoList.IndexOf(CurInfo), 0);
            OnSelectItem(GameDocument.Instance.MistBattleManager.SelectMapId);
        }

        private void OnSelectItem(int mapId)
        {
            GameDocument.Instance.MistBattleManager.SelectMapId = mapId;
            PlayerStaminaChanged();
            MapInfoNode.SetMapId(mapId);
            bool isCurMap = mapId == GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            BtnEnter_ButtonEx.interactable = isCurMap;
            SweepNode.gameObject.SetActive(isCurMap);
        }

        private void PlayerStaminaChanged()
        {
            if (GameDocument.Instance.MistBattleManager.SelectMapId == GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId)
            {
                var info = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetSweepMistInfo();
                if (info != null)
                    Sweepgrid_UIControlPool.UpdateList<List<int>, ConsumeBar>(info.Sweepconsume);
            }
        }
    }
}

