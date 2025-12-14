using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;
using GPCommon;
using DG.Tweening;
using Timer = GPCommon.Timer;
using System;
using FightLogic_Hotfix.Scripts.LogicObject;
using GameClass.UI;
namespace ETHotfix
{
    [UIViewModel("EnemyIntrusionView", EnumUIType.Page)]
    public partial class EnemyIntrusionView : UIViewModelBase,IRevertableUI
    {
        private GameObjectPool m_enemyIntrusionObjectPool;
        private GameObject m_enemyIntrusionObjectTemplate;
        private string abName;
        private UIEffectObject effect;
        private UIEffectObject fireEffect;
        private List<EnemyIntrusionItem> enemies;
        private List<EnemyIntrusionBossItem> bossItems;
        private List<EnemyIntrusionRewardItem> rewardItems;
        private GPCommon.Timer _timer;
        private GPCommon.Timer _rewardTimer;
        private List<EnemyIntrusionFlyMessage> m_runningMessageList = new List<EnemyIntrusionFlyMessage>();
        private List<EnemyIntrusionFlyMessage> allMessageList = new List<EnemyIntrusionFlyMessage>();
        public int KillinfoShowCount = 0;
        UIPoolItem poolItem;
        public override CommonTools.BroadcastType broadcastType => CommonTools.BroadcastType.EMS_AllScene | CommonTools.BroadcastType.EMS_ForeignInvasion;

        private int ShowCounMax = 50;
        private float DelayShowNextTime = 2f;
        protected override void OnAwake()
        {
            rewardItems = new List<EnemyIntrusionRewardItem>();
            enemies = new List<EnemyIntrusionItem>();
            bossItems = new List<EnemyIntrusionBossItem>();
            BackBtn_ButtonEx.onClick.Add(() => Hide());

            poolItem = CreateChildController<UIPoolItem>(UIControllerBase.AssetList.UIPoolItem, VisualRoot.transform);
            poolItem.GetPrfabNameFunc = OnGetName;
            poolItem.gameObject.transform.localScale = Vector3.zero;
            BarrageToogle.onValueChanged.Add((isOn) => 
            {
                GameDocument.Instance.EnemyIntrusionManager.IsShowKillBoss = isOn;
                if (isOn==false)
                {
                    foreach (var item in allMessageList)
                    {
                        item.Hide();
                    }
                    allMessageList.Clear();
                }
                else
                {
                    EnemyIntrusionManager_OnBossKillStr();
                }
            });
            //var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(EnemyIntrusionFlyMessage));
            //abName = abInfo.UIControllerAssetBundleName;
            //var prefabName = abInfo.UIControllerAssetName;
            //GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
            //m_enemyIntrusionObjectTemplate = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            //m_enemyIntrusionObjectPool = GameObjectPool.CreateSetActivePool("EnemyIntrusionPool", gameObject.transform);
        }

        private string OnGetName(Type arg, object parameter)
        {
            if (arg == typeof(EnemyIntrusionFlyMessage))
                return UIControllerBase.AssetList.EnemyIntrusionFlyMessage;
            return string.Empty;
        }

