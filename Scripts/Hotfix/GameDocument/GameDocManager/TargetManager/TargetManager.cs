using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using System.Reflection;
using ExcelModelBase;

namespace ETHotfix.GameManager
{
    public class InsufficientInfo
    {
        public TargetView targetView;
        public int tipid;
        public string Icon;
    }

    public class TargetManager : GameDocManagerBase
    {
        private static Dictionary<TargetView, Action<Action>> s_handlerDict = new Dictionary<TargetView, Action<Action>>();
        private static Dictionary<TargetView, Func<string>> s_tipHandlerDict = new Dictionary<TargetView, Func<string>>();
        private static Dictionary<TargetView, Func<bool>> s_unLockHandlerDict = new Dictionary<TargetView, Func<bool>>();
        private MultiKeyDictionary<GoConfig> goConfig => GameDoc.ExcelLoader.GetExcelData<GoConfig>();
        public Dictionary<int, List<GoConfig>> dicGoConfig;
        private MultiKeyDictionary<TargetRes> targetRes => GameDoc.ExcelLoader.GetExcelData<TargetRes>();
        protected override void OnInit()
        {
            var methods = typeof(TargetManager).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                var atts = method.GetCustomAttributes(typeof(GoHandlerAttribute), true);
                if (atts == null) continue;
                foreach (var att in atts)
                {
                    if (att is GoHandlerAttribute rnAtt)
                    {
                        if (!s_handlerDict.ContainsKey(rnAtt.Type))
                        {
                            s_handlerDict.Add(rnAtt.Type, (action) =>
                            {
                                try
                                {
                                    method.Invoke(null, new object[] { action });
                                }
                                catch (Exception ex)
                                {
                                    Debug.Log(ex);
                                    throw new Exception($"{rnAtt.Type}的处理方法{method.Name}不具备有效的action参数");
                                }
                            });
                        }
                        else
                        {
                            Debug.LogError($"{rnAtt.Type}的处理逻辑发现有重复的定义:{method.Name}");
                        }
                    }
                }
            }

            methods = typeof(TargetManager).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                var atts = method.GetCustomAttributes(typeof(GoTipStringAttribute), true);
                if (atts == null) continue;
                foreach (var att in atts)
                {
                    if (att is GoTipStringAttribute rnAtt)
                    {
                        if (!s_tipHandlerDict.ContainsKey(rnAtt.Type))
                        {
                            s_tipHandlerDict.Add(rnAtt.Type, () =>
                            {
                                return (string)method.Invoke(null, new object[] { });
                            });
                        }
                        else
                        {
                            Debug.LogError($"GoTipString {rnAtt.Type}的处理逻辑发现有重复的定义:{method.Name}");
                        }
                    }
                }
            }


