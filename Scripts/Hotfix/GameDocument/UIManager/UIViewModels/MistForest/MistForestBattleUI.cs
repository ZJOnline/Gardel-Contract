using ETHotfix.GameManager;
using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using GameClass.UI;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CommonTools;

namespace ETHotfix
{
    [UIViewModel("MistForestBattleUI", EnumUIType.Page)]
    public partial class MistForestBattleUI : UIViewModelBase, IRevertableUI
    {
        public const string BossRankUi = "MistRuleUI_SimpleRank";
        public const Char VerticalBarChar = '|';
        public override CommonTools.BroadcastType broadcastType => BroadcastType.EMS_AllScene | BroadcastType.EMS_Mist;
        private PlayerUnit m_localPlayer;
        private PlayerUnit LocalPlayer
        {
            get { return m_localPlayer; }
            set
            {
                m_localPlayer = value;
            }
        }
        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;
        private List<UIControllerBase> m_mistRulesUI = new List<UIControllerBase>();
        private Dictionary<string, UIControllerBase> m_mistRulesDicUI = new Dictionary<string, UIControllerBase>();
        private MistTaskUnitGuider _taskUnitGuider;

        private MistUnitHudMgr m_hudMgr;
        private Dictionary<string, Transform> GridDic = new Dictionary<string, Transform>();

        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            Mask.Visible = false;
            MistUnitHud.gameObject.SetActive(false);
            m_hudMgr = new MistUnitHudMgr(MistUnitHudNode.transform, MistUnitHud.gameObject);

            MovePad_MovePad.OnDirectChanged += ControlLocalPlayerMove;
            UpdateLogicMaskState();
            RefreshMoveControlType();

            safeRegionStateChanged = new Action<object>(
                (unitId_obj) =>
            {
                UpdateUIForSafeRegion();
            });

            backButton_ButtonEx.onClick.Add(OnClickBackBtn);
            foreach (var item in GridList)
            {
                GridDic.Add(item.name, item.transform);
            }
        }

        protected override void OnDispose()
        {
            m_hudMgr?.Dispose();
            m_hudMgr = null;
            _taskUnitGuider = null;
            MovePad_MovePad.OnDirectChanged -= ControlLocalPlayerMove;
        }

        protected override async void OnShow()
        {
            if (m_battleManager.MistEnv == null)
            {
                Hide();
                Debug.LogError("MistEnvironment is null , ui will hide");
                return;
            }

            await Awaiters.Until(() => m_battleManager.MistEnv.LocalPlayer != null);

            if (gameObject.Equals(null)) return;
            if (UIState != EnumViewState.Shown) return;

            AddListeners();
            InitRuleUI();
            RefreshUI();
            OnItemDropped();

            if (GameDocument.Instance.MistBattleManager.BackToSafeRegion)
            {
                GameDocument.Instance.MistBattleManager.BackToSafeRegion = false;
                await 0.5f;
                TipsView.ShowTipsView(MistBattleEnvironment.LocalStringGetter(2491));
            }

            //显示缓存的限时任务奖励
            if (GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.MissionRewardCache != null)
            {
                CommGetView.Invoke(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.MissionRewardCache);
                GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.MissionRewardCache = null;
            }

            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.TryShowSweepTaskFinishView();
        }

        protected override void OnHide()
        {
            m_hudMgr?.Hide();
            RemoveListeners();
            DisposeRuleUI();
            LocalPlayer = null;
        }

