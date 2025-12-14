using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.Proto;
using ETModel;
using UnityEngine;
using static ETHotfix.GameManager.RankActivity;

namespace ETHotfix.GameManager
{
    public class LuckRichManManager : GameDocManagerBase
    {
        private const float UPDATE_RANKDATA_COOLDOWN = 60 * 5;

        public SC_ClaimRichManInfo RichManInfo { get; private set; }
        /// <summary>
        /// 延时显示奖励缓存
        /// </summary>
        public List<Reward> LastDisplayReward { get; private set; }
        public event Action<SC_RichManRollDice> OnRichManRollDice;
        public event Action<SC_UpdateRichManInfo> OnUpdateRichManInfo;

        private List<RankPlayerData> rankData = new List<RankPlayerData>();
        /// <summary>
        /// 打开界面赠送道具（是否已经领取）
        /// </summary>
        private bool isClaimDailyItem = true;
        private bool isFirstEnterState;
        private bool isCurrentItemDelayShow;

        private int dischargeRebate;
        private int cycle;
        protected override void OnInit()
        {
            base.OnInit();
            GameDoc.BagManager.OnBagUpdate += OnBagUpdate;
        }

        private void OnBagUpdate()
        {
            if (GetActivity() != null)
            {
                EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
            }
        }

        /// <summary>
        /// 折扣返利
        /// </summary>
        /// <returns></returns>
        public int GetRebate()
        {
            if (RichManInfo != null && GetActivity() != null)
            {
                return RichManInfo.DischargeRebate;
            }

            return dischargeRebate;
        }

        public int GetCycle()
        {
            if (RichManInfo != null && GetActivity() != null)
            {
                return RichManInfo.Cycle;
            }

            return cycle;            
        }
        public LuckRichManActivity GetActivity()
        {
            return GameDocument.Instance.ActivityManager.LuckRichManActivity;
        }
        public List<ActivityBuyItem> GetDiscountStoreByPoint(int curPoint)
        {
            var items = new List<ActivityBuyItem>();
            var point = RichManInfo.RichManPoints.ElementAt(curPoint);
            if (point.PointType != RichManPointType.RmptStore)
            {
                return null;
            }
            var clientSubBuyItems = point.BuyItem;

            foreach (var item in clientSubBuyItems)
            {
                var actItem = new ActivityBuyItem(item, GetActivity());
                items.Add(actItem);
            }
            return items;
        }
        public RichManPoint GetPointInfo(int point)
        {
            if (point < 0 || point >= RichManInfo.RichManPoints.Count)
            {
                return null;
            }
            var pointInfo = RichManInfo.RichManPoints[point];
            return pointInfo;
        }
        public RichManPoint GetCurPointInfo()
        {
            return GetPointInfo(RichManInfo.CurPoint);
        }
        
        /// <summary>
        /// 首页红点
        /// </summary>
        /// <returns></returns>
        public bool IsMainRedPoint()
        {
            if (!isClaimDailyItem)
            {
                return true;
            }

            var item = GameDocument.Instance.GameConfig.richmanrandomdicecost;
            var itemId = item[1];
            var itemNum = item[2];
            var bagItemNum = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            if (bagItemNum > 0 && bagItemNum >= itemNum)
            {
                return true;
            }

            item = GameDocument.Instance.GameConfig.richmanoptionaldicecost;
            itemId = item[1];
            itemNum = item[2];
            bagItemNum = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            if (bagItemNum > 0 && bagItemNum >= itemNum)
            {
                return true;
            }
            
            if (GetActivity() != null && GetActivity().IsGetStageReward())
            {
                return true;
            }
            
            return false;
        }
        #region 通信消息处理

