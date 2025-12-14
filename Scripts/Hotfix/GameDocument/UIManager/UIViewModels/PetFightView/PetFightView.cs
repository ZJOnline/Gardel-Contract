using ETHotfix.GameManager;
using ETModel;
using Excel;
using ExcelModelBase;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using GameClass.UI;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("petfightview", EnumUIType.Page, true)]
    public partial class PetFightView : UIViewModelBase, IUIUpdator, IRevertableUI
    {
        private MultiKeyDictionary<QuickChat> m_quickChatConf;
        private FightManager manager;
        private RawImage _screenImg;
        private RenderTexture _renderTexture;
        private List<UIEffectObject> _buffUIEffectList;

        private float warningThresholds = 0.2f;
        private FightBarrageControl barrageControl;
        private FightBarrageListener barrageListener;

        private Transform _fullTipTrans;

        public IPetFight_CardController PetFight_CardController => CardRegion_PetFight_CardController;

        public bool IsBarrageListenerActive
        {
            set
            {
                if (value)
                {
                    if (barrageListener == null)
                    {
                        barrageListener = CreateChildController<FightBarrageListener>(UIControllerBase.AssetList.FightBarrageListener, BarrageListenerTarget.transform);
                        barrageListener.gameObject.transform.SetAsFirstSibling();
                    }
                    else
                    {
                        barrageListener.Show();
                    }
                }
                else
                {
                    if (barrageListener != null)
                    {
                        barrageListener.Hide();
                    }
                }
            }
        }
        private Proto.BattleSubTypeEnum battleSubType;
        private string channelId;
        public override CommonTools.BroadcastType broadcastType =>
            GameDocument.Instance.FightManager.BattleSubType == Proto.BattleSubTypeEnum.BsteVirtualFight
            ? CommonTools.BroadcastType.EMS_Null
            : CommonTools.BroadcastType.EMS_AllScene | CommonTools.BroadcastType.EMS_Battle;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.FightManager;
            _fullTipTrans = FullPetTip.transform;
            Btn_FriendHelp.onClick.Add(OnFriendHelpClick);
            Btn_QuitReplay.onClick.Add(OnQuitReplay);
            Btn_QuitWatch.onClick.Add(OnQuitWatch);
            Mask.Visible = false;
            m_quickChatConf = GameDocument.Instance.ExcelLoader.GetExcelData<QuickChat>();
            QuickChat.OnClickQuickButton += QuickChat_OnClickQuickButton;

            Btn_AutoFight_Lock.onClick.Add(OnAutoFightOnUIDisable);

            Btn_AutoFight_Toggle.onValueChanged.Add((Value) =>
            {
                manager.AutoFight = Value;
                AutoFightToggleTxt_LocalizationText.text = GameDocument.Instance.StrLib[Value ? 2323 : 2019];
            });
            Btn_Giveup.onClick.Add(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333],
                    GameDocument.Instance.StrLib[2187],
                    MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                    (flag) =>
                    {
                        if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            manager.OnSurrender();
                    });
            });
            ToggleFlyMsg_CommToggle.ChoesAction = OnChoesTogBarrage;
            BtnChat_ButtonEx.onClick.Add(OnChat);
        }

        private void OnChat()
        {
            switch (GameDocument.Instance.FightManager.BattleSubType)
            {
                case Proto.BattleSubTypeEnum.BsteNull:
                    break;
                case Proto.BattleSubTypeEnum.BsteVirtualFightEdit:
                    break;
                case Proto.BattleSubTypeEnum.BsteVirtualFight:
                    break;
                case Proto.BattleSubTypeEnum.BsteMainLineCheckPoint:
                    break;
                case Proto.BattleSubTypeEnum.BsteEndlessSpire:
                    break;
                case Proto.BattleSubTypeEnum.BsteForeignInvasion:
                    break;
                case Proto.BattleSubTypeEnum.BsteMistForest:
                    break;
                case Proto.BattleSubTypeEnum.BstePatrol:
                    break;
                case Proto.BattleSubTypeEnum.BsteBreaveChallenge:
                    break;
                case Proto.BattleSubTypeEnum.BsteMineFight:
                    break;
                case Proto.BattleSubTypeEnum.BsteResourceCopy:
                    break;
                case Proto.BattleSubTypeEnum.BstePointCopy:
                    break;
                case Proto.BattleSubTypeEnum.BsteArena:
                    break;
                case Proto.BattleSubTypeEnum.BsteActivityBoss:
                    break;
                case Proto.BattleSubTypeEnum.BsteBossTower:
                    break;
                case Proto.BattleSubTypeEnum.BsteTheWar:
                    break;
                case Proto.BattleSubTypeEnum.BsteNewForeignInvasion:
                    break;
                case Proto.BattleSubTypeEnum.BsteChallengePlayer:
                    break;
                case Proto.BattleSubTypeEnum.BsteGloryRoad:
                    break;
                case Proto.BattleSubTypeEnum.BsteMatchArena:
                    break;
                case Proto.BattleSubTypeEnum.BsteTraining:
                    break;
                case Proto.BattleSubTypeEnum.BsteMatchArenaLeitai:
                    GameDocument.Instance.UIManager.ShowUI<ChatMessageView>().SetChannel(GameDocument.Instance.ChatManager.CrossArenaBattleChannel);
                    break;
                case Proto.BattleSubTypeEnum.BsteArenaMatchNormal:
                    break;
                case Proto.BattleSubTypeEnum.BsteMatchArenaRanking:
                    break;
                case Proto.BattleSubTypeEnum.BsteMagicthron:
                    break;
                case Proto.BattleSubTypeEnum.BsteOfferReward:
                    break;
                case Proto.BattleSubTypeEnum.BsteCrossArenaEvent:
                    break;
                case Proto.BattleSubTypeEnum.BsteCrossArenaPvp:
                    break;
                case Proto.BattleSubTypeEnum.BsteLtcpTeam:
                    break;
                case Proto.BattleSubTypeEnum.BsteCrazyDuel:
                    break;
                case Proto.BattleSubTypeEnum.BsteCrossArenaTop:
                    break;
            }
        }

        private void OnChoesTogBarrage(object arg1, bool arg2)
        {
            IsBarrageListenerActive = arg2;
        }

        private void OnFriendHelpClick()
        {
            if (manager.IsFightReady)
            {
                EventManager.Dispatch(EventId.RequestUseAssistance);
                Btn_FriendHelp.interactable = false;
            }
        }

        private void OnAutoFightOnUIDisable()
        {
            //TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[2107]);
        }

        protected override void OnDispose()
        {
            QuickChat.OnClickQuickButton -= QuickChat_OnClickQuickButton;
            Btn_AutoFight_Toggle.onValueChanged.RemoveAllListeners();
            Btn_Giveup.onClick.RemoveAllListeners();
            Btn_FriendHelp.onClick.RemoveAllListeners();
        }


        protected override void OnShow()
        {
            battleSubType = manager.BattleSubType;
            EventManager.Dispatch(ETModel.EventId.PetFightViewShow);
            InitRenderTexture();
            CreateBuffUIEffects();
            PlayBGM();
            InitCardPool();
            SetRoleInfo();
            SetSkillIcon();
            SetBondInfo();
            UpdateLeftRoleLifebar();
            UpdatePetNumber();

            //初始化关卡标题
            stageName.text = GameDocument.Instance.FightManager.GetCurBattleName();

            //初始化跳过战斗按钮
            Btn_Skip_PetFight_SkipBattle.InitState();
            //初始化加速按钮
            Btn_Turbo_PetFight_TurboBattle.InitState();
            //显示或隐藏助阵按钮
            Btn_FriendHelp.gameObject.SetActive(manager.HasFriendPets);
            Btn_FriendHelp.interactable = !manager.IsUsedFriendPets;

            //开启自动战斗
            bool enableAutoFight = GameDocument.Instance.FightManager.IsAutoFightUnlock();
            Btn_AutoFight_Lock.gameObject.SetActive(!enableAutoFight);
            AutoFightToggleTxt_LocalizationText.gameObject.SetActive(enableAutoFight);
            LockAutoFightTxt_LocalizationText.text = GameDocument.Instance.StrLib[2324];

            RemainEnemyBg.gameObject.SetActive(manager.BattleType == C_BattleTypeEnum.PVE && manager.EnemyPlayerInfo == null);
            RemainEnemy_Text.text = manager.LeftMonsterCount.ToString();
            bool isAutoFight = manager.AutoFight;
            Btn_AutoFight_Toggle.isOn = isAutoFight;
            AutoFightToggleTxt_LocalizationText.text = GameDocument.Instance.StrLib[isAutoFight ? 2323 : 2019];

            if (manager.BattleReadyLeftTime > 0)
                ShowCountDownEffect(manager.GetCurBattleWinDesc());
            else
                victoryCondition.text = manager.GetCurBattleWinDesc();

            AddListeners();

            CardRegion_CanvasGroup.blocksRaycasts = GameDocument.Instance.FightManager.BattleCanManual;

            SetBarrage();

            EventManager.Dispatch(ETModel.EventId.PetFightViewShowEx, (int)GameDocument.Instance.FightManager.BattleSubType, (int)GameDocument.Instance.FightManager.PlayMode);
        }

        protected override void OnHide()
        {
            EventManager.Dispatch(ETModel.EventId.PetFightViewHide);
            DisposeRenderTexture();
            DisposeBuffUIEffects();
            RemoveListeners();
        }

        private async void InitRenderTexture()
        {
            await Awaiters.NextFrame;
            _screenImg = ScreenImg_RawImage;
            var angleY = manager.SelfCamp == CampEnum.Blue ? 0 : 180;
            _screenImg.transform.localEulerAngles = new Vector3(0, angleY, 0);
            _renderTexture = RenderTexture.GetTemporary((int)_screenImg.rectTransform.rect.width, (int)_screenImg.rectTransform.rect.height, 0);
            _screenImg.texture = _renderTexture;
            Shader shader = ShaderManager.Instance.Find("Custom/UI/RenderTexture");
            Material mat = new Material(shader);
            _screenImg.material = mat;
            FightViewer.FightCameraRaw.targetTexture = _renderTexture;
        }


        private void DisposeRenderTexture()
        {
            if (_renderTexture != null)
            {
                FightViewer.FightCameraRaw.targetTexture = null;
                _screenImg.texture = null;
                GameObject.Destroy(_screenImg.material);
                RenderTexture.ReleaseTemporary(_renderTexture);
                _renderTexture = null;
            }
        }

        private void CreateBuffUIEffects()
        {
            var effectSet = GameDocument.Instance.FightManager.BuffFightUIEffectSet;
            if (effectSet.Count > 0)
            {
                _buffUIEffectList = new List<UIEffectObject>();
                foreach (var effectName in effectSet)
                {
                    _buffUIEffectList.Add(CreateUIEffect(effectName, BuffUIEffectNode.transform));
                }
            }
        }

        private void DisposeBuffUIEffects()
        {
            if (_buffUIEffectList != null)
            {
                foreach (var uiEffect in _buffUIEffectList)
                {
                    ReleaseUIEffect(uiEffect);
                }
                _buffUIEffectList.Clear();
                _buffUIEffectList = null;
            }
        }

        private void SetBarrage()
        {
            if (GameDocument.Instance.FightManager.PlayMode == BattlePlayMode.Watch)
            {
                IsBarrageListenerActive = true;
                if (manager.BattleSubType != Proto.BattleSubTypeEnum.BsteMatchArenaLeitai)
                {
                    if (barrageControl == null)
                    {
                        barrageControl = CreateChildController<FightBarrageControl>(UIControllerBase.AssetList.FightBarrageControl, gameObject.transform);
                        barrageControl.gameObject.transform.SetAsFirstSibling();
                    }
                    barrageControl.Show();
                }
                else
                {
                    if (barrageControl != null)
                    {
                        barrageControl.Hide();
                    }
                }
            }
            else
            {
                if (manager.BattleSubType == Proto.BattleSubTypeEnum.BsteMatchArenaLeitai)
                {
                    IsBarrageListenerActive = true;

                }
                else
                {
                    IsBarrageListenerActive = false;
                }
                if (barrageControl != null)
                {
                    barrageControl.Hide();
                }
            }
        }

        private void PlayBGM()
        {
            var id = GameDocument.Instance.FightManager.BattleAudioId;
            AudioManager.PlayBGM(id);
        }
        List<VibrationInfo> disablePetTeams = new List<VibrationInfo>();
        private void SetBondInfo()
        {
            if (manager.BattleBondDic.ContainsKey(manager.SelfCamp))
            {
                var selfBond = manager.PetRaceNumDic[manager.SelfCamp];
                L_BondController.SetData(selfBond, manager.SelfBasePetList);
                var enableList = VibrationManager.Ins.GetTeamVibration(manager.SelfBasePetList, disablePetTeams);
                L_ResonanceController.SetData(enableList, disablePetTeams);
            }
            if (manager.BattleBondDic.ContainsKey(manager.EnemyCamp))
            {
                var enemyBond = manager.PetRaceNumDic[manager.EnemyCamp];
                R_BondController.SetData(enemyBond, manager.EnemyBasePetList);
                var enableList = VibrationManager.Ins.GetTeamVibration(manager.EnemyBasePetList, disablePetTeams);
                R_ResonanceController.SetData(enableList, disablePetTeams);
            }
        }

        private void OnQuitReplay()
        {
            GameDocument.Instance.FightManager.QuitReplayBattle();
        }

        private void OnQuitWatch()
        {
            GameDocument.Instance.FightManager.QuitWatchBattle();
        }


        private void AddListeners()
        {
            manager.OnReceiveEnemyQuickChat += Manager_OnReceiveEnemyQuickChat;
            EventManager.Regist(EventId.PetCardsAddForUI, AddCards);
            EventManager.Regist(EventId.PetCardChangeStateForUI, ChangeCardState);
            EventManager.Regist(EventId.UpdateSelfBasementHp, UpdateLeftRoleLifebar);
            EventManager.Regist(EventId.UpdateEnemyBasementHp, UpdateRightRoleLifebar);
            EventManager.Regist(EventId.KillMonster, UpdateRemainEnemy);
            if (manager.NeedShowEnemyHpBar)
                EventManager.Regist(EventId.FightDmgBoss, UpdateBossLifebar);
            EventManager.Regist(ETModel.EventId.UsePlayerSkillForUI, OnUsePlayerSkill);
            EventManager.Regist(ETModel.EventId.UpdateAutoFight, UpdateAutoFight);
            EventManager.Regist(ETModel.EventId.BothOfflineInFight, OnBothOfflineInFight);
            EventManager.Regist(EventId.FightBeginDragCard, OnBeginDragCard);
            EventManager.Regist(EventId.FightEndDragCard, OnEndDragCard);
            EventManager.Regist(EventId.FightCancelDragCard, OnEndDragCard);
            EventManager.Regist(EventId.FightDragCard, OnDragCard);
            GameDocument.Instance.ChatManager.OnMessageUpdate += ChatManager_OnMessageUpdate;
            if (battleSubType == Proto.BattleSubTypeEnum.BsteMatchArenaLeitai)
            {
                channelId = GameDocument.Instance.ChatManager.CrossArenaBattleChannel.ChannelId;
                GameDocument.Instance.ChatManager.JoinChannelChatServices(channelId, GameDocument.Instance.ChatManager.CrossArenaBattleChannel.ChannelDesc, GameDocument.Instance.ChatManager.CrossArenaBattleChannel.IsCrossServer);
            }
        }

        private void RemoveListeners()
        {
            manager.OnReceiveEnemyQuickChat -= Manager_OnReceiveEnemyQuickChat;
            EventManager.UnRegist(EventId.PetCardsAddForUI, AddCards);
            EventManager.UnRegist(EventId.PetCardChangeStateForUI, ChangeCardState);
            EventManager.UnRegist(EventId.UpdateSelfBasementHp, UpdateLeftRoleLifebar);
            EventManager.UnRegist(EventId.UpdateEnemyBasementHp, UpdateRightRoleLifebar);
            EventManager.UnRegist(EventId.KillMonster, UpdateRemainEnemy);
            EventManager.UnRegist(EventId.FightDmgBoss, UpdateBossLifebar);
            EventManager.UnRegist(ETModel.EventId.UsePlayerSkillForUI, OnUsePlayerSkill);
            EventManager.UnRegist(ETModel.EventId.UpdateAutoFight, UpdateAutoFight);
            EventManager.UnRegist(ETModel.EventId.BothOfflineInFight, OnBothOfflineInFight);
            EventManager.UnRegist(EventId.FightBeginDragCard, OnBeginDragCard);
            EventManager.UnRegist(EventId.FightEndDragCard, OnEndDragCard);
            EventManager.UnRegist(EventId.FightCancelDragCard, OnEndDragCard);
            EventManager.UnRegist(EventId.FightDragCard, OnDragCard);
            GameDocument.Instance.ChatManager.OnMessageUpdate -= ChatManager_OnMessageUpdate;
            if (battleSubType == Proto.BattleSubTypeEnum.BsteMatchArenaLeitai)
                GameDocument.Instance.ChatManager.ExitChannelChatServices(channelId);
        }


        private void ChatManager_OnMessageUpdate(string ChannelId, string idx, string content, string playerName)
        {
            if (GameDocument.Instance.ChatManager.CrossArenaBattleChannel.ChannelId == ChannelId)
            {
                EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(string.Format(ColorStringUtil.FenHaoFormat, playerName.SetColorByForamt(ColorStringUtil.yellowForamt), content), idx == GameDocument.Instance.PlayerManager.PlayerId));
            }
        }
        private void Manager_OnReceiveEnemyQuickChat(int quickChatCode)
        {
            ShowQuickChatText(quickChatCode, false);
        }

        private void UpdateRemainEnemy()
        {
            RemainEnemy_Text.text = manager.LeftMonsterCount.ToString();
        }


        private void OnUsePlayerSkill(object data)
        {
            int skillId = (int)data;
            for (int i = 0; i < SkillItemList_PetFight_SkillItem.Count; i++)
            {
                SkillItemData itemData = SkillItemList_PetFight_SkillItem[i].Context as SkillItemData;
                if (itemData != null && skillId == itemData.SkillId)
                {
                    itemData.OnSkillStateChanged(false);
                }
            }
        }

        private void UpdateAutoFight(object data)
        {
            bool isAuto = (bool)data;
            Btn_AutoFight_Toggle.isOn = isAuto;
        }

        private void OnBothOfflineInFight()
        {
            if (GameDocument.Instance.FightManager.PlayMode == BattlePlayMode.Watch)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[9614], GameDocument.Instance.StrLib[9613], MessageBox.MessageBoxStyleFlag.BTN_OK, (callBack) =>
                {
                    GameDocument.Instance.FightManager.ExitFightScene(null);
                });
            }
        }

        private void OnBeginDragCard()
        {
            if (GameDocument.Instance.FightManager.SelfCanDropPetNum <= 0)
            {
                FullPetTip.SetActive(true);
            }
        }

        private void OnEndDragCard()
        {
            FullPetTip.SetActive(false);
        }

        private void OnDragCard()
        {
            if (FullPetTip.activeSelf)
            {
                Vector3 pos = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);
                _fullTipTrans.position = pos + new Vector3(0, 2, 0);
            }
        }

        private void SetSkillIcon()
        {
            for (int i = 0; i < SkillItemList_PetFight_SkillItem.Count; i++)
            {
                if (manager.SelfPlayerSkillList != null && manager.SelfPlayerSkillList.Count > i)
                {
                    var skillData = manager.SelfPlayerSkillList[i];
                    SkillItemList_PetFight_SkillItem[i].SetSkillData(new SkillItemData(skillData.skillId, skillData.skillLevel));
                }

                else
                    SkillItemList_PetFight_SkillItem[i].SetSkillData(null);
            }
        }

        private void UpdateRightRoleLifebar()
        {
            RoleRight.LifeBarPerValue = manager.EnemyCurHp / (float)manager.EnemyMaxHp;
        }

        private void UpdateBossLifebar(object changeValue)
        {
            RoleRight.LifeBarPerValue = manager.EnemyCurHp / (float)manager.EnemyMaxHp;
        }

        private void UpdateLeftRoleLifebar()
        {
            var perValue = manager.SelfCurHp / (float)manager.SelfMaxHp;
            RoleLeft.LifeBarPerValue = perValue;
            WarningEffect_Image.gameObject.SetActive(perValue <= warningThresholds);
        }

        private void SetRoleInfo()
        {
            RoleLeft.SetData(
                manager.SelfPlayerBaseInfo,
                manager.SelfCurHp / (float)manager.SelfMaxHp,
                false,
                GameDocument.Instance.FightManager.SelfCamp);

            if (manager.NeedShowEnemyHpBar)
            {
                RoleRight.gameObject.SetActive(true);
                RoleRight.SetData(manager.EnemyPlayerBaseInfo,
                    manager.EnemyCurHp / (float)manager.EnemyMaxHp,
                    GameDocument.Instance.FightManager.BattleRuleType == BattleRuleEnum.ActivityBoss,
                    GameDocument.Instance.FightManager.EnemyCamp
                    );
            }
            else
            {
                RoleRight.gameObject.SetActive(false);
            }
            RightCamp.SetCamp(GameDocument.Instance.FightManager.EnemyCamp);
            LeftCamp.SetCamp(GameDocument.Instance.FightManager.SelfCamp);

        }

        private void QuickChat_OnClickQuickButton(int opIndex)
        {
            manager.SendQuickChatCode(opIndex);

            ShowQuickChatText(opIndex, true);
        }

        private void ShowQuickChatText(int code, bool isSelfChat)
        {
            var target = m_quickChatConf["id"][code];
            if (target != null)
            {
                var temp = GameDocument.Instance.StrLib[target.stringresid];
                if (isSelfChat) RoleLeft.ShowChatTip(temp);
                else RoleRight.ShowChatTip(temp);
            }
        }

        public void OnUpdate()
        {
            UpdateBattleRemainTime();
        }

        int lastRemainTime = 0;
        private void UpdateBattleRemainTime()
        {
            int temp = (int)manager.BattleLeftTime;
            if (temp != lastRemainTime)
            {
                lastRemainTime = temp;
                var timeSpan = new TimeSpan(0, 0, lastRemainTime);
                timeRemain_Text.text = $"{timeSpan.Minutes}:{timeSpan.Seconds:00}";
            }
        }

        void InitCardPool()
        {
            List<PetFight_CardItem.ICardItemData> cardList = manager.GetSelfAllCardDataList();
            PetFight_CardController.InitCardPool(cardList);
        }

        void AddCard(object addData)
        {
            PetFight_CardController.AddCard(addData as PetFight_CardItem.ICardItemData);
        }

        void AddCards(object[] addDatas)
        {
            PetFight_CardController.AddCard(addDatas as PetFight_CardItem.ICardItemData[]);
        }
        private void UpdatePetNumber()
        {
            List<PetFight_CardItem.ICardItemData> cardList = manager.GetSelfAllCardDataList();
            int cardNumber = cardList.Count;
            int standyNumber = 0;
            for (int i = 0; i < cardList.Count; i++)
            {
                if (cardList[i].State == CardStateEnum.StandBy)
                    standyNumber++;
            }
            petStandyCount.text = string.Format(GameDocument.Instance.StrLib[2032], string.Format(ColorStringUtil.numberFormat1, standyNumber, cardNumber));

            //OnBattlePetNum.text = string.Format(GameDocument.Instance.StrLib[9800], GameDocument.Instance.FightManager.SelfOnBattlePetNum);
            //string str = string.Format(GameDocument.Instance.StrLib[9801], GameDocument.Instance.FightManager.SelfCanDropPetNum);
            //bool isCondition = GameDocument.Instance.FightManager.SelfCanDropPetNum > 0;
            //if (isCondition)
            //{
            //    str = str.SetColorByForamt(ColorStringUtil.greenFromat);
            //}
            //else
            //{
            //    str = str.SetColorByForamt(ColorStringUtil.redFromat);
            //}
            //CanDropPetNum.text = str;
        }

        void ChangeCardState(object indexData, object stateData)
        {
            string petIndex = indexData.ToString();
            CardStateEnum state = (CardStateEnum)stateData;
            PetFight_CardController.ChangeCardState(petIndex, state);
            UpdatePetNumber();

        }
        public RectTransform GetCardUITransByIndex(int dragCardIndex)
        {
            return PetFight_CardController.GetCardUITransByIndex(dragCardIndex) as RectTransform;

        }

        async void ShowCountDownEffect(string condition)
        {
            victoryCondition.text = condition;
            victoryBg_ContentSizeFitter.gameObject.SetActive(false);
            victoryCondition.gameObject.SetActive(false);
            await BattleCount.StartAnimation(condition, victoryBg_ContentSizeFitter.transform as RectTransform);

            if (victoryCondition != null && victoryBg_ContentSizeFitter != null)
            {
                victoryCondition.gameObject.SetActive(true);
                victoryBg_ContentSizeFitter.gameObject.SetActive(true);
            }
        }

        public void RevertUI()
        {
            if (!GameDocument.Instance.FightManager.IsInBattle)
                return;
            Btn_Skip_PetFight_SkipBattle.InitState();
            Btn_Turbo_PetFight_TurboBattle.InitState();
        }
    }

    public class CardItemData : PetFight_CardItem.ICardItemData
    {
        private PetBaseProperties m_config;
        private string _id;

        public string IconRes => GameDocument.Instance.PetViewManager.GetPetHeadIcon(m_config, EvolveLv);

        public string Id => _id;

        public int Pettype => m_config != null ? m_config.pettype : 1;
        public int PetLevel { get; }
        public int Quility { get; }

        public string GemId { get; }

        public CardStateEnum State { get; set; }

        public bool HasBornSkill { get; }

        public int PetTeamType { get; }

        public int PetId { get; set; }
        public int EvolveLv;

        public CardItemData(string id, int petId, int level, int quality, string gemId, int evolveLv, int petTeamType, CardStateEnum state, bool hasBornSkill)
        {
            _id = id;
            PetLevel = level;
            Quility = quality;
            State = state;
            GemId = gemId;
            HasBornSkill = hasBornSkill;
            PetId = petId;
            EvolveLv = evolveLv;
            var petConfig = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>();
            m_config = petConfig["petid"][petId];
            PetTeamType = petTeamType;
        }
    }

    public class SkillItemData : PetFight_SkillItem.ISkillContext
    {
        public int SkillId { get; }
        public int SkillLvl { get; }

        public bool CanCast => GameDocument.Instance.FightManager.IsSelfPlayerSkillCanUse(SkillId);

        public event Action<bool> SkillStateChanged;

        public SkillItemData(int skillId, int skillLvl)
        {
            SkillId = skillId;
            SkillLvl = skillLvl;
        }

        public void OnSkillStateChanged(bool bol)
        {
            SkillStateChanged.Invoke(bol);
        }
    }
}


