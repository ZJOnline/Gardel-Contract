using System;
using System.Collections.Generic;
using ETHotfix.Proto;
using ETModel;
using Google.Protobuf.Collections;

namespace ETHotfix.GameManager
{
    public class StarrySkyTreasureManager : GameDocManagerBase
    {
        public StarrySkyTreasureActivity CurActivity => GameDocument.Instance.ActivityManager.StarrySkyTreasureActivity;

        private Dictionary<ENUMStarTreasureRewardPoolColor, ClientStarTreasureRewardPool> rewardPoolDict =
            new Dictionary<ENUMStarTreasureRewardPoolColor, ClientStarTreasureRewardPool>();

        private Dictionary<ENUMStarTreasureRewardPoolColor, List<StarTreasureChooseItem>> rewardChooseDict =
            new Dictionary<ENUMStarTreasureRewardPoolColor, List<StarTreasureChooseItem>>();
        
        public SC_ClaimStarTreasure StarTreasureInfo { private set; get; }
        private bool isReqEnter;

        public Action OnStarTreasureInfo;
        public Action OnDarwStarTreasure;
        public Action<IList<StarTreasureRecord>> OnStarTreasureRecord;

        public int ShownRewardCount { private set; get; }
        public int ChooseRewardCount { private set; get; }
        public int CurrentDrawChooseIndex { private set; get; }
        public void EnterView()
        {
            isReqEnter = true;
            ReqStarTreasure();
        }

        public Reward GetReward(int chooseIdx)
        {
            var chooseItem = StarTreasureInfo.ChooseItems[chooseIdx];
            return GetReward(chooseItem);
        }
        
        public Reward GetReward(StarTreasureChooseItem item)
        {
            Reward rwd = null;
            if (rewardPoolDict.TryGetValue(item.PoolColor, out var rewardPool))
            {
                if (rewardPool.Items.count > item.PoolIndex)
                {
                    rwd = rewardPool.Items[item.PoolIndex];
                }
            }

            return rwd;
        }

