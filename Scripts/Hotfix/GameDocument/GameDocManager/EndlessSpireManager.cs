using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix.GameManager
{
    /// <summary>
    /// 无尽尖塔解锁楼层信息
    /// </summary>
    public struct EndlessUnlockInfo
    {
        /// <summary>
        /// 楼层锁定
        /// </summary>
        public bool IsLock;
        /// <summary>
        /// 需要通过的楼层
        /// </summary>
        public int NeedPassLvl;
    }

    public partial class EndlessSpireManager : GameDocManagerBase, IRevertableManager
    {
        private int _maxLevel = -1;
        //玩家排名
        private int savePlayerLocation;
        //玩家层数
        private int saveSpireLv = -1;
        //排行榜
        private Google.Protobuf.Collections.RepeatedField<EndlessSpireRanking> endlessSpireRankongList;
        //读取奖励表
        private MultiKeyDictionary<FightMake> fightMakeDataInfo => GameDoc.ExcelLoader.GetExcelData<FightMake>();
        //读取Item表
        private MultiKeyDictionary<Item> itemDataInfo => GameDoc.ExcelLoader.GetExcelData<Item>();


        private MultiKeyDictionary<EndlessSpireConfig> endLessSprireDataInfo => GameDoc.ExcelLoader.GetExcelData<EndlessSpireConfig>();
        private MultiKeyDictionary<Head> headDataInfo => GameDoc.ExcelLoader.GetExcelData<Head>();
        private MultiKeyDictionary<RewardConfig> rewardDataInfo => GameDoc.ExcelLoader.GetExcelData<RewardConfig>();


        public int SavePlayerLocation { get => savePlayerLocation; }
        public MultiKeyDictionary<Head> HeadDataInfo { get => headDataInfo; }
        public MultiKeyDictionary<EndlessSpireConfig> EndLessSprireDataInfo { get => endLessSprireDataInfo; }
        public Google.Protobuf.Collections.RepeatedField<EndlessSpireRanking> EndlessSpireRankongList { get => endlessSpireRankongList; }
        public int SaveSpireLv { get => saveSpireLv; }
        public bool IsDataChange = true;
        public MultiKeyDictionary<RewardConfig> RewardDataInfo { get => rewardDataInfo; }
        public MultiKeyDictionary<FightMake> FightMakeDataInfo { get => fightMakeDataInfo; }
        public MultiKeyDictionary<Item> ItemDataInfo { get => itemDataInfo; }

        //玩家层数
        public delegate void ClaimEndlessSpireHandle();
        public event ClaimEndlessSpireHandle ClaimEndlessSpire;

        //获取排行榜数据成功
        public delegate void EndlessSpireRankingHandle();
        public event EndlessSpireRankingHandle EndlessSpireRankingSucceed;

        public event System.Action UpdateSpireLvlAction;

        public System.Action RewardSuccessAction;
        public System.Action<LLA_StepData> OnShowRewardGuide;

        protected override void OnInit()
        {
            endlessSpireRankongList = new Google.Protobuf.Collections.RepeatedField<EndlessSpireRanking>();
        }
        public override void Reset()
        {
            savePlayerLocation = 0;
            endlessSpireRankongList.Clear();
            saveSpireLv = -1;
            IsNew = false;
            IsDataChange = true;
        }

        public EndlessSpireConfig EndlessSpireByLv(int lv)
        {
            return endLessSprireDataInfo["SpireLv"][lv];
        }
        public int GetMaxLvl()
        {
            if (_maxLevel <= 0)
            {
                foreach (EndlessSpireConfig endlessSpire in endLessSprireDataInfo)
                {
                    if (endlessSpire.spirelv > _maxLevel)
                    {
                        _maxLevel = endlessSpire.spirelv;
                    }
                }
            }
            return _maxLevel;
        }
        /// <summary>
        /// lvl楼层是解锁状态 0:楼层未解锁
        /// </summary>
        /// <param name="lvl"></param>
        /// <returns></returns>
        public EndlessUnlockInfo GetUnLockJumpBattleInfo()
        {
            EndlessUnlockInfo unlockInfo;
            var cfg = EndlessSpireByLv(SaveSpireLv + 1);
            unlockInfo.NeedPassLvl = cfg.jumpbattlelvl;
            unlockInfo.IsLock = cfg.jumpbattlelvl > SaveSpireLv;
            return unlockInfo;
        }
        /// <summary>
        /// 是否可以挑战该楼层
        /// </summary>
        /// <param name="lvl"></param>
        /// <returns></returns>
        public bool CanChallengeByLvl(int lvl)
        {
            var cfg = EndlessSpireByLv(lvl);
            bool isLock = cfg.lvlimit > GameDoc.PlayerManager.PlayerLv;
            bool isMaxLvl = lvl >= GetMaxLvl();
            return !(isLock || isMaxLvl);
        }
        /// <summary>
        /// 是否可以挑战下一层楼
        /// </summary>
        /// <returns></returns>
        public bool CanChallengeNextLvl()
        {
            return CanChallengeByLvl(SaveSpireLv + 1);
        }
        /// <summary>
        /// 头像表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Head HeadById(int id)
        {
            return headDataInfo["Id"][id];
        }

        public RewardConfig RewardById(int id)
        {
            return rewardDataInfo["rewardId"][id];
        }

        public FightMake FightMakeById(int id)
        {
            return fightMakeDataInfo["Id"][id];
        }
        public Item ItemById(int id)
        {
            return itemDataInfo["ID"][id];
        }
        public List<List<int>> GetMustAward(int rewardId)
        {
            return RewardById(rewardId).showreward;
        }

        /// <summary>
        /// 发送请求，获取所在层级
        /// </summary>
        public async void ClaimEndlessSpireInfo()
        {
            var response = await MessageSendHelper.CsClaimendlessspireinfo(new CS_ClaimEndlessSpireInfo());
            IsDataChange = false;
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    saveSpireLv = response.MaxSpireLv;
                    GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.ENDLESSARCH_LEAF);
                    GameDoc.LimitLessAchiManager.UpdateDataFromServer(response);
                    ClaimEndlessSpire?.Invoke();
                }
                else
                {
                    var text = GameDocument.Instance.StrLib[(int)response.RetCode.RetCode_ + 1000000];
                    if (response.RetCode.Params.count > 0)
                    {
                        text = string.Format(text, response.RetCode.Params);
                    }
                    Debug.LogError("error:==>>" + text);
                }
            }
        }
        public bool IsNew;
        [MessageHandler(MessageId.SC_RefreashSpireLv)]
        public void RefreashSpireLv(SC_RefreashSpireLv sC_Refreash)
        {
            IsNew = true;
            saveSpireLv = sC_Refreash.NewLv;
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.ENDLESSARCH_LEAF);
            UpdateSpireLvlAction?.Invoke();
        }
        /// <summary>
        /// 游戏关卡
        /// </summary>
        //public async void StartSpireBattle(int spireLv)
        //{
        //    var response = await MessageSendHelper.CsStartspirebattle(new CS_StartSpireBattle()
        //    {
        //        SpireLv = spireLv
        //    });
        //    if (response.RetCode.RetCode_==RetCodeEnum.RceSuccess)
        //    {
        //        StartSpireBattleSucceed?.Invoke();
        //    }
        //}

        /// <summary>
        /// 结算的关卡
        /// </summary>
        //public async void SpireBattleSettle(int spireLv,bool isWin)
        //{
        //    var response = await MessageSendHelper.CsSpirebattlesettle(new CS_SpireBattleSettle() {
        //        SpireLv=spireLv,
        //        IsWin=isWin
        //    });
        //    if (response.RetCode.RetCode_==RetCodeEnum.RceSuccess)
        //    {
        //        SpireBattleSettleSucceed?.Invoke(response.NewSpireLv);
        //        saveSpireLv = response.NewSpireLv+1;
        //    }
        //}


        /// <summary>
        /// 排行榜数据
        /// </summary>
        public async void EndlessSpireRankingInfo()
        {
            var response = await MessageSendHelper.CsClaimendlessspireranking(new CS_ClaimEndlessSpireRanking());
            if (response != null)
            {
                savePlayerLocation = response.PlayerRanking;
                endlessSpireRankongList = response.RankingInfo;
                EndlessSpireRankingSucceed?.Invoke();
            }
        }

        public void RevertManager()
        {
            EndlessSpireView uIViewModel = GameDoc.UIManager.GetUIViewModel<EndlessSpireView>();
            if (uIViewModel != null && uIViewModel.UIState == UIObject.EnumViewState.Shown)
            {//ui已经显示需要发送初始化消息
                ClaimEndlessSpireInfo();
            }
            else
            {
                IsDataChange = true;
                IsNew = false;
            }
        }
    }
}