        //状态的变化
        private void EnemyIntrusionView_OnForInvStatus(Proto.ForeignInvasionStatusEnum Status)
        {
            Info.gameObject.SetActive(Status == Proto.ForeignInvasionStatusEnum.FiseFirstStage);
            NumImage.gameObject.SetActive(Status == Proto.ForeignInvasionStatusEnum.FiseFirstStage);
            RankGo.gameObject.SetActive(Status == Proto.ForeignInvasionStatusEnum.FiseSecondStage);
            Boss_EnemyIntrusionViewBoss.gameObject.SetActive(false);
            BarrageToogle.gameObject.SetActive(false);
            switch (Status)
            {
                case Proto.ForeignInvasionStatusEnum.FiseFirstStage:
                    BossRawImage.gameObject.SetActive(false);
                    InitTime(GameDocument.Instance.EnemyIntrusionManager.BossComeTime, 619);
                    EnemyIntrusionView_OnMonsterCreateUpdate();
                    break;
                case Proto.ForeignInvasionStatusEnum.FiseTransition:
                    BossRawImage.gameObject.SetActive(false);
                    InitTime(GameDocument.Instance.EnemyIntrusionManager.EndTransitionTime, 625);
                    foreach (var item in enemies)
                    {
                        item.Dispose();
                    }
                    enemies.Clear();
                    StartCoroutine(TransitionStage());
                    break;
                case Proto.ForeignInvasionStatusEnum.FiseSecondStage:
                    BossRawImage.gameObject.SetActive(true);
                    _rewardTimer.TryKill();
                    foreach (var item in rewardItems)
                    {
                        item.Dispose();
                    }
                    rewardItems.Clear();
                    InitTime(GameDocument.Instance.EnemyIntrusionManager.BossLeavTime, 620);
                    StartCoroutine(InitBoss());
                    EnemyIntrusionManager_OnEnemyIntrusionRankUpdate();
                    EnemyIntrusionManager_OnBossKillStr();
                    break;
                case Proto.ForeignInvasionStatusEnum.FiseSettle:
                    _rewardTimer.TryKill();
                    InitTime(GameDocument.Instance.EnemyIntrusionManager.SettleTime, 3013);
                    StartCoroutine(SettleStage());
                    break;
                case Proto.ForeignInvasionStatusEnum.FiseIdleState:
                    Hide();
                    break;
            }

            #region MyRegion
            //if (Status == Proto.ForeignInvasionStatusEnum.FiseFirstStage ||
            //   Status == Proto.ForeignInvasionStatusEnum.FiseSecondStage ||
            //   Status == Proto.ForeignInvasionStatusEnum.FiseTransition)
            //{
            //    //Boss_EnemyIntrusionViewBoss.gameObject.SetActive(Status == Proto.ForeignInvasionStatusEnum.FiseSecondStage ||
            //    //    Status == Proto.ForeignInvasionStatusEnum.FiseTransition);
            //   // BgImage.gameObject.SetActive(Status == Proto.ForeignInvasionStatusEnum.FiseFirstStage);
            //    //if (Status == Proto.ForeignInvasionStatusEnum.FiseFirstStage)
            //    //{
            //    //    var manager = GameDocument.Instance.GetManager<EnemyIntrusionManager>();
            //    //    var timespan = manager.BossComeTime - CommonTools.ServerTime;
            //    //    if (timespan.TotalSeconds > 0)
            //    //    {
            //    //        _timer.TryKill();
            //    //        _timer = GPCommon.Timer.Repeat((float)timespan.TotalSeconds, 1f, () =>
            //    //        {
            //    //            var tempTime = manager.BossComeTime - CommonTools.ServerTime;
            //    //            BossComeTime_Text.text = string.Format(GameDocument.Instance.StrLib[619], tempTime.Minutes + ":" + tempTime.Seconds);
            //    //        });
            //    //    }
            //    //}
            //    //else
            //    //{
            //    //    _timer.TryKill();
            //    //}
            //}
            #endregion

        }

        private void EnemyIntrusionItemOnClick(EnemyIntrusionItem item)
        {
            var view = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
            if (view != null)
            {
                var manager = GameDocument.Instance.EnemyIntrusionManager;
                //var config = manager.GetForeignInvasionConfig(item.monsterInfoAndPos.monster.MonstetId); 
                // if (config != null)
                {
                    view.SetData(Proto.BattleSubTypeEnum.BsteForeignInvasion, item.monsterInfoAndPos.linkfightmakeid, item.monsterInfoAndPos.monster.MonsterIdx);
                }
            }
        }
        protected override void OnShow()
        {
            KillinfoShowCount = 0;
            GameDocument.Instance.EnemyIntrusionManager.OnForInvStatus += EnemyIntrusionView_OnForInvStatus;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterCreate += EnemyIntrusionView_OnMonsterCreateUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterRemoveUpdate += EnemyIntrusionManager_OnMonsterRemoveUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterkill += Manager_OnMonsterkill;
            GameDocument.Instance.EnemyIntrusionManager.OnBossKillStr += EnemyIntrusionManager_OnBossKillStr;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterKillInfo += EnemyIntrusionManager_OnMonsterKillInfo;
            GameDocument.Instance.EnemyIntrusionManager.OnBossInfo += EnemyIntrusionViewBoss_OnBossInfo;
            GameDocument.Instance.EnemyIntrusionManager.OnEnemyIntrusionRankUpdate += EnemyIntrusionManager_OnEnemyIntrusionRankUpdate; ;
            GameDocument.Instance.EnemyIntrusionManager.OnBossRefresh += EnemyIntrusionViewBoss_OnRefresh;
            dialogueGo_Image.gameObject.SetActive(false);
            BossbloodValue_Slider.gameObject.SetActive(false);
            EnemyIntrusionView_OnForInvStatus(GameDocument.Instance.EnemyIntrusionManager.StatusEnum);

            Manager_OnMonsterkill();
            EnemyIntrusionManager_OnMonsterKillInfo();
            GameDocument.Instance.FightManager.TosMonsterDifficulty(Proto.EnumFunction.ForeignInvasion);
        }

