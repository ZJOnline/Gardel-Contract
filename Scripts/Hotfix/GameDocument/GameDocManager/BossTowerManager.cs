using System;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class BossTowerInfo
    {
        public int id;
        public int passLimit;
        public int UnLevel;
        public BossTowerConfig towerConfig;
        public int passCount;
        public int fightMakeId;
        public bool sink;//若其后关卡可扫荡，则沉底
        /// <summary>
        /// 今日购买次数
        /// </summary>
        public int todayBuy;
        /// <summary>
        /// 额外可用次数
        /// </summary>
        public int otherTime;
        /// <summary>
        /// true代表当前是首通(没有通过该关卡)
        /// </summary>
        public bool isFirst = true;
        public List<int> selfbuffs = new List<int>();
        public List<int> enemybuffs = new List<int>();
        public BossTowerInfo(BossTowerConfig towerConfig, int fightmakeid, FightMakeBuff buffConfig)
        {
            this.towerConfig = towerConfig;
            id = towerConfig.id;
            passLimit = towerConfig.passlimit;
            UnLevel = towerConfig.unlevel;
            this.fightMakeId = fightmakeid;
            passCount = 0;
            if (buffConfig != null)
            {
                selfbuffs.AddRange(buffConfig.selfbuffs);
                enemybuffs.AddRange(buffConfig.enemybuffs);
            }
        }

    }

    public class BossTowerReward
    {
        public RewardView Reward;
        public bool IsFirst;
        public BossTowerReward(RewardView reward, bool first)
        {
            Reward = reward;
            IsFirst = first;
        }
    }
    /// <summary>
    /// 购买次数的方式
    /// </summary>
    public enum BossTowerBuyType
    {
        VIP = 0,
        ITEM = 1
    }

    public class BossTowerManager : GameDocManagerBase, IEnemyFightPowerManger
    {
        private MultiKeyDictionary<BossTowerConfig> bossTowerConfigs => GameDoc.ExcelLoader.GetExcelData<BossTowerConfig>();
        private MultiKeyDictionary<BuffDisplayCfg> BuffDisplayCfg => GameDoc.ExcelLoader.GetExcelData<BuffDisplayCfg>();

        private MultiKeyDictionary<FightMakeBuff> FightMakeBuffCfg => GameDoc.ExcelLoader.GetExcelData<FightMakeBuff>();
        //public List<BossTowerInfo> NomarlbossTowerInfos;
        //public List<BossTowerInfo> DifficultbossTowerInfos;
        public List<BossTowerInfo> UnbeatablebossTowerInfos;
        //public List<BossTowerBuff> NomarlbossTowerBuffs;
        //public List<BossTowerBuff> DifficultbossTowerBuffs;
        //public List<BossTowerBuff> UnbeatablebossTowerBuffs;
        public bool UnLockNewBossInfo;
        private bool GetData;

        public BossTowerInfo CurSelectTowerInfo;

        public int TodayAlreadyChallengeTimes;
        public int LastSelectIndex = 0;
        public int TodayVipBuyTime;//（包括用道具购买的次数）
        public int TodayVipUseTime;
        public int TodayItemBuyTime;//使用风暴之钥购买的次数
        public long ItemNum => GameDocument.Instance.BagManager.GetItemNumber((int)ItemIDEnum.BossTowerKey);//风暴之钥拥有数量
        public delegate void OnDataUpdateHandle();
        public event OnDataUpdateHandle OnDataUpdate;
        public int TodayRemainingTime => GameDoc.PlayerManager.VipAddition.bosstowerchallengetimes - TodayAlreadyChallengeTimes;

        public List<int> CanSweeps { get => canSweeps; }

        public BattleSubTypeEnum BattleType => BattleSubTypeEnum.BsteBossTower;

        public bool IsMonseterPowerFromSever => false;

        private List<int> NomarlFightMakes = new List<int>();
        private List<int> DifficultFightMakes = new List<int>();
        private List<int> UnbeatableFightMakes = new List<int>();

        public List<int> VipRedPoint = new List<int>();

        // public Func<ETTask> OnBuyVipTimes;
        public Action OnRequestFightORSweep;

        protected override void OnInit()
        {
            //NomarlbossTowerInfos = new List<BossTowerInfo>();
            //DifficultbossTowerInfos = new List<BossTowerInfo>();
            UnbeatablebossTowerInfos = new List<BossTowerInfo>();
            //NomarlbossTowerBuffs = new List<BossTowerBuff>();
            //DifficultbossTowerBuffs = new List<BossTowerBuff>();
            //UnbeatablebossTowerBuffs = new List<BossTowerBuff>();
            GetData = false;
            InitData();
            GameDoc.PlayerManager.OnLevelUpdate += PlayerManager_OnLevelUpdate;
            // OnBuyVipTimes += GetBossTowerInfo;
        }

        private void InitData()
        {
            var configlist = bossTowerConfigs.ToList();
            var count = configlist.Count;
            BossTowerConfig config;
            for (int i = 0; i < count; ++i)
            {
                config = configlist[i];
                UnbeatablebossTowerInfos.Add(new BossTowerInfo(config, config.unbeatablefightmakeid, GetBuffDispByFightMakeId(config.unbeatablefightmakeid)));
                UnbeatableFightMakes.Add(config.unbeatablefightmakeid);
            }
        }

        private void PlayerManager_OnLevelUpdate()
        {
            if (GetData == false)
            {
                GetBossTowerInfo();
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id">层数（修改之后增加）</param>
        /// <param name="fightmakeid">难度</param>
        /// <returns></returns>
        public List<Vector2Int> GetBuffsByFightMakeId(int id, int fightmakeid)
        {
            List<Vector2Int> buffs = new List<Vector2Int>();
            //if (NomarlFightMakes.Contains(fightmakeid))
            //{
            //    foreach (var item in NomarlbossTowerBuffs)
            //    {
            //        foreach (var buff in item.BuffId)
            //        {
            //            buffs.Add(new Vector2Int(buff, 1));
            //        }
            //    }
            //}
            //if (DifficultFightMakes.Contains(fightmakeid))
            //{
            //    foreach (var item in DifficultbossTowerBuffs)
            //    {
            //        foreach (var buff in item.BuffId)
            //        {
            //            buffs.Add(new Vector2Int(buff, 1));
            //        }
            //    }
            //}
            //if (UnbeatableFightMakes.Contains(fightmakeid))
            //{
            //    foreach (var item in UnbeatablebossTowerBuffs)
            //    {
            //        foreach (var buff in item.BuffId)
            //        {
            //            buffs.Add(new Vector2Int(buff, 1));
            //        }
            //    }
            //}

            if (UnbeatableFightMakes.Contains(fightmakeid))
            {
                var info = UnbeatablebossTowerInfos.FirstOrDefault(s => s.id == id);
                foreach (var buff in info.selfbuffs)
                {
                    buffs.Add(new Vector2Int(buff, 1));
                }
            }
            return buffs;
        }

        public async ETTask GetBossTowerInfo()
        {
            bool notopen = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.BossTower);
            if (!notopen)
            {
                await MessageSendHelper.CsClaimbosstowerinfo(new CS_ClaimBossTowerInfo());

            }
        }


        public async void CsSweepbosstower(int cfgId, int fightmakeid)
        {
            var response = await MessageSendHelper.CsSweepbosstower(new CS_SweepBossTower() { CfgId = cfgId, FightMakeId = fightmakeid });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                _ = GetBossTowerInfo();//扫荡后重新获取一次bossTower信息，刷新界面
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async void CsBuybosstower(int id, int times, BossTowerBuyType type)
        {
            var response = await MessageSendHelper.CsBuybosstower(new CS_BuyBossTower() { Id = id, Time = times, Type = (int)type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (type == BossTowerBuyType.ITEM)
                {
                    //需要区分是否是用风暴之钥购买的，如果是，则立马挑战或扫荡
                    TodayItemBuyTime++;
                    OnRequestFightORSweep?.Invoke();
                }
                else
                {
                    _ = GetBossTowerInfo();//购买后重新获取bossTower信息，刷新界面
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_ClaimBossTowerInfo)]
        private void scClaimBossTowerInfo(SC_ClaimBossTowerInfo response)
        {
            if (UnbeatablebossTowerInfos == null || UnbeatablebossTowerInfos.Count == 0)
            {
                UnbeatablebossTowerInfos = new List<BossTowerInfo>();
                GetData = false;
                InitData();
            }
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TodayAlreadyChallengeTimes = response.TodayAlreadyChallengeTimes;
                TodayVipBuyTime = response.TodayVipBuyTime;
                TodayVipUseTime = response.TodayVipUseTime;
                TodayItemBuyTime = response.ItemBuyTime;
                foreach (var item in response.PassCondition)
                {
                    RefreshData(item);
                }
                //NomarlbossTowerBuffs = response.BossTowerBuff.Where(s => s.DiffCult == EnumBossTowerDifficult.EbsCommon).ToList();
                //DifficultbossTowerBuffs = response.BossTowerBuff.Where(s => s.DiffCult == EnumBossTowerDifficult.EbsDifficult).ToList();
                //UnbeatablebossTowerBuffs = response.BossTowerBuff.Where(s => s.DiffCult == EnumBossTowerDifficult.EbsUnbeatable).ToList();
                //UnbeatablebossTowerBuffs = response.BossTowerBuff.ToList();
                GetData = true;
                OnDataUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public BossTowerInfo GetBossTowerInfoByFightMakeId(int fightMakeId)
        {
            //var info = NomarlbossTowerInfos.FirstOrDefault(s => s.fightMakeId == fightMakeId);
            //if (info != null)
            //{
            //    return info;
            //}
            //info = DifficultbossTowerInfos.FirstOrDefault(s => s.fightMakeId == fightMakeId);
            //if (info != null)
            //{
            //    return info;
            //}
            var info = UnbeatablebossTowerInfos.FirstOrDefault(s => s.fightMakeId == fightMakeId);
            if (info != null)
            {
                return info;
            }
            return null;
        }


        public BuffDisplayCfg GetBuffDispById(int id)
        {
            var config = BuffDisplayCfg["Id"][id];
            return config;
        }

        public FightMakeBuff GetBuffDispByFightMakeId(int id)
        {
            var config = FightMakeBuffCfg["Id"][id];
            return config;
        }
        public void NewUnLock(int oldLV)
        {
            if (UnLockNewBossInfo == false)
            {
                //var oldCount = NomarlbossTowerInfos.Where(s => oldLV >= s.UnLevel).Count();
                //var newCount = NomarlbossTowerInfos.Where(s => GameDoc.PlayerManager.PlayerLv >= s.UnLevel).Count();
                var oldCount = UnbeatablebossTowerInfos.Where(s => oldLV >= s.UnLevel).Count();
                var newCount = UnbeatablebossTowerInfos.Where(s => GameDoc.PlayerManager.PlayerLv >= s.UnLevel).Count();
                Debug.Log($"{oldCount}-------->{newCount}");
                UnLockNewBossInfo = newCount > oldCount;
            }
        }

        [MessageHandler(MessageId.SC_RefreshBossTower)]
        private void scRefreshBossTower(SC_RefreshBossTower response)
        {
            if (response != null)
            {
                RefreshData(response.NewCondition);
                TodayAlreadyChallengeTimes = response.TodayAlreadyChallengeTimes;
                TodayVipBuyTime = response.TodayVipBuyTime;
                TodayItemBuyTime =  response.ItemBuyTime;
                //这里不刷新界面了，数据不够，在SC_ClaimBossTowerInfo里刷新，购买、扫荡后会主动请求BossTowerInfo
                // OnDataUpdate?.Invoke();
            }
        }

        private List<int> canSweeps = new List<int>();

        private void RefreshData(BossTowerPassCondition item)
        {
            foreach (var id in item.CanSweepId)
            {
                if (!canSweeps.Contains(id))
                {
                    canSweeps.Add(id);
                }
            }
            foreach (var pass in item.PassInfo)
            {
                //var info = NomarlbossTowerInfos.FirstOrDefault(s => s.fightMakeId == pass.FightMakeId);
                //if (info != null)
                //{
                //    info.passCount = pass.PassTimes;
                //    continue;
                //}
                //var info2 = DifficultbossTowerInfos.FirstOrDefault(s => s.fightMakeId == pass.FightMakeId);
                //if (info2 != null)
                //{
                //    info2.passCount = pass.PassTimes;
                //    continue;
                //}
                var info3 = UnbeatablebossTowerInfos.FirstOrDefault(s => s.fightMakeId == pass.FightMakeId);
                if (info3 != null)
                {
                    info3.passCount = pass.PassTimes;
                    info3.todayBuy = pass.TodayBuy;
                    info3.otherTime = pass.OtherTime;
                    info3.isFirst = pass.First == 0;
                    continue;
                }
            }

        }
        public override void Reset()
        {
            GetData = false;
            UnbeatablebossTowerInfos.Clear();
            UnbeatableFightMakes.Clear();
            //NomarlbossTowerBuffs.Clear();
            //DifficultbossTowerBuffs.Clear();
            //UnbeatablebossTowerBuffs.Clear();
            canSweeps.Clear();
            TodayAlreadyChallengeTimes = 0;
            LastSelectIndex = 0;
            CurSelectTowerInfo = null;
            UnLockNewBossInfo = false;
        }

        public List<Vector2Int> GetMonsterBuffs(params string[] parmers)
        {
            if (parmers.Length == 2)
            {
                if (int.TryParse(parmers[0], out int id) && int.TryParse(parmers[1], out int fightMakeId))
                {
                    return GetBuffsByFightMakeId(id, fightMakeId);
                }
            }
            return new List<Vector2Int>();
        }
    }
}

