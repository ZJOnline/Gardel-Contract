using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("PetFightSettleView", EnumUIType.Window)]
    public partial class PetFightSettleView : UIViewModelBase
    {
        #region 失败建议引导

        public class SuggestionItemInfo
        {
            public string Icon;
            public int Name;
            public BackStateEnum OpenBackState;
        }
        public class SuggestionData
        {
            public int Tips;
            public List<SuggestionItemInfo> SuggestionInfos;
        }

        private static readonly SuggestionData[] SUGGESTION_DATAS =
        {
            new SuggestionData() //默认失败引导
            {
                Tips = 0,
                SuggestionInfos = new List<SuggestionItemInfo>()
                {
                    new SuggestionItemInfo() {Icon = "zjm_chongwu", Name = 3, OpenBackState = BackStateEnum.UpgradePet},
                    new SuggestionItemInfo() {Icon = "zjm_renwu", Name = 5, OpenBackState = BackStateEnum.Task},
                    new SuggestionItemInfo() {Icon = "zjm_fuwen", Name = 6, OpenBackState = BackStateEnum.RuneView},
                    new SuggestionItemInfo()
                        {Icon = "jiesuan_iocn_zhjt", Name = 19, OpenBackState = BackStateEnum.InvokePet},
                }
            },
            new SuggestionData() //训练营失败引导
            {
                Tips = 9464,
                SuggestionInfos = new List<SuggestionItemInfo>()
                {
                    new SuggestionItemInfo()
                        {Icon = "common_icon_zhufukabao", Name = 9465, OpenBackState = BackStateEnum.TrainingShop},
                    new SuggestionItemInfo()
                        {Icon = "zjm_chongwu", Name = 9466, OpenBackState = BackStateEnum.UpgradePet},
                }
            }
        };

        #endregion

        private bool m_hasRemainBattle;

        public enum FightResult
        {
            [Description("平局")]
            Draw,
            [Description("失败")]
            Lose,
            [Description("胜利")]
            Win,
            [Description("结束")]
            End
        }

        public enum BackStateEnum
        {
            None, UpgradePet, InvokePet, RuneView, Task, TheWarEquip, TrainingShop
        }

        public BackStateEnum BackState;
        FightResult m_result;
        SC_BattleResult m_resultData;
        List<Reward> tempRewards = new List<Reward>();

        protected override void OnAwake()
        {
            RewardItemTemplate.gameObject.SetActive(false);
            ArenaRewardTemplate.gameObject.SetActive(false);

            // SuggestionItem_Chongwu_ButtonEx.onClick.Add((Action)(() =>
            // {
            //     ExitBattleScene(BackStateEnum.UpgradePet);
            // }));

            // SuggestionItem_Fuwen_ButtonEx.onClick.Add((Action)(() =>
            // {
            //     this.BackState = PetFightSettleView.BackStateEnum.RuneView;
            //     ExitBattleScene();
            // }));
            //
            // SuggestionItem_JiTan_ButtonEx.onClick.Add((Action)(() =>
            // {
            //     this.BackState = PetFightSettleView.BackStateEnum.InvokePet;
            //     ExitBattleScene();
            // }));
            //
            // SuggestionItem_Renwu_ButtonEx.onClick.Add((Action)(() =>
            // {
            //     this.BackState = PetFightSettleView.BackStateEnum.Task;
            //     ExitBattleScene();
            // }));

            Btn_Quit_ButtonEx.onClick.Add(OnClickQuit);

            Btn_TryAgain_ButtonEx.onClick.Add(OnClickTryAgain);

            Btn_Detail_ButtonEx.onClick.Add((Action)(() =>
            {
                countDownTimer?.Pause();
                this.BackState = PetFightSettleView.BackStateEnum.None;
                GameDocument.Instance.FightManager.ShowCurBattleDetailView(() =>
                {
                    Second = 5;
                    OnCountDownQuit();
                    countDownTimer.Restart();
                });
            }));
        }

        private GPCommon.Timer countDownTimer;
        private int Second;
        protected override void OnShow()
        {
            WinningStreakNode.gameObject.SetActiveEx(false);

            countDownTimer.TryKill();
            Second = 5;
            countDownTimer = GPCommon.Timer.EndlessRepeat(1, OnCountDownQuit);
            OnCountDownQuit();
        }

        private void OnCountDownQuit()
        {
            Second--;

            CountDownQuitText_Text.text = string.Format(GameDocument.Instance.StrLib[2432], Second);

            if (Second == 0)
            {
                //Hide();
            }
        }

        protected override void OnClickMask() { }

        private void OnClickQuit()
        {
            BackState = BackStateEnum.None;
            ExitBattleScene();
        }

        private void OnClickTryAgain()
        {
            Hide();
            switch (m_tryAgainState)
            {
                case TryAgainState.EnterNextBattle_WithBattleWin:
                    GameDocument.Instance.FightManager.EnterNext();
                    break;
                case TryAgainState.RemainBattle_WithoutResult:
                    GameDocument.Instance.FightManager.TosEnterRemainBattle();
                    break;
                case TryAgainState.TryAgain_WithBattleLose:
                    GameDocument.Instance.FightManager.ReEnterFight();
                    break;
            }
        }

        public void ExitBattleScene()
        {
            Hide();
            FightManager fightManager = GameDocument.Instance.FightManager;
            fightManager.ExitFightScene((Action)(() =>
            {
                switch (BackState)
                {
                    case BackStateEnum.InvokePet:
                        TargetManager.GoToView(TargetView.DrawCard); break;
                    case BackStateEnum.RuneView:
                        TargetManager.GoToView(TargetView.PetRune); break;
                    case BackStateEnum.UpgradePet:
                        TargetManager.GoToView(TargetView.PetPackage); break;
                    case BackStateEnum.Task:
                        GameDocument.Instance.UIManager.ShowUI<MissionView>(); break;
                    case BackStateEnum.TheWarEquip:
                        GameDocument.Instance.UIManager.ShowUI<TheWarPlayerConsole>().SetupPage(TheWarPlayerConsole.PageEnum.Equipment); break;
                    case BackStateEnum.TrainingShop:
                        GameDocument.Instance.UIManager.ShowUI<TrainingViewShop>(); break;
                    default:
                        if (m_resultData.BattleSubType == BattleSubTypeEnum.BsteMatchArenaLeitai)
                        {
                            TargetManager.GoToView(TargetView.CrossArena);
                        }
                        else if (m_resultData.BattleSubType == BattleSubTypeEnum.BsteFestivalBoss)
                        {
                            TargetManager.GoToView(TargetView.FestivalBoss);
                        }
                        break;
                }
            }));
        }

        protected override void OnHide()
        {
            countDownTimer.TryKill();
            m_remainCountTimer.TryKill();
            RemoveAndKillTimer(autotimer);
            autotimer = null;
        }

        private List<CommItemWithName> m_runtimeRewardItems = new List<CommItemWithName>();

        public async void SetResult(PetFightSettleView.FightResult result, SC_BattleResult resultData, BattleSubTypeEnum battleSubType)
        {
            m_result = result;
            m_resultData = resultData;
            var playMode = GameDocument.Instance.FightManager.PlayMode;
            m_hasRemainBattle = resultData.RemainBattle && (playMode == BattlePlayMode.Normal || playMode == BattlePlayMode.PureLogic);
            GameDocument.Instance.MistBattleManager.BackToSafeRegion = false;

            RewardNode.SetActiveEx(false);
            SugestionsNode.SetActiveEx(false);
            TheWarSugestionNode.gameObject.SetActiveEx(false);
            ArenaNode.SetActiveEx(false);
            StarDetailNode.gameObject.SetActiveEx(false);
            SpecialStarIntroTxt_Text.gameObject.SetActiveEx(false);

            Win_IconNode.gameObject.SetActiveEx(false);
            Lose_IconNode.gameObject.SetActiveEx(false);
            Draw_IconNode.gameObject.SetActiveEx(false);
            End_IconNode.gameObject.SetActiveEx(false);
            StarBar.gameObject.SetActiveEx(false);

            VisualRoot.gameObject.SetActive(false);
            GameDocument.Instance.UIManager.ShowUI<NetWaitingMask>().ShowMask();
            await _handleReward(resultData, battleSubType);
            GameDocument.Instance.UIManager.GetUIViewModel<NetWaitingMask>()?.Hide();
            VisualRoot.gameObject.SetActive(true);

            Btn_Quit_ButtonEx.gameObject.SetActiveEx(!m_hasRemainBattle);
            //Btn_Detail_ButtonEx.gameObject.SetActiveEx(
            //    GameDocument.Instance.FightManager.BattleSubType > BattleSubTypeEnum.BsteNull
            //    && !m_hasRemainBattle
            //    );
            //---擂台赛不显示详情界面，并且倒计时10s自动退出---//
            Btn_Detail_ButtonEx.gameObject.SetActiveEx(
                GameDocument.Instance.FightManager.BattleSubType > BattleSubTypeEnum.BsteNull
                && !m_hasRemainBattle && battleSubType != BattleSubTypeEnum.BsteMatchArenaLeitai
                );
            CountDownQuitText_Text.gameObject.SetActive(false);
            if (battleSubType == BattleSubTypeEnum.BsteMatchArenaLeitai)
            {
                StartAutoQuit();
            }
            //---end---//
            _setTryAgainBtn();

            if (result == FightResult.Win)
            {
                Bg.SetSprite(UISpriteLoader.PetFightSettleView._jiesuan_settle_bg_di);
                Win_IconNode.gameObject.SetActive(true);
                AudioManager.PlaySound(10);
                _setRewardNode();
                _setStarNode(tempRewards, battleSubType);
                SetWinningStreak(resultData);
                if (battleSubType == BattleSubTypeEnum.BsteTheWar)
                {
                    EventManager.Dispatch(HotfixEventId.BattleWinAtTheWar);
                }
            }
            else if (result == FightResult.End)
            {
                Bg.SetSprite(UISpriteLoader.PetFightSettleView._jiesuan_settle_bg_di);
                End_IconNode.gameObject.SetActive(true);
                AudioManager.PlaySound(10);
                _setRewardNode();
            }
            else if (result == FightResult.Draw)
            {
                Bg.SetSprite(UISpriteLoader.PetFightSettleView._jiesuan_settle_bg_di);
                Draw_IconNode.gameObject.SetActive(true);
                AudioManager.PlaySound(12);
                if (!_setSuggestionNode(m_hasRemainBattle, battleSubType))
                {
                    _setRewardNode();
                }
            }
            else if (result == FightResult.Lose)
            {
                Bg.SetSprite(UISpriteLoader.PetFightSettleView._jiesuan_bg_di_lose);
                Lose_IconNode.gameObject.SetActive(true);
                AudioManager.PlaySound(12);
                if (!_setSuggestionNode(m_hasRemainBattle, battleSubType))
                {
                    _setRewardNode();
                }
                //迷雾森林失败会传送回安全区域,需要弹出提示
                if (battleSubType == BattleSubTypeEnum.BsteMistForest)
                {
                    GameDocument.Instance.MistBattleManager.BackToSafeRegion = true;
                }
            }

            _setArenaDetailNode(resultData, battleSubType);

            _setResultIconNodePosition();


        }
        /// <summary>
        /// 连胜标记
        /// </summary>
        /// <param name="resultData"></param>
        private void SetWinningStreak(SC_BattleResult resultData)
        {
            if (resultData.BattleSubType == BattleSubTypeEnum.BsteMatchArenaLeitai)
            {

                if (!GameDocument.Instance.ContestArenaManager.IsWinningActivity()) return;

                foreach (var d in resultData.Ext)
                {
                    if (d.Key == BattleResultExtType.CrossarenaLs)
                    {
                        Int32.TryParse(d.Parm, out int count);
                        WinningStreakNode.gameObject.SetActiveEx(count > 0);
                        if (count > 0)
                        {
                            WinningStreakNode.SetData(count);
                        }
                        break;
                    }
                }
            }
        }

        private async ETTask<List<Reward>> _handleReward(SC_BattleResult resultData, BattleSubTypeEnum battleSubType)
        {
            tempRewards.Clear();
            tempRewards.AddRange(resultData.RewardList);

            if (m_result == FightResult.Win)
            {
                switch (battleSubType)
                {
                    case BattleSubTypeEnum.BsteMistForest://迷雾森林需要显示额外奖励
                        float outTime = 0.5f;
                        await Awaiters.Until(() =>
                        {
                            outTime -= Time.deltaTime;
                            return outTime <= 0 || MistLootPack.CachedFightTreasure != null;
                        });

                        var fightTreasure = MistLootPack.CachedFightTreasure;
                        if (fightTreasure != null)
                        {
                            foreach (var reward in fightTreasure)
                            {
                                tempRewards.Add(new Reward { RewardType = reward.Type, Count = (int)reward.Num, Id = reward.Id });
                            }

                            MistLootPack.CachedFightTreasure = null;
                        }
                        break;
                }
            }
            tempRewards = tempRewards.OrderByDescending((reward) => { return RewardView.GetRewardQuality(reward.RewardType, reward.Id); }).ToList();
            return tempRewards;
        }

        private TryAgainState _calcTryAgainBtnState()
        {
            if (m_hasRemainBattle)
                return TryAgainState.RemainBattle_WithoutResult;
            else if (m_result == FightResult.Win && GameDocument.Instance.FightManager.EnableEnterNext)
                return TryAgainState.EnterNextBattle_WithBattleWin;
            else if (m_result != FightResult.Win && GameDocument.Instance.FightManager.EnableTryAgain)
                return TryAgainState.TryAgain_WithBattleLose;
            else
                return TryAgainState.NoneTryAgainBtn;
        }

        GPCommon.Timer m_remainCountTimer;
        TryAgainState m_tryAgainState;
        private void _setTryAgainBtn()
        {
            m_tryAgainState = _calcTryAgainBtnState();
            switch (m_tryAgainState)
            {
                case TryAgainState.NoneTryAgainBtn:
                    Btn_TryAgain_ButtonEx.gameObject.SetActiveEx(false);
                    break;
                case TryAgainState.TryAgain_WithBattleLose:
                    Btn_TryAgain_ButtonEx.gameObject.SetActiveEx(true);
                    Btn_TryAgain_ButtonEx.interactable = true;
                    if (GameDocument.Instance.FightManager.PlayMode == BattlePlayMode.PureLogic)
                    {
                        CooldownTryAgainBtn(3987);//手动挑战
                    }
                    else
                    {
                        TryAgainBtnText.text = GameDocument.Instance.StrLib[2431]; //再次挑战
                    }
                    break;
                case TryAgainState.RemainBattle_WithoutResult:
                    Btn_TryAgain_ButtonEx.gameObject.SetActiveEx(true);
                    Btn_TryAgain_ButtonEx.interactable = true;
                    TryAgainBtnText.text = GameDocument.Instance.StrLib[2619]; //下一场
                    break;
                case TryAgainState.EnterNextBattle_WithBattleWin:
                    Btn_TryAgain_ButtonEx.gameObject.SetActiveEx(true);
                    if (GameDocument.Instance.FightManager.PlayMode == BattlePlayMode.PureLogic)
                    {
                        CooldownTryAgainBtn(2619);
                    }
                    else
                    {
                        Btn_TryAgain_ButtonEx.interactable = true;
                        TryAgainBtnText.text = GameDocument.Instance.StrLib[2619]; //下一场
                    }
                    break;
            }
        }

        private void CooldownTryAgainBtn(int textId)
        {
            int remainCD = GameDocument.Instance.GameConfig.battlecooldown;
            Btn_TryAgain_ButtonEx.interactable = false;
            Action remainTimeAction = () =>
            {
                if (TryAgainBtnText != null && TryAgainBtnText.gameObject != null && remainCD > 0)
                {
                    TryAgainBtnText.text = string.Format(GameDocument.Instance.StrLib[3986], remainCD);
                    remainCD--;
                }
                else
                {
                    m_remainCountTimer.TryKill();
                    if (TryAgainBtnText != null && TryAgainBtnText.gameObject != null)
                    {
                        TryAgainBtnText.text = GameDocument.Instance.StrLib[textId];
                        Btn_TryAgain_ButtonEx.interactable = true;
                        if (m_tryAgainState == TryAgainState.EnterNextBattle_WithBattleWin)//当挑战成功时判断下是否需要禁用“再次挑战”按钮。（为了处理有些玩法协议在结算协议之后）
                        {
                            if (!GameDocument.Instance.FightManager.EnableEnterNext)
                                Btn_TryAgain_ButtonEx.interactable = false;
                        }
                    }
                }
            };
            remainTimeAction.Invoke();
            m_remainCountTimer = GPCommon.Timer.EndlessRepeat(1, remainTimeAction);
        }

        private void _setStarNode(IList<Reward> battleRewards, BattleSubTypeEnum subType)
        {
            var starDict = GameDocument.Instance.FightManager.GetStarDic();
            if (subType == BattleSubTypeEnum.BsteBossTower) //Boss塔的星级界面特殊处理
            {
                // bool starComplete = default;
                // int starConfId = default;
                // foreach (var item in starDict)
                // {
                //     starComplete = item.Value;
                //     starConfId = item.Key;
                //     break;
                // }
                // if (starConfId != default)
                // {
                //     SpecialStarIntroTxt_Text.gameObject.SetActiveEx(true);
                //     SpecialStarIntroTxt_PetFightSettleView_StarIntroItem.SetData(starConfId, starComplete, true);
                // }
            }
            else
            {
                if (starDict != null && starDict.Count > 0)
                {
                    StarDetailNode.gameObject.SetActiveEx(true);
                    RewardNode.gameObject.SetActiveEx(false);
                    StarBar.gameObject.SetActiveEx(true);

                    StarDetailNode.SetData(starDict, battleRewards);
                    StarBar.SetData(starDict);
                }
            }
        }

        private void _setArenaDetailNode(SC_BattleResult resultData, BattleSubTypeEnum subType)
        {
            //if (subType == BattleSubTypeEnum.BsteArena && !resultData.RemainBattle)
            //{
            //    ArenaNode.SetActive(true);
            //    var leftScoreValue = resultData.ArenaScoreBeforeChange;
            //    var rightScoreValue = leftScoreValue + resultData.ArenaScoreChange;

            //    leftValue_Text.text = leftScoreValue.ToString();
            //    rightValue_Text.text = rightScoreValue.ToString();
            //    _setArenaRewardNode();

            //    if (resultData.ArenaScoreChange >= 0)
            //    {
            //        rightValue_Text.color = Color.green;
            //        ArenaTipText_LocalizationText.text = GameDocument.Instance.StrLib[6002];
            //    }
            //    else if (resultData.ArenaScoreChange < 0)
            //    {
            //        rightValue_Text.color = Color.red;
            //        ArenaTipText_LocalizationText.text = GameDocument.Instance.StrLib[6003];
            //    }
            //}
            //else
            //{
            //    ArenaNode.SetActive(false);
            //}
            ArenaNode.SetActive(false);
        }

        private void _setResultIconNodePosition()
        {
            if (SugestionsNode.activeSelf ||
                RewardNode.activeSelf ||
                ArenaNode.activeSelf ||
                TheWarSugestionNode.gameObject.activeSelf ||
                StarDetailNode.gameObject.activeSelf)
                ResultIconNode.transform.localPosition = new Vector3(-261, 0);
            else
                ResultIconNode.transform.localPosition = new Vector3(-30, 0);
        }

        /// <summary>
        /// 通用失败实力提升
        /// </summary>
        /// <param name="data"></param>
        private void SetSuggestionUI(SuggestionData data)
        {
            SugestionsNode.SetActiveEx(true);
            if (data.Tips > 0)
            {
                SugestionTipText_LocalizationText.text = GameDocument.Instance.StrLib[data.Tips];
            }
            SuggestionGrid_UIControlPool.UpdateList<SuggestionItemInfo, PetFightSettleView_SuggestionItem>(
                SUGGESTION_DATAS[1].SuggestionInfos, OnSuggestionSetData);
        }

        private void OnSuggestionSetData(PetFightSettleView_SuggestionItem item)
        {
            item.OnClickGo = OnClickSuggestion;
        }

        private void OnClickSuggestion(BackStateEnum stateEnum)
        {
            BackState = stateEnum;
            ExitBattleScene();
        }

        private bool _setSuggestionNode(bool hasRemainBattle, BattleSubTypeEnum battleSubType)
        {
            if (battleSubType == BattleSubTypeEnum.BsteTheWar)
            {
                TheWarSugestionNode.gameObject.SetActiveEx(true);
                TheWarSugestionNode.SetRewards(tempRewards);
            }
            else if (battleSubType == BattleSubTypeEnum.BsteTraining)
            {
                SetSuggestionUI(SUGGESTION_DATAS[1]);
            }
            else if (battleSubType < BattleSubTypeEnum.BsteNull &&
                     battleSubType != BattleSubTypeEnum.BsteMistForest &&
                     battleSubType != BattleSubTypeEnum.BstePatrol &&
                     battleSubType != BattleSubTypeEnum.BsteForeignInvasion &&
                     battleSubType != BattleSubTypeEnum.BsteArena &&
                     battleSubType != BattleSubTypeEnum.BsteActivityBoss &&
                     !hasRemainBattle)
            {
                SetSuggestionUI(SUGGESTION_DATAS[0]);
            }

            return TheWarSugestionNode.gameObject.activeSelf || SugestionsNode.gameObject.activeSelf;
        }

        private void _setRewardNode()
        {
            if (tempRewards == null || tempRewards.Count == 0)
            {
                RewardNode.SetActive(false);
            }
            else
            {
                RewardNode.SetActive(true);
                foreach (var commItem in m_runtimeRewardItems)
                {
                    GameObject.Destroy(commItem.gameObject);
                }
                m_runtimeRewardItems.Clear();

                foreach (var rewardData in tempRewards)
                {
                    var go = GameObject.Instantiate(RewardItemTemplate.gameObject, RewardScroll.content.transform) as GameObject;
                    go.SetActive(true);
                    var commItemUI = AddMissingController<CommItemWithName>(go);
                    commItemUI.SetData(new RewardView(rewardData));
                    m_runtimeRewardItems.Add(commItemUI);
                }
                RewardScroll.enabled = tempRewards.Count > 8;
            }
        }

        private void _setArenaRewardNode()
        {
            RewardNode.SetActive(false);

            if (tempRewards == null || tempRewards.Count == 0)
            {
                ArenaRewardScroll.gameObject.SetActive(false);
            }
            else
            {
                ArenaRewardScroll.gameObject.SetActive(true);
                foreach (var commItem in m_runtimeRewardItems)
                {
                    GameObject.Destroy(commItem.gameObject);
                }
                m_runtimeRewardItems.Clear();

                foreach (var rewardData in tempRewards)
                {
                    var go = GameObject.Instantiate(ArenaRewardTemplate.gameObject, ArenaRewardScroll.content.transform) as GameObject;
                    go.SetActive(true);
                    var commItemUI = AddMissingController<CommItemWithName>(go);
                    commItemUI.SetData(new RewardView(rewardData));
                    m_runtimeRewardItems.Add(commItemUI);
                }
                ArenaRewardScroll.enabled = tempRewards.Count > 8;
            }
        }

        private enum TryAgainState
        {
            NoneTryAgainBtn,
            /// <summary> 再次挑战(本场失败) </summary>
            TryAgain_WithBattleLose,
            /// <summary> 剩余战斗挑战(无视战斗结果) </summary>
            RemainBattle_WithoutResult,
            /// <summary> 继续下一场(本场胜利) </summary>
            EnterNextBattle_WithBattleWin,
        }

        #region 自动退出倒计时
        GPCommon.Timer autotimer;
        private void StartAutoQuit()
        {
            int times = 0;
            CountDownQuitText_Text.gameObject.SetActive(true);
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CurrSceneLevel];
            var constT = 10;
            if (cfg != null)
            {
                constT = cfg.settletime;
            }
            CountDownQuitText_Text.text = string.Format(GameDocument.Instance.StrLib[2432], constT);
            RemoveAndKillTimer(autotimer);
            autotimer = Timer_EndlessRepeat(1, () =>
            {
                ++times;
                if (constT - times < 0)
                {
                    OnClickQuit();
                }
                else
                {
                    CountDownQuitText_Text.text = string.Format(GameDocument.Instance.StrLib[2432], constT - times);
                }
            });
        }
        #endregion
    }
}