        public void ReqBeforeRichManEnter()
        {
            var request = new CS_BeforeRichManEnter();
            MessageSendHelper.Send(request);
        }
        [MessageHandler(MessageId.SC_BeforeRichManEnter)]
        private void OnBeforeRichManEnter(SC_BeforeRichManEnter msg)
        {
            if (isFirstEnterState && !msg.ClaimDailyReward) //数据清理状态之时
            {
                var isShow = GameDoc.UIManager.IsUIViewShowing<LuckRichManView>();
                if (isShow)
                {
                    CS_ClaimRichManInfo();
                }
                else
                {
                    RichManInfo = null;
                }
            }
            isClaimDailyItem = msg.ClaimDailyReward;
            dischargeRebate = msg.DischargeRebate;
            cycle = msg.Cycle;
            
            isFirstEnterState = true;
            EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
        }
        /// <summary>
        /// 初始化消息
        /// </summary>
        /// <returns></returns>
        public async ETTask CS_ClaimRichManInfo()
        {
            SC_ClaimRichManInfo response = await MessageSendHelper.CsClaimrichmaninfo(new CS_ClaimRichManInfo() { ActivityId = GetActivity().ID });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            RichManInfo = response;
            var view = GameDocument.Instance.UIManager.GetUIViewModel<LuckRichManView>();
            if (view != null && view.UIState == UIObject.EnumViewState.Shown )
            {
                view.RefreshAllView();
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<LuckRichManView>();
            }
        }
        /// <summary>
        /// 请求骰子
        /// </summary>
        /// <param name="diceType">1随机骰子 2.自选骰子</param>
        /// <param name="selectDicePoint"></param>
        public async void CS_RichManRollDice(int diceType,int selectDicePoint=0)
        {
            AddDelayShowState();//必须在开始调用，有可能道具先回来
            
            var request = new CS_RichManRollDice();
            request.Type = diceType;
            request.ActivityId = GetActivity().ID;
            request.DicePoint = selectDicePoint;

            var msg = await MessageSendHelper.CsRichmanrolldice(request);
            if (msg.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(msg.RetCode.RetCode_, msg.RetCode.Params);
                return;
            }

            
            var pos = msg.ReachPoint[0];
            var point = msg.RollPoint[0];
            if (msg.ReachPoint.Count > 1)
            {
                //回退
                var backAfterPos = msg.ReachPoint[1];
                //var afterPoint = msg.RollPoint[1];
                GetActivity().SetBuyItems(backAfterPos);

                //SetDiscountStore(backAfterPos);
            }
            else
            {
                //SetDiscountStore(pos);
                GetActivity().SetBuyItems(pos);
            }
            OnRichManRollDice(msg);
        }
        [MessageHandler(MessageId.SC_UpdateRichManInfo)]
        private void UpdateRichManInfo(SC_UpdateRichManInfo msg)
        {
            if (RichManInfo.Cycle != msg.Cycle)
            {
                EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
            }
            RichManInfo.Cycle = msg.Cycle;
            RichManInfo.CurPoint = msg.CurPoint;
            RichManInfo.DischargeRebate = msg.DischargeRebate;
            RichManInfo.DoubleReward = msg.DoubleReward;
            //RichManInfo.ClaimedIndex = msg.ClaimedIndex;

            OnUpdateRichManInfo?.Invoke(msg);
        }

        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        public async ETTask<List<RankPlayerData>> GetRankDataList()
        {
            if (Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response =await GameDocument.Instance.ActivityManager.CsClaimactivityranking(GetActivity().ID);
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    lastUpdateTime = Time.time;
                    
                    rankData.Clear();
                    for (int i = 0; i < 8; i++)//右侧只显示8条
                    {
                        if (response.RankingInfos.count <= i)
                        {
                            break;
                        }
                        var rankInfo = response.RankingInfos[i];
                        if (rankInfo != null)
                        {
                            rankData.Add(new RankPlayerData(rankInfo, 0));
                        }
                    }
                }

            }

            return rankData;
        }
        #endregion

        public override void Reset()
        {
            RichManInfo = null;
        }

        public void OnDisplayRewards(List<Reward> list)
        {
            if (isCurrentItemDelayShow)
            {
                LastDisplayReward = list;
                return;
            }
            CommGetView.Invoke(list);
        }
        /// <summary>
        /// 大富翁道具延时显示
        /// </summary>
        public void AddDelayShowState()
        {
            isCurrentItemDelayShow = true;
        }

        public void RemoveDelayShowState()
        {
            isCurrentItemDelayShow = false;
        }
        public bool IsCurrentDelayShow()
        {
            return isCurrentItemDelayShow;
        }
        public void ShowLastReward()
        {
            if (LastDisplayReward==null)
            {
                return;
            }
            CommGetView.Invoke(LastDisplayReward);
            LastDisplayReward = null;
            isCurrentItemDelayShow = false;
        }
    }
}