        private void EnemyIntrusionManager_OnEnemyIntrusionRankUpdate()
        {
            var mangaer = GameDocument.Instance.EnemyIntrusionManager;

            for (int i = 0; i < RankItem.Count; i++)
            {
                if (i < mangaer.rankInfo.rankingPlayerInfos.Count)
                {
                    RankItem[i].SetData(mangaer.rankInfo.rankingPlayerInfos[i]);
                    RankItem[i].SetRank(mangaer.rankInfo.rankingPlayerInfos[i].RankingIndex);
                }
                else
                {
                    RankItem[i].SetData(null);
                    RankItem[i].SetRank(i + 1);

                }
            }
            MRank.text = mangaer.rankInfo.RankNum != 0 ? mangaer.rankInfo.RankNum.ToString() : GameDocument.Instance.StrLib[614];
            MNumber.text = string.Format("{0}", mangaer.rankInfo.BaseDamage + mangaer.rankInfo.AddtionDamage);
        }

        //第一阶段杀小怪的信息
        private void EnemyIntrusionManager_OnMonsterKillInfo()
        {
            Normal_Text.text = $"{GameDocument.Instance.EnemyIntrusionManager.Normal}";
            Elite_Text.text = $"{GameDocument.Instance.EnemyIntrusionManager.Elite}";
            Addition_Text.text = $"{GameDocument.Instance.StrLib[623]}<color=#1AD941>{GameDocument.Instance.EnemyIntrusionManager.Addition / 10}</color>%";
        }

        //第二阶段其他玩家杀死BOSS推送的字符串
        private void EnemyIntrusionManager_OnBossKillStr()
        {
            if (m_runningMessageList.Count < 15 || m_runningMessageList.Where(s => s == null).Count() > 1)
            {
                var Infos = GameDocument.Instance.EnemyIntrusionManager.KillBossInfo.Where(s => s.isShow == false);

                foreach (var item in Infos)
                {
                    SendFlyMessage(item);
                }
            }
        }

        //第一阶段杀小怪后移除Item
        private void EnemyIntrusionManager_OnMonsterRemoveUpdate(List<MonsterInfoAndPos> list)
        {
            var remoItem = new List<EnemyIntrusionItem>();
            foreach (var monster in list)
            {
                foreach (var item in enemies)
                {
                    if (monster == item.monsterInfoAndPos)
                    {
                        remoItem.Add(item);
                    }
                }
            }

            foreach (var item in remoItem)
            {
                item.Dispose();
                enemies.Remove(item);
            }

        }
        //第一阶段同步剩余怪物数量
        private void Manager_OnMonsterkill()
        {
            var manager = GameDocument.Instance.EnemyIntrusionManager;
            Num_Text.text = (manager.TargetKillCount - manager.CurKilledCount).ToString();
        }
        //第一阶段更加怪物创建item
        private void EnemyIntrusionView_OnMonsterCreateUpdate()
        {
            StartCoroutine(CreateMonster());
        }