            methods = typeof(TargetManager).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                var atts = method.GetCustomAttributes(typeof(GoUnLockAttribute), true);
                if (atts == null) continue;
                foreach (var att in atts)
                {
                    if (att is GoUnLockAttribute rnAtt)
                    {
                        if (!s_unLockHandlerDict.ContainsKey(rnAtt.Type))
                        {
                            s_unLockHandlerDict.Add(rnAtt.Type, () =>
                            {
                                return (bool)method.Invoke(null, new object[] { });
                            });
                        }
                        else
                        {
                            Debug.LogError($"GoTipString {rnAtt.Type}的处理逻辑发现有重复的定义:{method.Name}");
                        }
                    }
                }
            }

            dicGoConfig = new Dictionary<int, List<GoConfig>>();
            dicGoConfig = goConfig.GroupBy(s => s.type).ToDictionary(s => s.Key, s => s.ToList());

        }

        public static void GoToUrl(string url)
        {
            Application.OpenURL(url);
        }

        public static void GoToView(TargetView goType, System.Action action = null)
        {
            if (s_handlerDict.ContainsKey(goType))
            {
                s_handlerDict[goType].Invoke(action);
                return;
            }
            Debug.LogError(goType + "未实现");
            return;
        }

        public static string GetLockTip(TargetView goType)
        {
            if (s_tipHandlerDict.ContainsKey(goType))
            {
                return s_tipHandlerDict[goType].Invoke();
            }
            //Debug.LogError("not find "+ goType + "in GetLockTipDic");
            return string.Empty;
        }

        public static bool GetUnLock(TargetView goType)
        {
            if (s_unLockHandlerDict.ContainsKey(goType))
            {
                return s_unLockHandlerDict[goType].Invoke();
            }
            //Debug.LogError("not find " + goType + "in GetUnLockDic");
            return false;
        }


        static bool unLock = false;

        #region showUI
        [GoHandler(TargetView.MainLine)]
        private async static void GoMainLine(Action action)
        {
            GameDocument.Instance.MainLineManager.ShowChapterId = GameDocument.Instance.MainLineManager.CurChapterId;
            await SceneSwitcher.BeginSwitchUIOnly<MainLineView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
            {
                setProgress(0.1f);
                await Awaiters.NextFrame;
                setProgress(0.5f);
                await Awaiters.NextFrame;
                setProgress(1f);
                await Awaiters.NextFrame;
                action?.Invoke();
            });
        }


        [GoHandler(TargetView.MainLineQuickHook)]
        private async static void GoMainLineQuickHook(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<MainLineQuickHook>();
        }

        [GoHandler(TargetView.MainLineHook)]
        private async static void GoMainLineHook(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<MainLineHookDesc>();
        }


        [GoHandler(TargetView.Artifact)]
        private static void GoArtifact(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainArtifact);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ArtifactView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.MainArtifact);
            }
        }

        #region pet
        [GoHandler(TargetView.PetPackage)]
        private static void GoPet(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
            action?.Invoke();
        }
        [GoHandler(TargetView.PetAwakUp)]
        private static void GoPetAwakeUp(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetEvolution);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.PetEvolution);
            }
        }
        [GoHandler(TargetView.PetPackageDebris)]
        private static void GoPetDebris(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>().ShowPage(PetBagPage.Debris);
            action?.Invoke();
        }
        [GoHandler(TargetView.PetAdvance)]
        private static void GoAdvance(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>().ShowPage(PetBagPage.PetAdvance);
            action?.Invoke();
        }
        #endregion

        [GoHandler(TargetView.MiningArea)]
        private static void GoToMiningArea(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MiningArea);
            if (unLock == false)
            {
                //GameDocument.Instance.MinecraftManager.BeginJoinMinecraft();
                //GameDocument.Instance.FarmManager.EnterFarmMine();
                var view = GameDocument.Instance.UIManager.GetUIViewModel<StoneRiftView>();
                if (view == null || view.UIState != UIObject.EnumViewState.Shown)
                {
                    GameDocument.Instance.StoneRiftManager.Enter();
                }
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.MiningArea);
            }
        }
        [GoHandler(TargetView.MistForest)]
        private static void GoMistForest(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MistForest);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<MistForestEntry>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.MistForest);
            }
        }
        [GoHandler(TargetView.PetDelegate)]
        private static void GoPetDelegate(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDelegate);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<PetDelegateMainView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.PetDelegate);
            }
        }
        [GoHandler(TargetView.Patrol)]
        private static void GoPatrol(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Patrol);
            if (unLock == false)
            {
                //GameDocument.Instance.PatrolManager.PatrolIfFinishRequest();
                GameDocument.Instance.UIManager.ShowUI<ThePatrolEnterView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.Patrol);
            }
        }
        [GoHandler(TargetView.CourageTrial)]
        private static void GoCourageTrial(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CourageTrial);
            if (unLock == false)
            {
                GameDocument.Instance.CourageTrialManager.BraveChallengeInitRequest(() => GameDocument.Instance.UIManager.ShowUI<TheCourageTrialView>());
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.CourageTrial);
            }
        }
        [GoHandler(TargetView.PetRune)]
        private static void GoPetRune(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetRuneView>().SetEquipType(EquipType.Rune);
        }
        [GoHandler(TargetView.PetGem)]
        private static void GoPetGem(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetRuneView>().SetEquipType(EquipType.Gem);
        }
        [GoHandler(TargetView.GemInscription)]
        private static void GoGemInscription(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetRuneView>().SetEquipType(EquipType.GemInscription);
        }
        [GoHandler(TargetView.EndlessSpire)]
        private async static void GoEndlessSpire(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Endless);
            if (unLock == false)
            {
                await SceneSwitcher.BeginSwitchUIOnly<EndlessSpireView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None, async (setProgress) =>
                {
                    setProgress(0.1f);
                    await Awaiters.NextFrame;
                    setProgress(1f);
                    await Awaiters.NextFrame;
                    action?.Invoke();
                });
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.Endless);
            }
        }
        [GoHandler(TargetView.ResourceBattle)]
        private static void GoResourceBattle(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.ResCopy);
            }
        }


        [GoHandler(TargetView.ArtifactRes)]
        private static void GoArtifactRes(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ArtifactRes);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.ArtifactRes);
            }
        }

        [GoHandler(TargetView.GoldenRes)]
        private static void GoGoldenRes(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.GoldenRes);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.GoldenRes);
            }
        }

        [GoHandler(TargetView.SoulRes)]
        private static void GoSoulRes(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.SoulRes);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.SoulRes);
            }
        }

        [GoHandler(TargetView.RuinsRes)]
        private static void GoRuinsRes(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RuinsRes);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.RuinsRes);
            }
        }

        [GoHandler(TargetView.RelicsRes)]
        private static void GoRelicsRes(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RelicsRes);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.RelicsRes);
            }
        }

        [GoHandler(TargetView.BossTower)]
        private static void GoBossTower(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.BossTower);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<BossTowerView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.BossTower);
            }
        }

        [GoHandler(TargetView.Dailymission)]
        private static void GoDailymission(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<MainView>();
            GameDocument.Instance.UIManager.ShowUI<MissionView>();
            action?.Invoke();
        }

        [GoHandler(TargetView.SignIn)]
        private static void GoSignIn(Action action)
        {
            //GameDocument.Instance.UIManager.ShowUI<MainView>();
            //GameDocument.Instance.UIManager.ShowUI<CumuSignInView>();
            GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.CumuSignInActivity);
            action?.Invoke();
        }


        [GoHandler(TargetView.DrawCard)]
        private static void GoDrawCard(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<DrawCardView>();
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.DrawCard);
            }
        }
        [GoHandler(TargetView.AncientCall)]
        private static void GoAncientCall(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<AncientCallView>();
        }

        #region shop
        [GoHandler(TargetView.ShopBlackMarket)]
        private static void GoShopBlackMarket(Action action)
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteBlackMarket);
        }
        [GoHandler(TargetView.ShopPet)]
        private static void GoShopPet(Action action)
        {
            ShopView.ShowShopByID(ShopTypeEnum.StePet);
        }
        [GoHandler(TargetView.ShopCourageTrial)]
        private static void GoShopCourageTrial(Action action)
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteCourageTrial);
        }
        [GoHandler(TargetView.ShopVagrant)]
        private static void GoShopVagrant(Action action)
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteVagrant);
        }
        [GoHandler(TargetView.ShopArena)]
        private static void GoShopArena(Action action)
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteArena);
        }
        #endregion

        [GoHandler(TargetView.BuyMistStamia)]
        private static void GoBuyMistStamia(Action action)
        {
            var tip = string.Empty;
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(GameDocument.Instance.ContestArenaManager.LvGrade);
            if (cfg.mist_buystaminatip > 0) {
                tip = GameDocument.Instance.StrLib[cfg.mist_buystaminatip];
            }
            var list = GameDocument.Instance.GameConfig.buymiststaminaconsume.ToList();
            list[2] = Hotfix_GameVipSeting.GetBuyStaminaConsume(list[2]);
            BuyTicketView.Invoke(new RewardView(RewardTypeEnum.RteMistStamina, 0, GameDocument.Instance.GameConfig.buymiststaminanum), list, GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.RemainingBuyStamiaTimes, () =>
            {
                GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.Buymiststamina();
            }, GameDocument.Instance.StrLib[896], tip);
        }

        [GoHandler(TargetView.ExchangeGold)]
        private static void GoExchangeGold(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<ExchangeGold>();
        }
        [GoHandler(TargetView.BuyDimaond)]
        private static void GoBuyDimaond(Action action)
        {
            GameDocument.Instance.ShopManager.ShowDiamondShopView();
        }
        [GoHandler(TargetView.Recharge)]
        private static void GoRecharge(Action action)
        {
            if (!GameDocument.Instance.GameConfig.islockpayment)
            {
                GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.Recharge);
            }
            else
            {
            }
        }
        [GoHandler(TargetView.FreeCaptiveAnimals)]
        private static void GoFreeCaptiveAnimals(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge);
            if (unLock == false)
            {
                GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>().ShowPage(PetBagPage.Leave);
                action?.Invoke();
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.PetDischarge);
            }
        }
        [GoHandler(TargetView.Vip)]
        private static void GoVip(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.Privilege);
        }

        [GoHandler(TargetView.VipShop)]
        private static void GoVipShop(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.VipShop);
        }


        [GoHandler(TargetView.MonthlyCard)]
        private static void GoMonthlyCard(Action action)
        {
            if (!GameDocument.Instance.GameConfig.islockvip)
                GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.Monthly);
        }



        [GoHandler(TargetView.EnemyIntrusion)]
        private static void GoEnemyIntrusion(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ForeignInvasion);
            if (unLock == false)
            {
                if (GameDocument.Instance.ActivityManager.EnemyIntrusionActivity.State == Activity.EnumActivityState.Activiting)
                {
                    GameDocument.Instance.UIManager.ShowUI<EnemyIntrusionView>();
                    action?.Invoke();
                }
            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.ForeignInvasion);
            }

        }

        [GoHandler(TargetView.FriendView)]
        private static void GoFriendView(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<FriendView>();
            action?.Invoke();
        }
        [GoHandler(TargetView.Arena)]
        private static void GoArena(Action action)
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Arena);
            if (unLock == false)
            {
                GameDocument.Instance.ArenaManager.RequestClaimArenaInfo(() =>
                {
                    if (string.IsNullOrEmpty(PlayerPrefsUtils.GetString(PlayerPrefsUtils.OpenLeagueMatchKey)))
                    {
                        GameDocument.Instance.UIManager.ShowUI<ArenaView>();
                    }
                    else
                    {
                        GameDocument.Instance.ArenaManager.ReqRankingInfo(() =>
                        {
                            GameDocument.Instance.UIManager.ShowUI<ArenaLeagueMatchView>();
                        });

                    }
                    action?.Invoke();
                });

            }
            else
            {
                CommonTools.FunctionUnLcokTips(EnumFunction.Arena);
            }
        }
        [GoHandler(TargetView.BuyGrowthFund)]
        private static void GoBuyGrowthFund(Action action)
        {
            RewardView rewardView = new RewardView(GameDocument.Instance.GameConfig.growthfundprice[0], GameDocument.Instance.GameConfig.growthfundprice[1], GameDocument.Instance.GameConfig.growthfundprice[2]);
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1338], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, rewardView, (it) =>
            {
                if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    if (ResUtil.TryUseResNotShowTip(GameDocument.Instance.GameConfig.growthfundprice))
                    {
                        GameDocument.Instance.GrowthFundManager.CsBuyGrowthFund();
                    }
                }
            }, GameDocument.Instance.StrLib[1339]);
            action?.Invoke();
        }
        [GoHandler(TargetView.NoviceCredit)]
        private static void GoNoviceCredit(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<ActivityNoviceCreditView>();
            action?.Invoke();
        }
        [GoHandler(TargetView.DayActivity)]
        private static void GoDayActivity(Action action)
        {
            if (GameDocument.Instance.ActivityManager.DayActivity != null)
            {
                GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.DayActivity);
                action?.Invoke();
            }

        }

        [GoHandler(TargetView.WeekActivity)]
        private static void GoWeekActivity(Action action)
        {
            if (GameDocument.Instance.ActivityManager.WeekActivity != null)
            {
                GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.WeekActivity);
                action?.Invoke();
            }

        }

        [GoHandler(TargetView.MonthActivity)]
        private static void GoMonthActivity(Action action)
        {
            if (GameDocument.Instance.ActivityManager.MonthActivity != null)
            {
                GameDocument.Instance.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.MonthActivity);
                action?.Invoke();
            }
        }

        [GoHandler(TargetView.FirstPayView)]
        private static void GoFirstPayView(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<FirstPayView>();
            action?.Invoke();
        }
        [GoHandler(TargetView.PetRestore)]
        private static void GoPetRestStone(Action action)
        {
            GameDocument.Instance.PetViewManager.currentSetting.SetPetRestore(DischargeMode.PetBack);
            GameDocument.Instance.UIManager.ShowUI<PetPackageMainUI>();
            GameDocument.Instance.PetViewManager.currentSetting.RestPetRestore();
        }

        [GoHandler(TargetView.Qualifying)]
        private static void GoQualifying(Action action)
        {
            QualifyingView.ShowView();
        }
        [GoHandler(TargetView.CrossArena)]
        private static void GoCrossArena(Action action)
        {
            GameDocument.Instance.ContestArenaManager.EnterView();
            action?.Invoke();
        }

        [GoHandler(TargetView.MagicThron)]
        private async static void GoMagicThron(Action action)
        {
            var b = await GameDocument.Instance.ShuraArenaManager.Send_CS_MagicThronPanel();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<ShuraArenaView>();
            }
            action?.Invoke();
        }

        [GoHandler(TargetView.OfferReward)]
        private static async void GoOfferReward(Action action)
        {
            bool b = await GameDocument.Instance.OfferRewardManager.InitOfferReward();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<OfferRewardView>();
                action?.Invoke();
            }
        }

        [GoHandler(TargetView.CompareFight)]
        private static async void GoCompareFight(Action action)
        {
            bool b = await GameDocument.Instance.CompareFightManager.InitCompareFight();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightView>();
                action?.Invoke();
            }
        }

        [GoHandler(TargetView.StoneRiftSkill)]
        private static async void GoStoneRiftSkill(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<StoneRiftSkillView>();
            action?.Invoke();
        }

        [GoHandler(TargetView.FestivalBoss)]
        private static async void GoFestivalBoss(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<FestivalBossView>();
            action?.Invoke();
        }
        [GoHandler(TargetView.PetEscape)]
        private static async void GoPetEscape(Action action)
        {
            GameDocument.Instance.UIManager.ShowUI<PetEscapeActivityView>();
            action?.Invoke();
        }

        [GoHandler(TargetView.StarrySkyTreasure)]
        private static async void GoStarrySkyTreasure(Action action)
        {
            GameDocument.Instance.StarrySkyTreasureManager.EnterView();
            action?.Invoke();
        }        
        
        #endregion


        //----------------------------------------------------------------------我是分割线---------------------------------------------------------------------
        //----------------------------------------------------------------------我是分割线---------------------------------------------------------------------
        //----------------------------------------------------------------------我是分割线---------------------------------------------------------------------













        #region tip
        [GoTipString(TargetView.Qualifying)]
        private static string GoQualifyingTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfMatchArena);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.EfMatchArena);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.Arena)]
        private static string GoArenaTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Arena);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.Arena);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.Comment)]
        private static string GoCommentTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Comment);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.Comment);
            }
            return string.Empty;
        }


        [GoTipString(TargetView.MainLineQuickHook)]
        private static string GoMainLineQuickHookTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.QuickOnHook);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.QuickOnHook);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.MainLineHook)]
        private static string GoMainLineHookTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.AutoOnHook);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.AutoOnHook);
            }
            return string.Empty;
        }


        [GoTipString(TargetView.MainLine)]
        private static string GoMainLineTip()
        {
            return string.Empty;
        }

        #region pet
        [GoTipString(TargetView.PetPackage)]
        private static string GoPetTip()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.PetAwakUp)]
        private static string GoPetAwakeTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetEvolution);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.PetEvolution);
            }
            return string.Empty;
        }
        [GoTipString(TargetView.PetPackageDebris)]
        private static string GoPetDebrisTip()
        {
            return string.Empty;
        }
        #endregion
        [GoTipString(TargetView.MiningArea)]
        private static string GoToMiningAreaTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MiningArea);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.MiningArea);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.MistForest)]
        private static string GoMistForestTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MistForest);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.MistForest);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.PetDelegate)]
        private static string GoPetDelegateTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDelegate);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.PetDelegate);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.Patrol)]
        private static string GoPatrolTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Patrol);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.Patrol);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.CourageTrial)]
        private static string GoCourageTrialTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CourageTrial);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.CourageTrial);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.BossTower)]
        private static string GoBossTowerTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.BossTower);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.BossTower);
            }
            return string.Empty;
        }


        [GoTipString(TargetView.PetRune)]
        private static string GoPetRuneTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.MainEquipment);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.PetGem)]
        private static string GoPetGem()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.MainPetGem);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.GemInscription)]
        private static string GoGemInscription()
        {
            //unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.gemi);
            //if (unLock)
            //{
            //    return CommonTools.GetFunctionUnLcokTip(EnumFunction.MainPetGem);
            //}
            return string.Empty;
        }

        [GoTipString(TargetView.EndlessSpire)]
        private static string GoEndlessSpireTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Endless);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.Endless);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.ResourceBattle)]
        private static string GoResourceBattleTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.ResCopy);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.DrawCard)]
        private static string GoDrawCardTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.DrawCard);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.AncientCall)]
        private static string GoAncientCallTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.SignIn)]
        private static string GoSignInTip()
        {

            return string.Empty;
        }

        #region shop
        [GoTipString(TargetView.ShopBlackMarket)]
        private static string GoShopBlackMarketTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.ShopPet)]
        private static string GoShopPetTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.ShopCourageTrial)]
        private static string GoShopCourageTrialTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.ShopVagrant)]
        private static string GoShopVagrantTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.BuyMistStamia)]
        private static string GoBuyMistStamiaTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.ShopArena)]
        private static string GoShopArenaTip()
        {
            return string.Empty;
        }

        #endregion

        [GoTipString(TargetView.ExchangeGold)]
        private static string GoExchangeGoldTip()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.BuyDimaond)]
        private static string GoBuyDimaondTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.Recharge)]
        private static string GoRechargeTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.FreeCaptiveAnimals)]
        private static string GoFreeCaptiveAnimalsTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.PetDischarge);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.ArtifactRes)]
        private static string GoArtifactResTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ArtifactRes);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.ArtifactRes);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.GoldenRes)]
        private static string GoGoldenResTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.GoldenRes);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.GoldenRes);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.SoulRes)]
        private static string GoSoulResTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.SoulRes);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.SoulRes);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.RuinsRes)]
        private static string GoRuinsResTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RuinsRes);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.RuinsRes);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.RelicsRes)]
        private static string GoRelicsResTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RelicsRes);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.RelicsRes);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.Vip)]
        private static string GoVipTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.EnemyIntrusion)]
        private static string GoEnemyIntrusion()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.FriendView)]
        private static string GoFriendView()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.BuyGrowthFund)]
        private static string GoBuyGrowthFund()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.NoviceCredit)]
        private static string GoNoviceCredit()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.Dailymission)]
        private static string GoDailymission()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.WeekActivity)]
        private static string GoWeekActivity()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.DayActivity)]
        private static string GoDayActivity()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.MonthActivity)]
        private static string GoMonthActivity()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.FirstPayView)]
        private static string GoFirstPayView()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.PetRestore)]
        private static string GoPetRestStoneView()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.CrossArena)]
        private static string GoCrossArenaTip()
        {
            unLock = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CrossArena);
            if (unLock)
            {
                return CommonTools.GetFunctionUnLcokTip(EnumFunction.CrossArena);
            }
            return string.Empty;
        }

        [GoTipString(TargetView.MagicThron)]
        private static string GoMagicThronTip()
        {
            return string.Empty;
        }

        [GoTipString(TargetView.OfferReward)]
        private static string GoOfferRewardTip()
        {
            return string.Empty;
        }
        [GoTipString(TargetView.CompareFight)]
        private static string GoCompareFightTip()
        {
            return string.Empty;
        }
        #endregion



        #region unLockLevel
        [GoUnLock(TargetView.Qualifying)]
        private static bool GoQualifyingUnLockLeveL()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfMatchArena);

        }


        [GoUnLock(TargetView.Arena)]
        private static bool GoArenaUnLockLeve()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Arena);

        }

        [GoUnLock(TargetView.Comment)]
        private static bool GoCommentUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Comment);
        }



        [GoUnLock(TargetView.MainLine)]
        private static bool GoMainLineUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainLine);
        }


        [GoUnLock(TargetView.MainLineQuickHook)]
        private static bool GoMainLineQuickHook()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.QuickOnHook);
        }

        [GoUnLock(TargetView.MainLineHook)]
        private static bool GoMainLineHook()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.AutoOnHook);
        }


        #region pet
        [GoUnLock(TargetView.PetPackage)]
        private static bool GoPetUnlockLevel()
        {
            return false;
        }
        [GoUnLock(TargetView.PetAwakUp)]
        private static bool GoPetAwakeUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetEvolution);
        }
        [GoUnLock(TargetView.PetPackageDebris)]
        private static bool GoPetDebrisUnlockLevel()
        {
            return false;
        }
        #endregion
        [GoUnLock(TargetView.MiningArea)]
        private static bool GoToMiningAreaUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MiningArea);
        }

        [GoUnLock(TargetView.MistForest)]
        private static bool GoMistForestUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MistForest);
        }

        [GoUnLock(TargetView.PetDelegate)]
        private static bool GoPetDelegateUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDelegate);
        }

        [GoUnLock(TargetView.MagicThron)]
        private static bool GoMagicThronUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MagicThron);
        }

        [GoUnLock(TargetView.Patrol)]
        private static bool GoPatrolUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Patrol);
        }

        [GoUnLock(TargetView.CourageTrial)]
        private static bool GoCourageTrialUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.CourageTrial);
        }

        [GoUnLock(TargetView.BossTower)]
        private static bool GoBossTowerUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.BossTower);
        }


        [GoUnLock(TargetView.PetRune)]
        private static bool GoPetRuneUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment);
        }
        [GoUnLock(TargetView.PetGem)]
        private static bool GoPetGemUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem);
        }

        [GoUnLock(TargetView.EndlessSpire)]
        private static bool GoEndlessSpireUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Endless);
        }

        [GoUnLock(TargetView.ResourceBattle)]
        private static bool GoResourceBattleUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy);
        }

        [GoUnLock(TargetView.DrawCard)]
        private static bool GoDrawCardUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.DrawCard);
        }

        [GoUnLock(TargetView.AncientCall)]
        private static bool GoAncientCallUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.SignIn)]
        private static bool GoSignInUnlockLevel()
        {
            return false;
        }

        #region shop
        [GoUnLock(TargetView.ShopBlackMarket)]
        private static bool GoShopBlackMarketUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.ShopPet)]
        private static bool GoShopPetUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.ShopCourageTrial)]
        private static bool GoShopCourageTrialUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.ShopVagrant)]
        private static bool GoShopVagrantUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.ShopArena)]
        private static bool GoShopArenaUnlockLevel()
        {
            return false;
        }

        #endregion

        [GoUnLock(TargetView.ExchangeGold)]
        private static bool GoExchangeGoldUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.BuyDimaond)]
        private static bool GoBuyDimaondUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.Recharge)]
        private static bool GoRechargeUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.FreeCaptiveAnimals)]
        private static bool GoFreeCaptiveAnimalsUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PetDischarge);
        }

        [GoUnLock(TargetView.Vip)]
        private static bool GoVipUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.EnemyIntrusion)]
        private static bool GoEnemyIntrusionUnlockLevel()
        {
            return false;
        }
        [GoUnLock(TargetView.FriendView)]
        private static bool GoFriendUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.BuyGrowthFund)]
        private static bool GoBuyGrowthFundUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.NoviceCredit)]
        private static bool GoNoviceCreditUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.Dailymission)]
        private static bool GoDailymissionUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.WeekActivity)]
        private static bool GoWeekActivityUnlockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.DayActivity)]
        private static bool GoDayActivityUnLockLevel()
        {
            return false;
        }
        [GoUnLock(TargetView.MonthActivity)]
        private static bool GoMonthActivityUnLockLevel()
        {
            return false;
        }
        [GoUnLock(TargetView.FirstPayView)]
        private static bool GoFirstPayUnLockLevel()
        {
            return false;
        }
        [GoUnLock(TargetView.PetRestore)]
        private static bool GoPetRestStoneUnLockLevel()
        {
            return false;
        }

        [GoUnLock(TargetView.ArtifactRes)]
        private static bool GoArtifactResUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ArtifactRes);
        }

        [GoUnLock(TargetView.GoldenRes)]
        private static bool GoGoldenResUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.GoldenRes);
        }

        [GoUnLock(TargetView.SoulRes)]
        private static bool GoSoulResUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.SoulRes);
        }

        [GoUnLock(TargetView.RuinsRes)]
        private static bool GoRuinsResUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RuinsRes);
        }

        [GoUnLock(TargetView.RelicsRes)]
        private static bool GoRelicsResUnlockLevel()
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.RelicsRes);
        }

        #endregion

        public bool GoConfigExist(int type, int id)
        {
            if (dicGoConfig.ContainsKey(type))
            {
                var Gos = dicGoConfig[type];
                if (Gos != null)
                {
                    var goConfig = Gos.FirstOrDefault(s => s.configid == id);
                    return goConfig != null;
                }
            }
            return false;
        }

        public TargetRes FindTargetResConfigById(TargetView id)
        {
            var config = targetRes["id"][(int)id];
            return config;
        }
        public int GetCountByTargetView(TargetView targetView, int sunType = 0)
        {
            var count = 0;
            switch (targetView)
            {
                case TargetView.MainLine:
                    count = GameDoc.MainLineManager.TodayFreeMaxOnHookTimeQuick - GameDoc.MainLineManager.TodayOnHookTimeQuick;
                    return count > 0 ? count : 0;
                case TargetView.PetPackage:
                    break;
                case TargetView.PetAwakUp:
                    break;
                case TargetView.PetPackageDebris:
                    break;
                case TargetView.MiningArea:
                    return 0;
                case TargetView.MistForest:
                    return GameDoc.MistBattleManager.RuleLoader.CommonRule.DailyFreeEntryCount;
                case TargetView.PetDelegate:
                    break;
                case TargetView.Patrol:
                    break;
                case TargetView.CourageTrial:
                    break;
                case TargetView.PetRune:
                    break;
                case TargetView.EndlessSpire:
                    break;
                case TargetView.ResourceBattle:
                    var conf = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(sunType);
                    if (conf != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(sunType))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[sunType];
                            count = resCopy.BuyTimes + conf.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf.challengetimes;
                        }
                    }
                    break;
                case TargetView.ArtifactRes:
                    var conf3 = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(3);
                    if (conf3 != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(3))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[3];
                            count = resCopy.BuyTimes + conf3.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf3.challengetimes;
                        }
                    }
                    break;
                case TargetView.RelicsRes:
                    var conf1 = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(1);
                    if (conf1 != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(1))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[1];
                            count = resCopy.BuyTimes + conf1.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf1.challengetimes;
                        }
                    }
                    break;
                case TargetView.GoldenRes:
                    var conf5 = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(5);
                    if (conf5 != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(5))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[5];
                            count = resCopy.BuyTimes + conf5.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf5.challengetimes;
                        }
                    }
                    break;
                case TargetView.RuinsRes:
                    var conf4 = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(4);
                    if (conf4 != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(4))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[4];
                            count = resCopy.BuyTimes + conf4.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf4.challengetimes;
                        }
                    }
                    break;
                case TargetView.SoulRes:
                    var conf2 = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(2);
                    if (conf2 != null)
                    {
                        if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(2))
                        {
                            var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[2];
                            count = resCopy.BuyTimes + conf2.challengetimes - resCopy.ChallengeTimes;
                            return count > 0 ? count : 0;
                        }
                        else
                        {
                            return conf2.challengetimes;
                        }
                    }
                    break;

                case TargetView.DrawCard:
                    break;
                case TargetView.AncientCall:
                    break;
                case TargetView.ShopBlackMarket:
                    break;
                case TargetView.ShopPet:
                    break;
                case TargetView.ShopCourageTrial:
                    break;
                case TargetView.ShopVagrant:
                    break;
                case TargetView.ShopArena:
                    break;
                case TargetView.ExchangeGold:
                    count = GameDoc.ExchangeGoldManager.FreeCountMax - GameDoc.ExchangeGoldManager.PlayerManager.ExchangeGold.GoldExTimes;
                    return count > 0 ? count : 0;
                case TargetView.Recharge:
                    break;
                case TargetView.FreeCaptiveAnimals:
                    break;
                case TargetView.Vip:
                    break;
                case TargetView.EnemyIntrusion:
                    break;
                case TargetView.FriendView:
                    break;
                case TargetView.Arena:
                    count = GameDoc.ArenaManager.ArenaConfig.dailyfreetimes - GameDoc.ArenaManager.TodayFreeChallengeTimes;
                    return count > 0 ? count : 0;
                case TargetView.BuyGrowthFund:
                    break;
                case TargetView.NoviceCredit:
                    break;
                case TargetView.BossTower:
                    {
                        //var normal = GameDocument.Instance.BossTowerManager.NomarlbossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
                        //var normalSumCount = normal.Sum(s => s.passLimit);
                        //foreach (var item in normal)
                        //{
                        //    normalSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
                        //}
                        //var normalCount = normalSumCount - normal.Sum(s => s.passCount);

                        //var difficu = GameDocument.Instance.BossTowerManager.DifficultbossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
                        //var DifficuSumCount = difficu.Sum(s => s.passLimit);
                        //foreach (var item in difficu)
                        //{
                        //    DifficuSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
                        //}
                        //var difficuCount = DifficuSumCount - difficu.Sum(s => s.passCount);

                        //var Unbeat = GameDocument.Instance.BossTowerManager.UnbeatablebossTowerInfos.Where(s => GameDocument.Instance.PlayerManager.PlayerLv >= s.UnLevel);
                        //var UnbeatSumCount = Unbeat.Sum(s => s.passLimit);
                        //foreach (var item in Unbeat)
                        //{
                        //    UnbeatSumCount += GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes;
                        //}
                        //var unbeatCount = UnbeatSumCount - Unbeat.Sum(s => s.passCount);
                        return GameDoc.BossTowerManager.TodayRemainingTime;
                    }
                    break;
                case TargetView.Dailymission:
                    break;
                case TargetView.WeekActivity:
                    break;
                case TargetView.DayActivity:
                    break;
                case TargetView.MonthActivity:
                    break;
                default:
                    break;
            }
            return 0;
        }

        public float allMinecraftResprogress()
        {
            var resMax = 0;
            var resCur = 0;
            foreach (var item in GameDoc.MinecraftManager.ProducLimit.Values)
            {

                resMax += item.FinalLimitValue;
                resCur += item.CurrentValue;
            }
            return (resCur * 1.0f) / resMax;
        }

        public List<InsufficientInfo> FindByItem(int type, int id)
        {
            if (dicGoConfig.ContainsKey(type))
            {
                var Gos = dicGoConfig[type];
                if (Gos != null)
                {
                    var goConfig = Gos.FirstOrDefault(s => s.configid == id);
                    if (goConfig != null)
                    {
                        return GetInfos(goConfig.drops);
                    }
                }
            }
            return new List<InsufficientInfo>();
        }

        public List<InsufficientInfo> PetGemDropInfos()
        {
            var a = goConfig["id"][37];
            if (a != null)
            {
                return GetInfos(a.drops);
            }
            return new List<InsufficientInfo>();
        }

        private List<InsufficientInfo> GetInfos(string drops)
        {
            var infos = new List<InsufficientInfo>();
            var funs = drops.Split('|');
            foreach (var item in funs)
            {
                var fun = item.Split(',');
                if (fun.Length == 2)
                {
                    var functionId = -1;
                    var tipsId = -1;
                    int.TryParse(fun[0], out functionId);
                    int.TryParse(fun[1], out tipsId);
                    if (functionId != -1 && tipsId != -1)
                    {
                        infos.Add(new InsufficientInfo() { tipid = tipsId, targetView = (TargetView)(functionId) });
                    }
                }
            }
            return infos;
        }

        public override void Reset()
        {
            unLock = false;
        }
    }
    /// <summary>
    /// 注意这里根据配置修改的，所以不能随意改变数值
    /// </summary>
    public enum TargetView
    {
        /// <summary>
        /// 主线
        /// </summary>
        MainLine,
        /// <summary>
        /// 宠物背包
        /// </summary>
        PetPackage,
        /// <summary>
        /// 宠物觉醒
        /// </summary>
        PetAwakUp,
        /// <summary>
        /// 宠物背包里的碎片
        /// </summary>
        PetPackageDebris,
        /// <summary>
        /// 矿区
        /// </summary>
        MiningArea,
        /// <summary>
        /// 迷雾森林
        /// </summary>
        MistForest,
        /// <summary>
        /// 宠物委托
        /// </summary>
        PetDelegate,
        /// <summary>
        /// 巡逻队
        /// </summary>
        Patrol,
        /// <summary>
        /// 勇气试炼
        /// </summary>
        CourageTrial,
        /// <summary>
        /// 宠物符文
        /// </summary>
        PetRune,
        /// <summary>
        /// 无尽尖塔
        /// </summary>
        EndlessSpire,
        /// <summary>
        /// 资源副本
        /// </summary>
        ResourceBattle,
        /// <summary>
        /// 抽卡
        /// </summary>
        DrawCard,
        /// <summary>
        /// 远古召唤
        /// </summary>
        AncientCall,
        /// <summary>
        /// 商店 黑市
        /// </summary>
        ShopBlackMarket,
        /// <summary>
        /// 商店 宠物
        /// </summary>
        ShopPet,
        /// <summary>
        /// 商店 勇气
        /// </summary>
        ShopCourageTrial,
        /// <summary>
        /// 商店 流浪者小屋
        /// </summary>
        ShopVagrant,
        /// <summary>
        /// 竞技场商店
        /// </summary>
        ShopArena,
        /// <summary>
        /// 兑换金币
        /// </summary>
        ExchangeGold,
        /// <summary>
        /// 充值
        /// </summary>
        Recharge,
        /// <summary>
        /// 放生
        /// </summary>
        FreeCaptiveAnimals,
        /// <summary>
        /// vip
        /// </summary>
        Vip,
        /// <summary>
        /// 外敌入侵
        /// </summary>
        EnemyIntrusion,
        /// <summary>
        /// 好友
        /// </summary>
        FriendView,
        /// <summary>
        /// 进入竞技场
        /// </summary>
        Arena,
        /// <summary>
        /// 成长基金
        /// </summary>
        BuyGrowthFund,
        /// <summary>
        /// 新手积分（现在叫七日目标）
        /// </summary>
        NoviceCredit,
        /// <summary>
        /// boss塔
        /// </summary>
        BossTower,
        /// <summary>
        /// 每日任务
        /// </summary>
        Dailymission,
        /// <summary>
        /// 周礼包
        /// </summary>
        WeekActivity,
        /// <summary>
        /// 日礼包
        /// </summary>
        DayActivity,
        /// <summary>
        /// 月礼包
        /// </summary>
        MonthActivity,
        /// <summary>
        /// 评论
        /// </summary>
        Comment,
        /// <summary>
        /// 月卡
        /// </summary>
        MonthlyCard,
        /// <summary>
        /// 首充
        /// </summary>
        FirstPayView,
        /// <summary>
        /// 签到
        /// </summary>
        SignIn,
        /// <summary>
        /// 重订契约
        /// </summary>
        PetRestore,
        ArtifactRes, //神器遗迹
        SoulRes,     ////灵魂遗迹
        RuinsRes,    //觉醒遗迹
        RelicsRes,    //生命遗迹
        GoldenRes,    //黄金遗迹
        BuyDimaond,   //购买钻石
        BuyMistStamia, //购买迷雾森林体力
        Qualifying,  //匹配竞技场
        Artifact,  //神器
        CrossArena, //擂台赛
        OfferReward,    //悬赏
        CompareFight,   //切磋
        MainLineQuickHook,//主线快速挂机
        MainLineHook,//主线挂机
        /// <summary>
        /// 宝石
        /// </summary>
        PetGem,
        /// <summary>
        /// 宝石铭文
        /// </summary>
        GemInscription,
        /// <summary>
        /// 宠物进阶
        /// </summary>
        PetAdvance,
        /// <summary>
        /// 新矿区科技树
        /// </summary>
        StoneRiftSkill,
        MagicThron,//魔法王座
        /// <summary>
        /// 假日boss
        /// </summary>
        FestivalBoss,
        /// <summary>
        /// Vip商店
        /// </summary>
        VipShop,
        /// <summary>
        /// 魔灵大躲避
        /// </summary>
        PetEscape,
        /// <summary>
        /// 星空宝藏
        /// </summary>
        StarrySkyTreasure,
    }
    [AttributeUsage(AttributeTargets.Method)]
    public class GoHandlerAttribute : Attribute
    {
        public TargetView Type { get; }
        public GoHandlerAttribute(TargetView type)
        {
            Type = type;
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public class GoTipStringAttribute : Attribute
    {
        public TargetView Type { get; }
        public GoTipStringAttribute(TargetView type)
        {
            Type = type;
        }
    }


    [AttributeUsage(AttributeTargets.Method)]
    public class GoUnLockAttribute : Attribute
    {
        public TargetView Type { get; }
        public GoUnLockAttribute(TargetView type)
        {
            Type = type;
        }
    }
}