using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public enum DrawCardCount
    {
        One = 1,
        Ten = 10
    }
    public enum ResEnoughState
    {
        /// <summary>
        /// 免费
        /// </summary>
        Free,
        /// <summary>
        /// 卷轴充足
        /// </summary>
        Reel,
        /// <summary>
        /// 钻石充足
        /// </summary>
        Diamond,
        /// <summary>
        /// 资源不足
        /// </summary>
        Lack
    }
    public partial class ThatCardManager : GameDocManagerBase
    {
        /// <summary>
        /// 大于等于该品质需要显示特效
        /// </summary>
        public const int NeedShowQuilty = 5;
        const string UseItemFirstKey = "UseItemFirst";
        public BagManager BagManager
        {
            get
            {
                return GameDoc.BagManager;
            }
        }
        public PlayerManager PlayerManager
        {
            get
            {
                return GameDoc.PlayerManager;
            }
        }
        public StrLib StrLib
        {
            get
            {
                return GameDoc.StrLib;
            }
        }

        public DrawCard drawCardConfig;
        public MultiKeyDictionary<DrawHighCardConfig> drawHighCardConfigs;

        /// <summary>
        /// 低级抽卡
        /// </summary>
        public event System.Action<List<Reward>> drawNoramlCard;

        /// <summary>
        /// 友情抽卡
        /// </summary>
        public event System.Action<List<Reward>> drawFriendShipCard;

        public event System.Action InitDrawCardAction;
        public event System.Action DrawHighCardAction;
        public event System.Action<bool> RestDrawCardAction;
        public event System.Action AbandonHighPoolAction;
        public event System.Action<int> ExpChange;
        public event System.Action RefreshCommonMustDrawTimeAction;
        public event System.Action<bool, int> EnsurehighdrawAction;

        List<Reward> rewards = new List<Reward>();
        List<HighDrawCardAward> highPools;

        public List<HighDrawCardAward> HighPools
        {
            get { return highPools; }
            set { highPools = value; }
        }
        private int curExp;
        public int CurExp
        {
            get => curExp;
        }
        public bool LocalUseItemFirst
        {
            get
            {
                string str = PlayerPrefsUtils.GetString(UseItemFirstKey);
                return string.IsNullOrEmpty(str) || str == "1";
            }
            set
            {
                if (value)
                {
                    PlayerPrefsUtils.SetString(UseItemFirstKey, PlayerPrefsUtils.OneStr);
                }
                else
                {
                    PlayerPrefsUtils.SetString(UseItemFirstKey, PlayerPrefsUtils.ZeroStr);
                }
            }
        }
        private int highOpenTimes;
        public int HighOpenTimes
        {
            get => highOpenTimes;
        }
        public int CommonMustDrawTimes;
        public Dictionary<int, SelectedPet> SelectedPetDic = new Dictionary<int, SelectedPet>();
        /// <summary>
        /// 当前远古抽卡次数
        /// </summary>
        public int curHighDrawTimes = 0;
        /// <summary>
        /// 当次中奖的id
        /// </summary>
        public int CurrentGainHighCfgId;
        public List<DrawRateInfo> DrawRates { get; private set; }

        public long FreeDrawNextTime { get; private set; }//下次免费抽卡时间戳,Unix时间戳
        public Action OnCountDownFinish;//当免费抽卡倒计时完成（可以免费抽卡时）
        public Action OnCountDownStart;//当免费抽卡倒计时开始（免费抽卡结束后）
        public bool IsCountDownFinish { get; private set; }

        protected override void OnInit()
        {
            var drawCards = GameDoc.ExcelLoader.GetExcelData<DrawCard>();
            drawCardConfig = drawCards["id"][1];
            drawHighCardConfigs = GameDoc.ExcelLoader.GetExcelData<DrawHighCardConfig>();
            highPools = new List<HighDrawCardAward>();
            InitSelectedPets();
            OnCountDownFinish += CountDownFinish;
            OnCountDownStart += CountDownStart;
        }

        private void CountDownFinish()
        {
            IsCountDownFinish = true;
        }

        private void CountDownStart()
        {
            IsCountDownFinish = false;
        }

        private void InitSelectedPets()
        {
            SelectedPetDic.Clear();
            foreach (PetType petTypeEnum in Enum.GetValues(typeof(PetType)))
            {
                int petType = (int)petTypeEnum;
                if (petType != 0)
                    SelectedPetDic.Add(petType, new SelectedPet() { PetType = petType, PetIndex = new Google.Protobuf.Collections.RepeatedField<SelectedPetIndex>() });
            }
        }
        #region 协议
        public void ReqClaimDrawCardInfo()
        {
            MessageSendHelper.SendById(MessageId.CS_ClaimDrawCardInfo);
        }
        [MessageHandler(MessageId.SC_ClaimDrawCardInfo)]
        void OnClaimDrawCardInfo(SC_ClaimDrawCardInfo response)
        {
            if ((response != null) && (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess))
            {
                highPools.Clear();
                if (response.Rewards != null)
                {
                    foreach (HighPoolReward reward in response.Rewards)
                        highPools.Add(new HighDrawCardAward(reward));
                }
                curExp = response.CurExp;
                highOpenTimes = response.HighOpenTimes;
                CommonMustDrawTimes = response.CommonMustDrawTimes;
                curHighDrawTimes = response.CurHighDrawTimes;
                CurrentGainHighCfgId = response.CurHighDrawIndex;
                FreeDrawNextTime = response.CommonCardFreeTime;
                InitDrawCardAction?.Invoke();
                ExpChange?.Invoke(curExp);

                if (CommonTools.ServerTime.DateTimeToTimestamp() - FreeDrawNextTime <= 0)
                {
                    OnCountDownStart?.Invoke();
                }
            }
        }
        [MessageHandler(MessageId.SC_RefreshCommonMustDrawTimes)]
        void OnRefreshCommonMustDrawTiems(SC_RefreshCommonMustDrawTimes response)
        {
            CommonMustDrawTimes = response.NewTimes;
            RefreshCommonMustDrawTimeAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_RefreshCardExp)]
        public void OnRefreshCardExp(SC_RefreshCardExp response)
        {
            curExp = response.NewExp;
            ExpChange?.Invoke(curExp);
        }
        public async void ReqFriendShipDrawcard(int count)
        {
            var response = await MessageSendHelper.CsFriendshipdrawcard(new CS_FriendShipDrawCard() { DrawCount = count });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    rewards.Clear();
                    foreach (var data in response.Rewars)
                    {
                        rewards.Add(data);
                    }
                    List<Reward> disorderList = CommonTools.DisorderList<Reward>(rewards);
                    drawFriendShipCard?.Invoke(disorderList);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }
        public void TryDrawCommonCard(DrawCardCount drawCard)
        {
            ResUtil.NeedRes needRes = GetDrawNormalNeedResCount(drawCard);
            long needDiamond = needRes.ReplaceResCount;
            long needItemCount = needRes.ItemCount;

            if (!needRes.IsEnoughRes)
            {
                if (needRes.ItemCount > 0)
                {//物品不足
                    ResUtil.ItemLack();
                }
                else if (needRes.ReplaceResCount > 0)
                {//钻石不足
                    ResUtil.DiamondLack();
                }
            }
            else
            {
                ReqDrawCommonCard((int)drawCard);
            }
        }
        /// <summary>
        /// 获得抽普通卡所需要的材料
        /// </summary>
        /// <param name="drawCard"></param>
        /// <returns>（钻石，物品） 钻石为-1表示使用钻石补偿也不足</returns>
        public ResUtil.NeedRes GetDrawNormalNeedResCount(DrawCardCount drawCard)
        {
            if (drawCard == DrawCardCount.One)
            {
                return ResUtil.GetNeedReplaceDaimondRes((int)drawCard, drawCardConfig.commomdrawcardconsumeitem, drawCardConfig.commondrawcarddiamond, true, !LocalUseItemFirst);
            }
            else
            {
                return ResUtil.GetNeedReplaceDaimondRes((int)drawCard, drawCardConfig.commomdrawcardconsumeitem, drawCardConfig.commondrawcarddiamond, true, !LocalUseItemFirst, drawCardConfig.drawcommondiamonddiscount);
            }
        }
        /// <summary>
        /// 低级抽卡
        /// </summary>
        public async void ReqDrawCommonCard(int count)
        {
            var response = await MessageSendHelper.CsDrawcommoncard(new CS_DrawCommonCard() { DrawCount = count, UseItemFirst = LocalUseItemFirst });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    rewards.Clear();
                    foreach (var data in response.Result)
                    {
                        rewards.Add(data);
                    }
                    List<Reward> disorderList = CommonTools.DisorderList<Reward>(rewards);
                    drawNoramlCard?.Invoke(disorderList);
                    //List<Reward> test = new List<Reward>() { new Reward { Id= 94026, Count = 30, RewardType= RewardTypeEnum.RtePetFragment }, new Reward { Id = 94026, Count = 20, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94030, Count = 30, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94039, Count = 50, RewardType = RewardTypeEnum.RtePetFragment } , new Reward { Id = 94040, Count = 1, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94040, Count = 1, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94030, Count = 33, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94040, Count = 1, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94040, Count = 1, RewardType = RewardTypeEnum.RtePetFragment }, new Reward { Id = 94040, Count = 1, RewardType = RewardTypeEnum.RtePetFragment }, };
                    //drawNoramlCard?.Invoke(test);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }
        public void TryDrawHighCard()
        {
            if (GameDoc.PlayerManager.Diamond < GetCurrentDiamondConsume())
            {
                ResUtil.DiamondLack();
            }
            else
            {
                ReqDrawHighCard();
            }

        }
        /// <summary>
        /// 高级抽卡
        /// </summary>
        public async void ReqDrawHighCard()
        {
            var response = await MessageSendHelper.CsDrawhighcard(new CS_DrawHighCard() { });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    CurrentGainHighCfgId = response.GainIndex;
                    var it = GetHighDrawCardAward(CurrentGainHighCfgId);
                    if (it != null)
                    {
                        //it.Owend = true;
                    }
                    DrawHighCardAction?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                    CurrentGainHighCfgId = 0;
                }
            }
            else
            {
                CurrentGainHighCfgId = 0;
            }
        }

        public void TryResetHighCardPool()
        {
            long num = BagManager.GetItemNumber(drawCardConfig.highbookcfgid);
            if (num < 1)
            {
                ResEnoughState enoughState = GetRestHighDrawCardEngoughState();
                if (enoughState == ResEnoughState.Lack)
                {
                    ResUtil.DiamondLack();
                }
                else
                {
                    ReqResetHighCardPool();
                }
            }
            else
            {
                ReqResetHighCardPool();
            }
        }
        public async void ReqAbandonHighPool()
        {
            var response = await MessageSendHelper.CsAbandonhighpool(new CS_AbandonHighPool() { });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    highPools.Clear();
                    curHighDrawTimes = 0;
                    AbandonHighPoolAction?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }
        public async void ReqResetHighCardPool()
        {
            var response = await MessageSendHelper.CsResethighcardpool(new CS_ResetHighCardPool() { });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    bool isFirst = true;
                    curHighDrawTimes = 0;
                    if (highPools.Count > 0)
                    {
                        isFirst = false;
                    }
                    highPools.Clear();
                    if (response.RewardPool != null)
                    {
                        foreach (HighPoolReward reward in response.RewardPool)
                            highPools.Add(new HighDrawCardAward(reward));
                    }
                    CurrentGainHighCfgId = 0;
                    highOpenTimes = response.HighPoolOpenTimes;
                    RestDrawCardAction?.Invoke(isFirst);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        public async ETTask ReqClaimSelectedPet()
        {
            var response = await MessageSendHelper.CsClaimselectedpet(new CS_ClaimSelectedPet());
            foreach (var it in response.SelectedPet)
            {
                SelectedPetDic[it.PetType] = it;
            }
            return;
        }
        public event System.Action<int, int> SelectUpdate;
        public async void ReqSetSelectedPet(int bookId, int index)
        {
            var response = await MessageSendHelper.CsSetselectedpet(new CS_SetSelectedPet() { Index = index, PetId = bookId });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    int type = GameDoc.PetViewManager.FindPetCfgByBookId(bookId).pettype;
                    SelectedPetDic[type].PetIndex.Add(new SelectedPetIndex() { Index = index, PetId = bookId });
                    SelectUpdate?.Invoke(type, bookId);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }
        public async void ReqCancelSelectedPet(int bookId)
        {
            var response = await MessageSendHelper.CsCancelselectedpet(new CS_CancelSelectedPet() { PetCfgId = bookId });
            if (response != null)
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    int type = GameDoc.PetViewManager.FindPetCfgByBookId(bookId).pettype;
                    var index = SelectedPetDic[type].PetIndex.FindIndexEx((it) => it.PetId == bookId);
                    if (index >= 0)
                    {
                        SelectedPetDic[type].PetIndex.RemoveAt(index);
                    }
                    SelectUpdate?.Invoke(type, bookId);
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }
        public async void ReqEnsurehighdrawresult(bool ensure)
        {
            var response = await MessageSendHelper.CsEnsurehighdrawresult(new CS_EnsureHighDrawResult() { Ensure = ensure });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                curHighDrawTimes = response.DrawCount;
                int lastIndex = CurrentGainHighCfgId;
                var item = highPools.FirstOrDefault((s) => s.Id == lastIndex);
                if (item != null)
                {
                    item.Owend = true;
                }
                EnsurehighdrawAction?.Invoke(ensure, lastIndex);
                CurrentGainHighCfgId = 0;
            }
        }
        public async ETTask ReqDrawRateInfo()
        {
            var response = await MessageSendHelper.CsDrawrateinfo(new CS_DrawRateInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                DrawRates = response.Infos.ToList();
            }
        }

        #endregion

        public bool IsPetSelected(int id)
        {
            PetBaseProperties config = GameDoc.PetViewManager.FindPetCfgByBookId(id);
            return SelectedPetDic[config.pettype].PetIndex.FindIndexEx((it) => it.PetId == id) != -1;
        }




        public DrawHighCardConfig GetDrawHighCardConfig(int id)
        {
            return drawHighCardConfigs["id"][id];
        }

        public HighDrawCardAward GetHighDrawCardAward(int id)
        {
            return highPools.FirstOrDefault((it) => it.Id == id);
        }
        /// <summary>
        /// 获得当前钻石消耗
        /// </summary>
        /// <returns></returns>
        public int GetCurrentDiamondConsume()
        {
            int buyCount = GetOwendCardCount();
            int count = drawCardConfig.drawhighcardconsume.Count;
            buyCount = Mathf.Min(buyCount, count - 1);
            return drawCardConfig.drawhighcardconsume[buyCount];
        }
        /// <summary>
        /// 获得当前钻石消耗
        /// </summary>
        /// <returns></returns>
        public int GetNextDiamondConsume()
        {
            int buyCount = GetOwendCardCount() + 1;
            int count = drawCardConfig.drawhighcardconsume.Count;
            buyCount = Mathf.Min(buyCount, count - 1);
            return drawCardConfig.drawhighcardconsume[buyCount];
        }
        /// <summary>
        /// 开始高级抽卡资源是否足够
        /// </summary>
        public ResEnoughState GetRestHighDrawCardEngoughState()
        {
            int buyCount = GetOwendCardCount();
            int count = drawCardConfig.drawhighcardconsume.Count;
            if (count == buyCount)//卡池已抽完免费
            {
                return ResEnoughState.Free;
            }
            if (BagManager.GetItemNumber(drawCardConfig.unfinishedresetfirst[1]) > 0)//重置消道具
            {
                return ResEnoughState.Reel;
            }
            if (PlayerManager.Diamond >= drawCardConfig.unfinishedresetseconed[1])//重置消耗钻石
            {
                return ResEnoughState.Diamond;
            }
            return ResEnoughState.Lack;
        }
        /// <summary>
        /// 拥有的卡牌数量
        /// </summary>
        /// <returns></returns>
        public int GetOwendCardCount()
        {
            return curHighDrawTimes;
            int count = 0;
            foreach (var award in highPools)
            {
                if (award.Owend)
                {
                    count++;
                }
            }
            return count;
        }
        public int GetCurrentNeedExp()
        {
            if (HighOpenTimes < drawCardConfig.openhighcardneedexp.Count)
            {
                return drawCardConfig.openhighcardneedexp[HighOpenTimes];
            }
            return drawCardConfig.openhighcardneedexp.Last();
        }

        /// <summary>
        /// 是否已经抽完全部的卡
        /// </summary>
        /// <returns></returns>
        public bool IsFinishedDrawCard()
        {
            return highPools.FirstOrDefault((it) => !it.Owend) == null;
        }


        public override void Reset()
        {
            InitSelectedPets();
            highPools.Clear();
            rewards.Clear();
            curExp = 0;
            highOpenTimes = 0;
            CommonMustDrawTimes = 0;
            curHighDrawTimes = 0;
            CurrentGainHighCfgId = 0;
        }
    }
    /// <summary>
    /// 高级奖励
    /// </summary>
    public class HighDrawCardAward
    {
        public int Id;
        /// <summary>
        /// 奖励
        /// </summary>
        public Reward Reward;
        ///// <summary>
        ///// 是否已拥有
        ///// </summary>
        public bool Owend;
        public int Quality;
        public HighDrawCardAward(HighPoolReward poolReward)
        {
            Quality = poolReward.Quality;
            Reward = poolReward.Reward;
            Owend = poolReward.Claimed;
            Id = poolReward.Index;
        }
    }
}