        private IEnumerator CreateMonster()
        {
            if (effect == null)
            {
                effect = CreateUIEffect(UIEffectloader.ui_gwrq_heidong_01, BlackHoleTf.transform);
            }
            yield return new WaitForSeconds(2f);
            var NullIndex = new List<int>();

            for (int i = 0; i < GameDocument.Instance.EnemyIntrusionManager.Monsters.Count; i++)
            {
                var monster = GameDocument.Instance.EnemyIntrusionManager.Monsters[i];
                if (monster != null)
                {
                    monster.TimeRun();
                    if (monster.isKill())
                    {
                        continue;
                    }
                    if (monster.PosIndex != -1)
                    {
                        var item = enemies.FirstOrDefault(s => s.monsterInfoAndPos == monster);
                        if (item == null)
                        {
                            var monsterItem = CreateItem(monster);
                            monsterItem.SetData(monster);
                        }
                    }
                    else
                    {
                        NullIndex.Clear();
                        for (int j = 0; j < pos.Count; j++)
                        {
                            var posObj = GameDocument.Instance.EnemyIntrusionManager.Monsters.FirstOrDefault(s => s.PosIndex == j);
                            if (posObj == null)
                            {
                                NullIndex.Add(j);
                            }
                        }
                        int posIndex = UnityEngine.Random.Range(0, NullIndex.Count);
                        if (posIndex < NullIndex.Count)
                        {
                            monster.PosIndex = NullIndex[posIndex];
                        }
                        else
                        {
                            monster.PosIndex = 0;
                        }
                        var monsterItem = CreateItem(monster);
                        monsterItem.SetData(monster, BlackHoleTf.transform.position, BlackHoleTf.transform);
                        NullIndex.Remove(posIndex);
                    }
                }
            }

        }

        //第二阶段Boss信息
        private void EnemyIntrusionViewBoss_OnBossInfo()
        {
            StartCoroutine(InitBoss());
        }

        //过渡阶段
        public IEnumerator TransitionStage()
        {
            if (effect == null)
            {
                effect = CreateUIEffect(UIEffectloader.ui_gwrq_heidong_01, BlackHoleTf.transform);

            }

            _rewardTimer = GPCommon.Timer.EndlessRepeat(GameDocument.Instance.EnemyIntrusionManager.Paramconfig.transitionrepeattime, RandReward, null);

            yield break;
        }