        private void AddListeners()
        {
            m_battleManager.OnUnitRemoved += M_battleManager_OnUnitRemoved;
            m_battleManager.MistEnv.OnErrorOp += MistEnv_OnErrorOp;
            m_battleManager.MistEnv.OnSwitchMap += MistEnv_OnSwitchMap;
            m_battleManager.MistEnv.OnRemainUpdateLogicStateChanged += UpdateLogicMaskState;

            EventManager.Regist(ETModel.EventId.OnMistHudVisibleChange, OnHudVisibleChange);
            EventManager.Regist(ETModel.EventId.OnMistDropedItemInfo, OnItemDropped);
            EventManager.Regist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, safeRegionStateChanged);
            EventManager.Regist(ETModel.EventId.OnMistMoveControlTypeChanged, RefreshMoveControlType);
            EventManager.Regist(EventId.OnMistNBTaskUnitAddOrRemove, RefreshTaskUnitGuider);
            EventManager.Regist(EventId.OnMistNewBieTaskStateChanged, RefreshTaskUnitGuider);
            EventManager.Regist(EventId.OnMistLocalPlayerWaitingDeadState, RefreshWaitingDeadState);
        }

        private void RemoveListeners()
        {
            m_battleManager.OnUnitRemoved -= M_battleManager_OnUnitRemoved;
            if (m_battleManager.MistEnv != null)
            {
                m_battleManager.MistEnv.OnErrorOp -= MistEnv_OnErrorOp;
                m_battleManager.MistEnv.OnSwitchMap -= MistEnv_OnSwitchMap;
                m_battleManager.MistEnv.OnRemainUpdateLogicStateChanged -= UpdateLogicMaskState;
            }

            EventManager.UnRegist(ETModel.EventId.OnMistHudVisibleChange, OnHudVisibleChange);
            EventManager.UnRegist(ETModel.EventId.OnMistDropedItemInfo, OnItemDropped);
            EventManager.UnRegist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, safeRegionStateChanged);
            EventManager.UnRegist(ETModel.EventId.OnMistMoveControlTypeChanged, RefreshMoveControlType);
            EventManager.UnRegist(EventId.OnMistNBTaskUnitAddOrRemove, RefreshTaskUnitGuider);
            EventManager.UnRegist(EventId.OnMistNewBieTaskStateChanged, RefreshTaskUnitGuider);
            EventManager.UnRegist(EventId.OnMistLocalPlayerWaitingDeadState, RefreshWaitingDeadState);
        }

        private void InitRuleUI()
        {
            foreach (var item in GameDocument.Instance.MistBattleManager.CurrentMapRuleUIList)
            {

                if (!m_mistRulesDicUI.ContainsKey(item))
                {
                    bool first = false;
                    Transform parentTf = UiRoot.transform;
                    var name = item;
                    if (item.Contains(VerticalBarChar))
                    {
                        var array = item.Split(VerticalBarChar);
                        if (array.Length == 2)
                        {
                            string parentName = array[1];
                            name = array[0];
                            if (GridDic.TryGetValue(parentName, out var parent))
                            {
                                parentTf = parent;
                            }
                            else
                            {
                                Debug.LogError($"{parentName}未在GridList中找到");
                                continue;
                            }
                        }
                    }
                    else if (item.Equals(BossRankUi))
                    {
                        first = true;
                        parentTf = TopRoot_ContentSizeFitter.gameObject.transform;
                    }
                    var controll = CreateChildController(name, parentTf);
                    if (first)
                    {
                        controll.gameObject.transform.SetAsFirstSibling();
                    }
                    if (controll != null)
                    {
                        m_mistRulesUI.Add(controll);
                        m_mistRulesDicUI.Add(item, controll);
                    }
                }
                else
                {
                    m_mistRulesDicUI[item].gameObject.SetActive(true);
                }
            }
        }

        private void DisposeRuleUI()
        {
            foreach (var item in m_mistRulesUI)
            {
                //item.gameObject.SetActive(false);
                item.Dispose();
            }
            m_mistRulesUI.Clear();
            m_mistRulesDicUI.Clear();
        }

        public void RefreshUI()
        {
            if (gameObject.Equals(null)) return;
            if (UIState != EnumViewState.Shown) return;

            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;

            EventManager.Dispatch(HotfixEventId.MistUIRefresh);

            InitHuds();
            UpdateUIForSafeRegion();
            ControlLocalPlayerMove();
            UpdateLogicMaskState();
            RefreshTaskUnitGuider();
            RefreshWaitingDeadState();
            foreach (var item in m_mistRulesUI)
            {
                if (item is IMistRuleUI ruleUI) ruleUI.Refresh();
            }
        }

        private void OnItemDropped()
        {
            // 屏蔽道具丢失弹窗
            //if (MistLootPack.CachedDropedItem.Count > 0)
            //    GameDocument.Instance.UIManager.ShowUI<MistDropWindow>();
        }

        private void OnClickBackBtn()
        {
            if (m_localPlayer == null) return;

            if (m_localPlayer.IsInSafeRegion)
            {
                if (MistBattleEnvironment.Instance.ConnectVirtualServer)
                {
                    m_battleManager.ExitMistBattle();
                }
                else
                {
                    MessageBox.Invoke(
                        GameDocument.Instance.StrLib[333],
                        GameDocument.Instance.StrLib[2492],
                        MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, async (flag) =>
                        {
                            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                m_battleManager.TosLeaveMistForest();
                            }
                        });
                }
            }
            else
            {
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
            }
        }

        private void UpdateLogicMaskState()
        {
            if (MistBattleEnvironment.Instance == null) UpdateLogicMask.gameObject.SetActive(true);
            else
            {
                if (MistBattleEnvironment.Instance.LogicUpdateRemain <= 0)
                {
                    UpdateLogicMask.gameObject.SetActive(true);
                }
                else
                {
                    UpdateLogicMask.gameObject.SetActive(false);
                }
            }
        }

        private void RefreshTaskUnitGuider()
        {
            var taskData = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.NewBieTaskData;
            if (taskData == null || taskData.Status != Proto.MissionStatusEnum.MseUnFinished)
            {
                RemoveTaskGuider();
                return;
            }
            List<MistUnit> guideTargetList = MistBattleEnvironment.Instance.UnitSystem.GuideTaskUnitList;
            int count = guideTargetList.Count;
            if (count == 0)
            {
                RemoveTaskGuider();
                return;
            }

            MistUnit selectTarget = null;
            for (var i = 0; i < count; i++)
            {
                var target = guideTargetList[i];
                if (target.NewbieTaskId == taskData.CfgId)
                {
                    selectTarget = target;
                    break;
                }
            }
            if (selectTarget == null)
            {
                RemoveTaskGuider();
            }
            else
            {
                AddTaskGuider(selectTarget);
            }
        }

        private void AddTaskGuider(MistUnit guideTarget)
        {
            if (_taskUnitGuider == null)
            {
                _taskUnitGuider = CreateChildController<MistTaskUnitGuider>("MistTaskUnitGuider");
            }
            _taskUnitGuider.SetGuideTarget(guideTarget);
        }

        private void RemoveTaskGuider()
        {
            if (_taskUnitGuider != null)
            {
                DisposeChildController(_taskUnitGuider);
                _taskUnitGuider = null;
            }
        }

        private async void RefreshWaitingDeadState()
        {
            var localPlayer = MistBattleEnvironment.Instance.LocalPlayer;
            bool isWaitingDeadState = localPlayer.WaitingDeadState;
            if (isWaitingDeadState)
            {
                float startTime = Time.time;
                var buffConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistBuffConfig>()["id"][MistBuffId.WAITING_DEAD_STATE];
                var lifeTime = buffConfig.lifetime;
                await Awaiters.Until(() =>
                {
                    return Time.time - startTime >= lifeTime || localPlayer.BuffSlot.GetBuff(MistBuffId.WAITING_DEAD_STATE) != null;
                });
                var buff = localPlayer.BuffSlot.GetBuff(MistBuffId.WAITING_DEAD_STATE);
                if(buff != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<Mist_ResurrectionView>().SetCD(buff.CurrentLife);
                }
            }
            else
            {
                GameDocument.Instance.UIManager.GetUIViewModel<Mist_ResurrectionView>()?.Hide();
            }
        }

        private void MistEnv_OnErrorOp(EnumErrorOp errorType, int[] paramArray)
        {
            EventManager.Dispatch(HotfixEventId.MistErrorBroadcastTextAdd, errorType, paramArray);
        }

        private void M_battleManager_OnUnitRemoved(MistUnit unit)
        {
            RemoveHud(unit);
        }

        private void OnHudVisibleChange(object unit, object visible)
        {
            MistUnit mistUnit = (MistUnit)unit;
            bool isVisible = (bool)visible;
            if (isVisible)
            {
                CreateHud(mistUnit);
            }
            else
            {
                RemoveHud(mistUnit);
            }
        }
        private void MistEnv_OnSwitchMap(int mapId)
        {
            GameDocument.Instance.UIManager.ShowUI<MistLevelWindow>().AskEnterMap(mapId, async () =>
             {
                 var response = await MessageSendHelper.CsApplyexchangemistroom(new CS_ApplyExchangeMistRoom { NewMapId = mapId });
                 if (response.RetCode != MistRetCode.MrcSuccess)
                 {
                     TipsView.ShowTipsView(response.RetCode);
                 }
             });
        }

        private Action<object> safeRegionStateChanged;

        private void InitHuds()
        {
            foreach (var unit in m_battleManager.MistEnv.UnitSystem.GetAllUnit())
            {
                if (unit.CanLocalPlayerSeeHud)
                {
                    CreateHud(unit);
                }
            }
        }

        private void CreateHud(MistUnit unit)
        {
            if (unit.UseNamePlate)
            {
                m_hudMgr?.CreateHud(unit);
            }
        }
        private void RemoveHud(MistUnit removingUnit)
        {
            if (removingUnit.UseNamePlate)
            {
                m_hudMgr?.RemoveHud(removingUnit);
            }
        }


        private void UpdateUIForSafeRegion()
        {
            if (m_localPlayer == null) return;

            if (Title != null && Title.gameObject != null)
            {
                if (BackIcon != null && BackIcon.gameObject != null)
                {
                    Title.text = GameDocument.Instance.StrLib[m_localPlayer.IsInSafeRegion ? 32 : 100420];
                    BackIcon.SetSprite(m_localPlayer.IsInSafeRegion ? UISpriteLoader.UIBase._common_button_fanhui : UISpriteLoader.MistForestBattleUI._mwsl_fanhui);
                }
            }
        }


        private void ControlLocalPlayerMove()
        {
            if (m_localPlayer != null)
            {
                m_localPlayer.SetTowardEveryFrame(MovePad_MovePad.Direct);
            }
        }

        private void RefreshMoveControlType()
        {
            if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MovePad)
            {
                MovePad_MovePad.Show();
            }
            else
            {
                MovePad_MovePad.Hide();
            }
        }

        public void RevertUI()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv != null && GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
            {
                GameDocument.Instance.ChatManager.JoinChannelChatServices(GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId, "迷雾森林队伍");
            }
        }
    }
}