        public bool IsChooseReward(StarTreasureChooseItem item)
        {
            if (rewardChooseDict.TryGetValue(item.PoolColor, out var chooseItems))
            {
                for (int i = 0; i < chooseItems.Count; i++)
                {
                    if (item.PoolIndex == chooseItems[i].PoolIndex)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool IsChooseRewardFull(StarTreasureChooseItem item)
        {
            var isChoose = rewardChooseDict.TryGetValue(item.PoolColor, out var chooseItems);
            if (!isChoose)
            {
                return false;
            }
            
            var isReward = rewardPoolDict.TryGetValue(item.PoolColor, out var rewardPool) &&
                chooseItems.Count >= rewardPool.ChooseLimit;

            return isChoose && isReward;
        }
        
        public void AddChooseItem(StarTreasureChooseItem item)
        {
            if (!rewardChooseDict.TryGetValue(item.PoolColor, out var chooseItems))
            {
                chooseItems = new List<StarTreasureChooseItem>();
                rewardChooseDict.Add(item.PoolColor, chooseItems);
            }

            chooseItems.Add(item);
            ChooseRewardCount++;
            // EventManager.Dispatch(HotfixEventId.StarrySkyChooseUpdate);
        }

        public void UnChooseItem(StarTreasureChooseItem item)
        {
            if (!rewardChooseDict.TryGetValue(item.PoolColor, out var chooseItems))
            {
                return;
            }

            for (int i = 0; i < chooseItems.Count; i++)
            {
                if (chooseItems[i].PoolIndex == item.PoolIndex)
                {
                    chooseItems.RemoveAt(i);
                    ChooseRewardCount--;
                    break;
                }
            }
            
            // EventManager.Dispatch(HotfixEventId.StarrySkyChooseUpdate);
        }
        // public bool IsChooseFullByColor(ENUMStarTreasureRewardPoolColor clr)
        // {
        //     rewardChooseDict.TryGetValue(clr,)
        //     if(rewardPoolDict.TryGetValue(clr, out var rewardPool) && rewardPool.ChooseLimit);
        // }

        public int GotRewardTimes()
        {
            int gotTimes = 0;
            for (int i = 0; i < StarTreasureInfo.ChooseItems.Count; i++)
            {
                if (StarTreasureInfo.ChooseItems[i].Status == ENUMStarTreasureItemStatus.SttStatusGet )
                {
                    gotTimes++;
                }
            }
            
            return gotTimes;
        }

        public int CurrentCostCount()
        {
            var gotTimes = GotRewardTimes();
            if (gotTimes >= StarTreasureInfo.StarTreasureInfo.CostInfo.Count)
            {
                return -1;
            }
            return StarTreasureInfo.StarTreasureInfo.CostInfo[gotTimes].Count;
        }

        public bool IsChooseAllFull()
        {
            return ChooseRewardCount >= ShownRewardCount;
        }

        public void ChooseClear()
        {
            // StarTreasureInfo.ChooseItems.Clear();
            rewardChooseDict.Clear();
            ChooseRewardCount = 0;
        }
        #region 通信消息

        public async void ReqStarTreasure()
        {
            CS_ClaimStarTreasure request = new CS_ClaimStarTreasure() {ActivityId = CurActivity.ID};
            var response = await MessageSendHelper.CsClaimstartreasure(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            StarTreasureInfo = response;
            rewardPoolDict.Clear();
            rewardChooseDict.Clear();

            ShownRewardCount = 0;
            ChooseRewardCount = 0;
            for (int i = 0; i < StarTreasureInfo.StarTreasureInfo.RewardPool.count; i++)
            {
                var item = StarTreasureInfo.StarTreasureInfo.RewardPool[i];
                rewardPoolDict.Add(item.Color, item);
                ShownRewardCount += item.ChooseLimit;
            }

            for (int i = 0; i < StarTreasureInfo.ChooseItems.Count; i++)
            {
                var chooseItem = StarTreasureInfo.ChooseItems[i];
                AddChooseItem(chooseItem);
            }
            
            if (isReqEnter)
            {
                GameDocument.Instance.UIManager.ShowUI<StarrySkyTreasureView>();
                isReqEnter = false;
            }
            else
            {
                OnStarTreasureInfo?.Invoke();
            }
        }

        public async void ReqChooseStarTreasureItem()
        {
            CS_ChooseStarTreasureItem request = new CS_ChooseStarTreasureItem();
            request.ActivityId = CurActivity.ID;
            foreach (var rewardChoose in rewardChooseDict)
            {
                request.ChooseItems.AddRange(rewardChoose.Value);
            }

            var response = await MessageSendHelper.CsChoosestartreasureitem(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            StarTreasureInfo.ChooseItems = request.ChooseItems;
            OnStarTreasureInfo?.Invoke();
        }

        public void ReqDarwStarTreasure()
        {
            CS_DarwStarTreasure request = new CS_DarwStarTreasure() {ActivityId = CurActivity.ID};
            MessageSendHelper.Send(request);
        }

        [MessageHandler(MessageId.SC_DarwStarTreasure)]
        private void OnMessageDarwStarTreasure(SC_DarwStarTreasure response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            
            for (int i = 0; i < StarTreasureInfo.ChooseItems.Count; i++)
            {
                var chooseItem = StarTreasureInfo.ChooseItems[i];
                if (chooseItem.PoolColor == response.Reward.PoolColor && 
                    chooseItem.PoolIndex == response.Reward.PoolIndex)
                {
                    StarTreasureInfo.ChooseItems[i] = response.Reward;
                    CurrentDrawChooseIndex = i;
                    break;
                }
            }
            OnDarwStarTreasure?.Invoke();
        }
        
        public void ReqStarTreasureRecord()
        {
            CS_StarTreasureRecord request = new CS_StarTreasureRecord() {ActivityId = CurActivity.ID};
            MessageSendHelper.Send(request);
        }

        [MessageHandler(MessageId.SC_StarTreasureRecord)]
        private void OnMessageStarTreasureRecord(SC_StarTreasureRecord response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            OnStarTreasureRecord?.Invoke(response.Records);
        }

        #endregion

        public override void Reset()
        {
            rewardPoolDict.Clear();
            rewardChooseDict.Clear();

            ShownRewardCount = 0;
            ChooseRewardCount = 0;
        }

        public void OnDisplayRewards(List<Reward> rewards)
        {
            
        }
    }
}