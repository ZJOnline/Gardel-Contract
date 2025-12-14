using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Excel;
using ExcelModelBase;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public partial class AncientTempleManager : GameDocManagerBase
    {
        public enum DrawCount { One = 0, Ten = 1 };
        private MultiKeyDictionary<RollCard> rollCardCfg;
        public List<RollCard> listCardPoolInfo;//只存类型为上古神庙的卡池
        public Proto.RollCardOne baseInfo;//当前抽卡系统的信息
        public int ChangePoolCount { get; private set; }//手动切换卡池次数
        public long NextRefreshTime { get; private set; }//自动切换卡池时间戳
        public RollCard activityPool => rollCardCfg["id"][baseInfo.Pool];//当前激活的卡池
        //public RollCard activityPool => rollCardCfg["id"][poolTest];//当前激活的卡池配置信息
        public int activetyPoolIndex => baseInfo.Pool;//当前激活的卡池索引；1base
        //public int activetyPoolIndex => this.poolTest;

        /// <summary>/// 是否只用红钻/// </summary>
        public bool isOnlyUseReplaceRes = false;

        /// <summary>/// 抽卡结果/// </summary>
        public List<Reward> listReward = new List<Reward>();

        public Action RefreshViewHandle;
        public Action<List<Reward>> DrawCardHandle;//抽卡结果返回后派发

        /// <summary> 保底已抽次数 </summary>
        public int LuckTimes => baseInfo != null ? baseInfo.RollLuckTimes : -1;
        /// <summary> 还需抽几次才保底 </summary>
        public int LuckTimesRemaining => activityPool.luckpool[1] - this.LuckTimes;

        override public void Reset()
        {

        }

        protected override void OnInit()
        {
            listCardPoolInfo = new List<RollCard>();
            rollCardCfg = GameDocument.Instance.ExcelLoader.GetExcelData<RollCard>();
            InitInfo();
        }

        /// <summary>
        /// 加载所有卡池配置信息
        /// </summary>
        private void InitInfo()
        {
            listCardPoolInfo.Clear();
            for (int i = 1, count = rollCardCfg.ToList().Count + 1; i < count; ++i)
            {
                RollCard currentCardPool = rollCardCfg["id"][i];
                if (currentCardPool.type == (int)Proto.RollCardType.RGodtemp)
                {
                    //当前卡池为上古神庙时才加入列表
                    listCardPoolInfo.Add(currentCardPool);
                }
            }
        }

        /// <summary>
        /// 获取抽卡系统信息
        /// </summary>
        /// <returns></returns>
        public void RequestRollCardPanel()
        {
            _ = MessageSendHelper.CsRollcardpanel(new CS_RollCardPanel() { Type = (int)RollCardType.RGodtemp });
            // baseInfo = response.BaseInfo;
            // ChangePoolCount = response.Change;
            // NextRefreshTime = response.NextAutoTime;
        }

        /// <summary>
        /// 抽卡系统信息返回
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RollCardPanel)]
        public void ResponseRollCardPanel(SC_RollCardPanel response)
        {
            baseInfo = response.BaseInfo;

            if (baseInfo == null) baseInfo = new RollCardOne() { Pool = 1 };

            ChangePoolCount = response.Change;
            NextRefreshTime = response.NextAutoTime;
            RefreshViewHandle?.Invoke();
        }

        /// <summary>
        /// 抽卡，会先判断是否有足够的抽卡资源
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public async void RequestDrawCard(DrawCount count)
        {
            if (!HasEnoughRes(count)) return;

            int costMethod = isOnlyUseReplaceRes ? 0 : 1;
            var response = await MessageSendHelper.CsRollcard(new CS_RollCard() { Type = (int)RollCardType.RGodtemp, Num = (int)count, Cost = costMethod });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                listReward.Clear();
                for (int i = 0, rewardsCount = response.Rewards.Count; i < rewardsCount; ++i)
                {
                    listReward.Add(response.Rewards[i]);
                }
                List<Reward> disorderList = CommonTools.DisorderList<Reward>(listReward);
                DrawCardHandle?.Invoke(disorderList);
                RefreshViewHandle?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public int poolTest = 1;

        /// <summary>
        /// 切换卡池
        /// </summary>
        /// <param name="poolNum"></param>
        /// <returns></returns>
        public async void RequestChangePool(int poolNum)
        {
            this.poolTest = poolNum;
            var response = await MessageSendHelper.CsRollcardchange(new CS_RollCardChange() { Pool = poolNum });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                // RefreshViewHandle?.Invoke();//会同时返回SC_RollCardPanel，在它里面派发刷新事件
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 是否有充足的抽卡资源
        /// </summary>
        /// <param name="drawCount">抽卡次数</param>
        /// <returns></returns>
        private bool HasEnoughRes(DrawCount drawCount)
        {
            ResUtil.NeedRes needRes = GetResNeedCount(drawCount);

            if (!needRes.IsEnoughRes)//资源不足
            {
                if (needRes.ItemCount > 0)
                {
                    //抽卡道具不足
                    ResUtil.ItemLack();
                }
                else if (needRes.ReplaceResCount > 0)
                {
                    ResUtil.CouponLack();//点券不足
                }
                return false;
            }
            return true;
        }

        /// <summary>
        /// 抽卡需要的资源
        /// </summary>
        /// <param name="drawCount"></param>
        /// <returns></returns>
        public ResUtil.NeedRes GetResNeedCount(DrawCount drawCount)
        {
            ResUtil.NeedRes needRes;
            if (drawCount == DrawCount.One)
            {
                // needRes = ResUtil.GetNeedReplaceRes(1, (int)ItemIDEnum.AdvancedCallReel, (int)RewardTypeEnum.RteCoupon, 0, Config.drawcardcoupon, true, isOnlyUseReplaceRes);//暂时用高级召唤券
                //needRes = ResUtil.GetNeedReplaceRes(1, activityPool.cost1[1], activityPool.othercost1[0], 0, activityPool.othercost1[2], true, isOnlyUseReplaceRes);
                needRes = ResUtil.GetNeedReplaceRes(1, activityPool.othercost1[1], activityPool.cost1[0], activityPool.cost1[1], activityPool.cost1[2], true, isOnlyUseReplaceRes);
            }
            else
            {
                // needRes = ResUtil.GetNeedReplaceRes(10, (int)ItemIDEnum.AdvancedCallReel, (int)RewardTypeEnum.RteCoupon, 0, Config.drawcardcoupon, true, isOnlyUseReplaceRes);
                //needRes = ResUtil.GetNeedReplaceRes(1, activityPool.cost10[1], activityPool.othercost10[0], 0, activityPool.othercost10[2], true, isOnlyUseReplaceRes);
                needRes = ResUtil.GetNeedReplaceRes(10, activityPool.othercost10[1], activityPool.cost10[0], activityPool.cost10[1], activityPool.cost1[2], true, isOnlyUseReplaceRes);
            }
            return needRes;
        }
        /// <summary>
        /// 获取当前激活卡池的保底信息
        /// </summary>
        /// <returns></returns>
        //public Proto.RollCardLuck GetActivityNextInfo()
        //{
        //    if (baseInfo.Luck == null || baseInfo.Luck.Count < activetyPoolIndex - 1 || baseInfo.Luck.Count == 0) 
        //        return null;
        //    return baseInfo.Luck[activetyPoolIndex - 1];
        //}

    }
}

