using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class KillStrInfo
    {
        public string Info;
        public bool isShow;
        public bool mySelf;
    }
    public class EnemyIntrusionManager : GameDocManagerBase
    {
        private GPCommon.Timer _timer;

        public ForeignInvasionStatusEnum StatusEnum;
        private List<ForeignInvasionRankingReward> foreignInvasionRankingRewards;
        public List<ForeignInvasionRankingReward> ForeignInvasionRankingRewards { get => foreignInvasionRankingRewards; }
        public List<MonsterInfoAndPos> Monsters { get => monsters; set => monsters = value; }
        public int CurKilledCount { get => curKilledCount; }
        public int OpenWeekNum;
        public int DayOfWeek;
        public bool IsEnable =>
            StatusEnum == ForeignInvasionStatusEnum.FiseFirstStage ||
            StatusEnum == ForeignInvasionStatusEnum.FiseSecondStage ||
            StatusEnum == ForeignInvasionStatusEnum.FiseTransition ||
            StatusEnum == ForeignInvasionStatusEnum.FiseSettle;

        public int Normal { get => normal; }
        private int normal;
        public int Elite { get => elite; }
        private int elite;
        public int Addition { get => addition; }
        private int addition;
        public int TargetKillCount { get => targetKillCount; }
        public RankInfo rankInfo;
        public int BossId { get; set; }
        public long BossBloodValue { get; set; }
        public long BossTotalBlood { get; set; }

        public bool BossShowAnim;
        public bool BossShowSettleAnim;
        private List<MonsterInfoAndPos> monsters;

        private int curKilledCount;
        private int targetKillCount;

        public delegate void OnMonsterCreateHandle();
        public event OnMonsterCreateHandle OnMonsterCreate;

        public delegate void OnMonsterStatusUpdateHandle();
        public event OnMonsterStatusUpdateHandle OnMonsterStatusUpdate;

        public delegate void OnMonsterRemoveUpdateHandle(List<MonsterInfoAndPos> list);
        public event OnMonsterRemoveUpdateHandle OnMonsterRemoveUpdate;

        public delegate void OnEnemyIntrusionRankInfoHandle();
        public event OnEnemyIntrusionRankInfoHandle OnEnemyIntrusionRankUpdate;

        public delegate void OnForInvStatusHandle(ForeignInvasionStatusEnum Status);
        public event OnForInvStatusHandle OnForInvStatus;

        public delegate void OnBossRefreshHandle();
        public event OnBossRefreshHandle OnBossRefresh;

        public delegate void OnBossKillStrHandle();
        public event OnBossKillStrHandle OnBossKillStr;

        public delegate void OnBossInfohHandle();
        public event OnBossInfohHandle OnBossInfo;

        public delegate void OnMonsterKillInfoHandle();
        public event OnMonsterKillInfoHandle OnMonsterKillInfo;

        public DateTime ReadyEndTime;
        public DateTime BossComeTime;
        public DateTime BossLeavTime;
        public DateTime BeginTransitionTime;
        public DateTime EndTransitionTime;
        public DateTime SettleTime;

        private bool isShowKillBoss = true;

        public delegate void OnMonsterkillRefreshHandle();
        public event OnMonsterkillRefreshHandle OnMonsterkill;
        public ForeignInvasionParamConfig Paramconfig;
        public List<BossInfo> BossInfos { get => bossInfos; }
        public bool IsShowKillBoss { get => isShowKillBoss; set
            { isShowKillBoss = value;
                PlayerPrefsTool.KILLBOSSINFO.SetValue(value ? 1 : 0);
            } }

        private List<BossInfo> bossInfos;

        public List<KillStrInfo> KillBossInfo;
        protected override void OnInit()
        {
            Paramconfig = GameDocument.Instance.ExcelLoader.GetExcelData<ForeignInvasionParamConfig>()["id"][1];
            foreignInvasionRankingRewards = GameDoc.ExcelLoader.GetExcelData<ForeignInvasionRankingReward>().ToList();
            monsters = new List<MonsterInfoAndPos>();
            bossInfos = new List<BossInfo>();
            KillBossInfo = new List<KillStrInfo>();
            rankInfo = new RankInfo();
            rankInfo.rankingPlayerInfos = new List<RankingPlayerInfo>();
            StatusEnum = ForeignInvasionStatusEnum.FiseIdleState;
            isShowKillBoss = PlayerPrefsTool.KILLBOSSINFO.GetValue()==1;
        }

        public ForeignInvasionConfig GetForeignInvasionConfig(int foreignInvasionId)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<ForeignInvasionConfig>()["id"][foreignInvasionId];
        }

        public async void ClaimReward(int index)
        {
            var response = await MessageSendHelper.CsClaimtransitionreward(new CS_ClaimTransitionReward() { Index = index });
            if (response != null && response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                GetResEffectView.Invok(response.Rewards.ToList());
            }
        }

        public void RefreashMonster(string idx)
        {
            if (StatusEnum == ForeignInvasionStatusEnum.FiseFirstStage)
            {
                var req = new CS_RecreateMonster();
                req.MonsterIdx.Add(idx);
                MessageSendHelper.Send(req);
            }
        }

        [MessageHandler(MessageId.SC_RecreateMonster)]
        private void sc_RecreateMonster(SC_RecreateMonster response)
        {
            if (response != null && response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
      
                var list = new List<MonsterInfoAndPos>();
                foreach (var item in response.MonsterInfo)
                {
                    monsters.Add(new MonsterInfoAndPos(item));
                }
                OnMonsterCreate?.Invoke();
            }
            var RemoveList = new List<MonsterInfoAndPos>();
            foreach (var item in response.RemoveMonsterIdx)
            {
                var info = monsters.FirstOrDefault(s => s.monster.MonsterIdx == item);
                if (info != null)
                {
                    RemoveList.Add(info);
                    monsters.Remove(info);
                }
            }
            OnMonsterRemoveUpdate?.Invoke(RemoveList);
        }

        //第一阶段怪物信息
        [MessageHandler(MessageId.SC_MonsterInfos)]
        private void scMonsterInfos(SC_MonsterInfos response)
        {
            monsters.Clear();
            if (response != null)
            {
                foreach (var item in response.Monsters)
                {
                    var newMonster = new MonsterInfoAndPos(item);
                    monsters.Add(newMonster);
                }
                OnMonsterCreate?.Invoke();
            }
            _timer.TryKill();
            _timer = GPCommon.Timer.EndlessRepeat(Paramconfig.statusswitch, BattleStatusSwitch, null);
        }
        private void BattleStatusSwitch()
        {
            bool StatusSwitch = false;
            foreach (var item in monsters)
            {
                if (item.Battle == false)
                {
                    item.Battle = UnityEngine.Random.Range(0, 2) == 1;
                    if (item.Battle)
                    {
                        StatusSwitch = true;
                    }
                }
            }
            if (StatusSwitch)
            {
                OnMonsterStatusUpdate?.Invoke();
            }
        }


        ////刷新怪物信息
        //[MessageHandler(MessageId.SC_RefreashMonster)]
        //private void scRefreashMonster(SC_RefreashMonster response)
        //{
        //    if (response != null)
        //    {
        //        foreach (var item in response.RemoveIdx)
        //        {
        //            var monster = monsters.FirstOrDefault(s => s.monster.MonsterIdx == item);
        //            if (monster != null)
        //            {
        //                monsters.Remove(monster);
        //            }
        //        }
        //        foreach (var item in response.MonsterInfo)
        //        {
        //            monsters.Add(new MonsterInfoAndPos(item));
        //        }
        //        OnMonsterUpdate?.Invoke();
        //    }
        //}

        //外敌入侵状态
        [MessageHandler(MessageId.SC_ForInvStatus)]
        private void scForInvStatus(SC_ForInvStatus response)
        {
            StatusEnum = response.Status;
            if (response.CurOpenWeekNum!=0)
            {
                OpenWeekNum = response.CurOpenWeekNum;
            }
            if (response.DayOfWeek!=0)
            {
                DayOfWeek = response.DayOfWeek;
            }
            switch (response.Status)
            {
                case ForeignInvasionStatusEnum.FisePrepare:
                    ReadyEndTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime);
                    break;
                case ForeignInvasionStatusEnum.FiseFirstStage:
                    BossComeTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime);
                    break;
                case ForeignInvasionStatusEnum.FiseTransition:
                    {
                        _timer.TryKill();
                        foreach (var item in monsters)
                        {
                            item.KillTime();
                        }
                        monsters.Clear();
                        BeginTransitionTime = CommonTools.TimestampToDateTime(response.CurStatusStartTime);
                        EndTransitionTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime);
                    }
                    break;
                case ForeignInvasionStatusEnum.FiseSecondStage:
                    BossShowAnim = false;
                    BossLeavTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime);
                    break;
                case ForeignInvasionStatusEnum.FiseSettle:
                    //BossShowSettleAnim = false;
                    SettleTime = CommonTools.TimestampToDateTime(response.CurStatusExpireTime);
                    break;
                case ForeignInvasionStatusEnum.FiseIdleState:
                    break;
            }
            OnForInvStatus?.Invoke(response.Status);

        }

        //第一阶段击杀信息
        [MessageHandler(MessageId.SC_RemainMonsterCount)]
        private void scRemainMonsterCount(SC_RemainMonsterCount response)
        {
            if (response != null)
            {
                curKilledCount = response.AlreadyKilledCount;
                targetKillCount = response.TargetCount;
                OnMonsterkill?.Invoke();
            }
        }

        //Boss信息
        [MessageHandler(MessageId.SC_BossInfo)]
        private void scBossInfo(SC_BossInfo response)
        {
            bossInfos.Clear();
            if (response != null)
            {
                BossId = response.BossFightMakeId;
                BossTotalBlood = response.TotalBloodVolume;
                BossBloodValue = BossTotalBlood;
                bossInfos.Clear();
                foreach (var item in response.BossClones)
                {
                    bossInfos.Add(new BossInfo(item));
                }
                OnBossInfo?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_RefreshBossClone)]
        private void scRefreshBossClone(SC_RefreshBossClone response)
        {
            bossInfos.Clear();
            if (response != null)
            {
                bossInfos.Clear();
                foreach (var item in response.BossClones)
                {
                    bossInfos.Add(new BossInfo(item));
                }
                OnBossInfo?.Invoke();
            }
        }

        //刷新boss血量
        [MessageHandler(MessageId.SC_RefreashBossBV)]
        private void scRefreashBossInfo(SC_RefreashBossBV response)
        {
            if (response != null)
            {
                BossBloodValue = response.RemainBloodVolume;
                OnBossRefresh?.Invoke();
            }

        }

        //boss击杀弹幕
        [MessageHandler(MessageId.SC_BossKilledBarrage)]
        private void scBossKilledBarrage(SC_BossKilledBarrage response)
        {
            if (response != null)
            {
                if (isShowKillBoss)
                {
                    var view = GameDoc.UIManager.GetUIViewModel<EnemyIntrusionView>();
                    if (view != null && view.UIState == UIObject.EnumViewState.Shown)
                    {
                        if (KillBossInfo.Count <= 100)
                        {
                            var isSelf = GameDoc.PlayerManager.PlayerId.Equals(response.PlayerIdx);
                            KillBossInfo.Add(new KillStrInfo() { Info = response.Str, isShow = false, mySelf=isSelf});
                            OnBossKillStr?.Invoke();
                        }
                    }
                }
            }
        }
        //排名信息
        [MessageHandler(MessageId.SC_RankingInfo)]
        private void scRankingInfo(SC_RankingInfo response)
        {
            if (response != null)
            {
                rankInfo.rankingPlayerInfos = response.OtherPlayerInfos.ToList();
                rankInfo.AddtionDamage = response.AddtionDamage;
                rankInfo.BaseDamage = response.BaseDamage;
                rankInfo.RankNum = response.RankingNum;
            }
            OnEnemyIntrusionRankUpdate?.Invoke();
        }

        //怪物击杀情况
        [MessageHandler(MessageId.SC_MonsterKillCondition)]
        private void scMonsterKillCondition(SC_MonsterKillCondition response)
        {
            normal = response.Common;
            elite = response.Elite;
            addition = response.Addition;
            OnMonsterKillInfo?.Invoke();
        }
        public override void Reset()
        {
            BossShowSettleAnim = false;
            BossShowAnim = false;
            monsters.Clear();
            rankInfo = new RankInfo();
            rankInfo.rankingPlayerInfos = new List<RankingPlayerInfo>();
            _timer.TryKill();
            bossInfos.Clear();
        }
    }

    public class RankInfo
    {
        public List<RankingPlayerInfo> rankingPlayerInfos;
        public int AddtionDamage;
        public int BaseDamage;
        public int RankNum;
    }

    public class MonsterInfoAndPos
    {
        public int PosIndex;
        public MonsterInfo monster;
        public DateTime CreateTime;
        public DateTime EndTime;
        private bool battle;
        private GPCommon.Timer _timer;
        public string AttackName;
        public int linkfightmakeid;
        public int monstertype;
        public DateTime battleEndTime;
        public bool IsShow;

        public MonsterInfoAndPos(MonsterInfo info)
        {
            linkfightmakeid = info.FightMakeId;
            monstertype = info.MonsterType;
            battle = false;
            CreateTime = CommonTools.ServerTime;
            monster = info;
            PosIndex = -1;
            EndTime = CreateTime.AddSeconds(60);
            _timer.TryKill();
            IsShow = false;
        }

        public bool Battle
        {
            get => battle;
            set
            {
                battle = value;
                if (battle == true)
                {
                    AttackName = monster.Name;
                    battleEndTime = CommonTools.ServerTime.AddSeconds(UnityEngine.Random.Range(GameDocument.Instance.EnemyIntrusionManager.Paramconfig.delaytime[0], GameDocument.Instance.EnemyIntrusionManager.Paramconfig.delaytime[1]));
                    if (IsShow)
                    {
                        TimeRun();
                    }
                    //_timer.TryKill();
                    //_timer = GPCommon.Timer.DelayAction(UnityEngine.Random.Range(GameDocument.Instance.EnemyIntrusionManager.Paramconfig.delaytime[0], GameDocument.Instance.EnemyIntrusionManager.Paramconfig.delaytime[1]), () =>
                    //{
                    //    _timer.TryKill();
                    //    GameDocument.Instance.EnemyIntrusionManager.RefreashMonster(monster.MonsterIdx);
                    //});
                }
            }
        }

        public bool isKill()
        {
            return battle && CommonTools.ServerTime >= battleEndTime;
        }

        public void KillTime()
        {
            if (_timer != null)
                _timer.TryKill();
        }

        public void TimePause()
        {
            if (_timer != null)
            {
                _timer.Pause();
            }

        }

        public void TimeRun()
        {
            if (battle)
            {
                if (CommonTools.ServerTime >= battleEndTime)
                {
                    _timer.TryKill();
                    GameDocument.Instance.EnemyIntrusionManager.RefreashMonster(monster.MonsterIdx);
                }
                else if (_timer == null)
                {
                    _timer = GPCommon.Timer.DelayAction((float)(battleEndTime - CommonTools.ServerTime).TotalSeconds, () =>
                    {
                        _timer.TryKill();
                        GameDocument.Instance.EnemyIntrusionManager.RefreashMonster(monster.MonsterIdx);
                    });
                }
                else if (_timer != null)
                {
                    _timer.Progress += 0.1f;
                    _timer.Run();
                }
            }
        }
    }

    public class BossInfo
    {
        public int PosIndex;
        public float Integral;
        public string Idx;
        public string res;
        public int ShowName;
        public BossInfo(BossCloneInfo info)
        {
            PosIndex = -1;
            Idx = info.CloneIdx;
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<ForInvBossCloneCfg>()["id"][info.CloneCfgId];
            if (config != null)
            {
                Integral = config.integraladdition;
                res = config.res;
                ShowName = config.showname;
            }
        }
    }
}