        private void RandReward()
        {
            if (rewardItems != null && rewardItems.Count < GameDocument.Instance.EnemyIntrusionManager.Paramconfig.transitionrewardmaxnum)
            {
                var i = 0;
                while (i < 100)
                {
                    if (pos != null && pos.Count > 0)
                    {
                        int posIndex = UnityEngine.Random.Range(0, pos.Count);
                        var posObj = rewardItems.FirstOrDefault(s => s.PosIndex == posIndex);
                        if (posObj == null)
                        {
                            var RewardList = CommonTools.GetRewardView(GameDocument.Instance.EnemyIntrusionManager.Paramconfig.transitionrandompool);
                            if (RewardList != null && RewardList.Count > 0)
                            {
                                int RewardIndex = UnityEngine.Random.Range(0, RewardList.Count);
                                var rewardItem = CreateChildController<EnemyIntrusionRewardItem>(UIControllerBase.AssetList.EnemyIntrusionRewardItem, pos[posIndex].transform);
                                if (rewardItem != null)
                                {
                                    rewardItem.action = RewardItemOnClick;
                                    rewardItem.SetData(RewardList[RewardIndex], RewardIndex);
                                    rewardItems.Add(rewardItem);
                                }
                                else
                                {
                                    Debug.LogError($"controllerAssetName not found {UIControllerBase.AssetList.EnemyIntrusionRewardItem}");
                                }
                                break;
                            }
                        }
                        else
                        {
                            i++;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

        }

        private void RewardItemOnClick(EnemyIntrusionRewardItem rewardItem)
        {
            GameDocument.Instance.EnemyIntrusionManager.ClaimReward(rewardItem.RewardIndex);
            if (rewardItems.Remove(rewardItem))
            {
                rewardItem.Dispose();
            }
        }

        //第二阶段Boss信息
        public IEnumerator InitBoss()
        {
            if (GameDocument.Instance.EnemyIntrusionManager.StatusEnum != Proto.ForeignInvasionStatusEnum.FiseSecondStage)
            {
                yield break;
            }
            BossRawImage.transform.localScale = GameDocument.Instance.EnemyIntrusionManager.BossShowAnim == false ? Vector3.zero : Vector3.one;
            var head = InitBossModel();
            if (GameDocument.Instance.EnemyIntrusionManager.BossShowAnim == false)
            {
                if (effect == null)
                {
                    effect = CreateUIEffect(UIEffectloader.ui_gwrq_heidong_01, BlackHoleTf.transform);
                }
                //Boss出现后先播一次吼叫动画屏幕同时抖动 抖动完出现对话对话三秒后消失 然后播放召唤动作 召唤分身 然后播放待机动画
                BossRawImage.transform.DOScale(Vector3.one, 2f);
                yield return new WaitForSeconds(2f);
                if (effect != null)
                {
                    effect.Reverse();
                }
                BossRawImage.SetUIModelAnimation(AnimationName.Skill1); //吼叫动作
                if (EnemyIntrusionViewShake != null)
                {
                    EnemyIntrusionViewShake.Shake(1f, 0.03f, 5, 5, 0, -1);
                    yield return new WaitForSeconds(1f);
                }
                dialogueText.text = GameDocument.Instance.StrLib[3011];
                dialogueGo_Image.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                ReleaseUIEffect(effect);
                effect = null;
                dialogueGo_Image.gameObject.SetActive(false);
                BossRawImage.SetUIModelAnimation(AnimationName.Action);
                yield return new WaitForSeconds(1f);
                BossRawImage.SetUIModelAnimation(AnimationName.Idle);
                GameDocument.Instance.EnemyIntrusionManager.BossShowAnim = true;
            }
            BossbloodValue_Slider.gameObject.SetActive(true);
            BarrageToogle.gameObject.SetActive(true);
            BarrageToogle.isOn = GameDocument.Instance.EnemyIntrusionManager.IsShowKillBoss;
            BossbloodValue_Slider.value = (GameDocument.Instance.EnemyIntrusionManager.BossBloodValue) * 1.0f / GameDocument.Instance.EnemyIntrusionManager.BossTotalBlood;
            if (fireEffect == null)
            {
                fireEffect = CreateUIEffect(UIEffectloader.ui_gwrq_fire_01, BlackHoleTf.transform);
            }
            if (pos != null && pos.Count > 0 &&
                GameDocument.Instance.EnemyIntrusionManager.BossInfos != null && GameDocument.Instance.EnemyIntrusionManager.BossInfos.Count > 0)
            {
                for (int i = 0; i < GameDocument.Instance.EnemyIntrusionManager.BossInfos.Count; i++)
                {
                    var boss = GameDocument.Instance.EnemyIntrusionManager.BossInfos[i];
                    if (boss != null && boss.PosIndex != -1)
                    {
                        var item = CreateChildController<EnemyIntrusionBossItem>(CommItem.AssetList.EnemyIntrusionBossItem, pos[boss.PosIndex].transform);
                        bossItems.Add(item);
                        item.action = OnClickBossItem;
                        item.SetData(boss, head);
                    }
                    else
                    {
                        int posIndex = UnityEngine.Random.Range(0, pos.Count);
                        var posObj = GameDocument.Instance.EnemyIntrusionManager.BossInfos.FirstOrDefault(s => s.PosIndex == posIndex);
                        if (posObj == null)
                        {
                            if (boss != null)
                            {
                                boss.PosIndex = posIndex;
                                var item = CreateChildController<EnemyIntrusionBossItem>(CommItem.AssetList.EnemyIntrusionBossItem, pos[boss.PosIndex].transform);
                                bossItems.Add(item);
                                item.SetData(boss, head);
                                item.action = OnClickBossItem;
                            }
                        }
                        else
                        {
                            i--;
                        }
                    }
                }
            }
        }

        //结算阶段
        public IEnumerator SettleStage()
        {
            if (GameDocument.Instance.EnemyIntrusionManager.BossShowSettleAnim == false)
            {
                BossRawImage.transform.localScale = Vector3.one;

                BossRawImage.gameObject.SetActive(true);
                InitBossModel();
                if (fireEffect == null)
                {
                    fireEffect = CreateUIEffect(UIEffectloader.ui_gwrq_fire_01, BlackHoleTf.transform);
                }

                if (bossItems != null)
                {
                    foreach (var item in bossItems)
                    {
                        if (item != null)
                        {
                            item.Dispose();
                        }
                    }
                    bossItems.Clear();
                }

                if (effect == null)
                {
                    effect = CreateUIEffect(UIEffectloader.ui_gwrq_heidong_01, BlackHoleTf.transform);
                }
                BossRawImage.SetUIModelAnimation(AnimationName.Skill1); //吼叫动作
                dialogueText.text = GameDocument.Instance.StrLib[3012];
                dialogueGo_Image.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                //dialogueGo_Image.gameObject.SetActive(false);
                BossRawImage.transform.DOScale(Vector3.zero, 2f);
                if (effect != null)
                {
                    effect.Reverse();
                }
                yield return new WaitForSeconds(2f);
                ReleaseUIEffect(fireEffect);
                ReleaseUIEffect(effect);
                BossRawImage.gameObject.SetActive(false);
                GameDocument.Instance.EnemyIntrusionManager.BossShowSettleAnim = true;
                Boss_EnemyIntrusionViewBoss.gameObject.SetActive(true);
                _timer.TryKill();
            }
            else
            {
                Boss_EnemyIntrusionViewBoss.gameObject.SetActive(true);
                _timer.TryKill();
            }

        }
        private void EnemyIntrusionViewBoss_OnRefresh()
        {
            BossbloodValue_Slider.gameObject.SetActive(true);
            BossbloodValue_Slider.value = (GameDocument.Instance.EnemyIntrusionManager.BossBloodValue) * 1.0f / GameDocument.Instance.EnemyIntrusionManager.BossTotalBlood;
        }

        private void OnClickBossItem(EnemyIntrusionBossItem item)
        {
            var view = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
            if (view != null)
            {
                view.SetData(Proto.BattleSubTypeEnum.BsteForeignInvasion, GameDocument.Instance.EnemyIntrusionManager.BossId, item.boss.Idx);
            }
        }

        //杀boss显示文字的方法
        private void SendFlyMessage(KillStrInfo killInfo)
        {
            if (KillinfoShowCount< ShowCounMax)
            {
                if (m_runningMessageList.Count < 15 || m_runningMessageList.Where(s => s == null).Count() > 1)
                {
                    killInfo.isShow = true;
                    KillinfoShowCount++;
                    //var itemGo = m_enemyIntrusionObjectPool.Get(m_enemyIntrusionObjectTemplate, gameObject.transform);
                    //itemGo.transform.localPosition = Vector3.zero;
                    //var newFlyMessage = AddMissingController<EnemyIntrusionFlyMessage>(itemGo);
                    //  var newFlyMessage = CreateChildController<EnemyIntrusionFlyMessage>(UIControllerBase.AssetList.EnemyIntrusionFlyMessage, gameObject.transform);
                    var newFlyMessage = poolItem.CreateItem<EnemyIntrusionFlyMessage>(this, gameObject.transform);
                    //newFlyMessage.gameObject.SetActive(true);
                    //newFlyMessage.gameObject.transform.localScale = Vector3.one;
                    allMessageList.Add(newFlyMessage);
                    var theIndex = m_runningMessageList.FindIndexEx(c => c == null);

                    if (theIndex >= 0) m_runningMessageList[theIndex] = newFlyMessage;
                    else
                    {
                        m_runningMessageList.Add(newFlyMessage);
                        theIndex = m_runningMessageList.Count - 1;
                    }

                    Timer.DelayAction(DelayShowNextTime, () => { m_runningMessageList[theIndex] = null; ShowkillInfo(); });

                    newFlyMessage.SetGiftMessage(killInfo.Info, async () =>
                    {
                        GameDocument.Instance.EnemyIntrusionManager.KillBossInfo.Remove(killInfo);
                        //m_enemyIntrusionObjectPool.Release(newFlyMessage.gameObject);
                        await Awaiters.NextFrame;
                        poolItem.ReleaseItem(newFlyMessage, this);
                        KillinfoShowCount--;
                        ShowkillInfo();
                    }, theIndex);
                }
            }


        }

        public void ShowkillInfo()
        {
            if (GameDocument.Instance.UIManager.GetUIViewModel<EnemyIntrusionView>().UIState == EnumViewState.Shown)
            {
                var info = GameDocument.Instance.EnemyIntrusionManager.KillBossInfo.FirstOrDefault(s => s.isShow == false);
                if (info != null)
                {
                    info.isShow = true;
                    SendFlyMessage(info);
                }
            }
        }

        //初始化时间显示
        private void InitTime(DateTime date, int strIndex)
        {
            var timespan = date - CommonTools.ServerTime;
            if (timespan.TotalSeconds > 0)
            {
                _timer.TryKill();
                _timer = GPCommon.Timer.Repeat((float)timespan.TotalSeconds, 1f, () =>
                {
                    var tempTime = date - CommonTools.ServerTime;
                    BossComeTime.text = string.Format(GameDocument.Instance.StrLib[strIndex], tempTime.Minutes + ":" + tempTime.Seconds);
                });
            }
            else
            {
                _timer.TryKill();
            }
        }
        private EnemyIntrusionItem CreateItem(MonsterInfoAndPos monster)
        {
            var item = CreateChildController<EnemyIntrusionItem>(EnemyIntrusionItem.AssetList.EnemyIntrusionItem, BgImage_Image.transform);
            item.action = EnemyIntrusionItemOnClick;
            item.gameObject.transform.SetParent(pos[monster.PosIndex].transform);
            item.gameObject.transform.localPosition = Vector2.zero;
            enemies.Add(item);
            return item;
        }

        private string InitBossModel()
        {
            var BossId = GameDocument.Instance.EnemyIntrusionManager.BossId;
            var fight = GameDocument.Instance.FightConfigManager;
            string head = string.Empty;
            BossRawImage.gameObject.SetActive(fight != null);
            if (fight != null)
            {
                var enemys = fight.GetFightMakeEnemyForUI(BossId);
                if (enemys != null && enemys.Count > 0)
                {
                    foreach (var item in enemys)
                    {
                        if (item != null && item.isBoss)
                        {
                            BossRawImage.ShowUIModel(item.petCfgId,item.petEvolutionLvl);
                            var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(item.petCfgId);
                            if (config != null)
                            {
                                head = config.petres;
                            }
                            break;
                        }
                    }
                }
            }
            return head;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.EnemyIntrusionManager.OnForInvStatus -= EnemyIntrusionView_OnForInvStatus;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterCreate -= EnemyIntrusionView_OnMonsterCreateUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterkill -= Manager_OnMonsterkill;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterRemoveUpdate -= EnemyIntrusionManager_OnMonsterRemoveUpdate;
            GameDocument.Instance.EnemyIntrusionManager.OnBossKillStr -= EnemyIntrusionManager_OnBossKillStr;
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterKillInfo -= EnemyIntrusionManager_OnMonsterKillInfo;
            GameDocument.Instance.EnemyIntrusionManager.OnEnemyIntrusionRankUpdate -= EnemyIntrusionManager_OnEnemyIntrusionRankUpdate; ;
            GameDocument.Instance.EnemyIntrusionManager.OnBossInfo -= EnemyIntrusionViewBoss_OnBossInfo;
            GameDocument.Instance.EnemyIntrusionManager.OnBossRefresh -= EnemyIntrusionViewBoss_OnRefresh;
            _timer.TryKill();
            _rewardTimer.TryKill();
            ReleaseUIEffect(effect);
            effect = null;
            ReleaseUIEffect(fireEffect);
            fireEffect = null;
            foreach (var item in enemies)
            {
                item.Dispose();
            }
            enemies.Clear();
            foreach (var item in bossItems)
            {
                item.Dispose();
            }
            bossItems.Clear();
            StopAllCoroutines();
            foreach (var item in rewardItems)
            {
                item.Dispose();
            }
            rewardItems.Clear();
            foreach (var item in GameDocument.Instance.EnemyIntrusionManager.Monsters)
            {
                item.TimePause();
            }

        }

        protected override void OnDispose()
        {
            _timer.TryKill();
            //m_enemyIntrusionObjectPool.ClearAll();
            m_enemyIntrusionObjectTemplate = null;
           // GameDocument.Instance.UIManager.ResourcesComponent.UnloadBundle(abName);
            poolItem.ReleaseChildren(gameObject.transform,this);
        }

        public void RevertUI()
        {
            foreach (var item in enemies)
            {
                item.gameObject.SetActive(false);
                item.Dispose();
            }
            enemies.Clear();
            foreach (var item in bossItems)
            {
                item.gameObject.SetActive(false);
                item.Dispose();
            }
            bossItems.Clear();
        }
    }
}

