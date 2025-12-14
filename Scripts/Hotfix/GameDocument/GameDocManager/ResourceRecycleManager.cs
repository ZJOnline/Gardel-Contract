using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ResourceRewardInfo
    {
        public EnumFunction function;
        public List<RewardView> rewardlist = new List<RewardView>();
        public FunctionOpenLvConfig config { private set; get; }
        public ResourceRewardInfo(EnumFunction ef, List<Reward> list)
        {
            function = ef;
            rewardlist.Clear();
            foreach (var item in list)
            {
                rewardlist.Add(new RewardView(item));
            }
            config = GameDocument.Instance.PlayerManager.FindFuctionConfigById(function);
        }
    }
    public class ResourceRecycleManager : GameDocManagerBase
    {
        public Action action_DataUpdate;
        public List<ResourceRewardInfo> SourceList { private set; get; }
        public Consume Consume_Base { private set; get; }
        public Consume Consume_Advanced { private set; get; }

        public bool CanShowBtn
        {
            get
            {
                return SourceList.Count > 0 && Consume_Base != null && Consume_Advanced != null;
            }
        }
        protected override void OnInit()
        {
            SourceList = new List<ResourceRewardInfo>();
        }
        public override void Reset()
        {
            SourceList.Clear();
            Consume_Base = null;
            Consume_Advanced = null;
        }

        public async ETTask GetResourceRecycleInfo()
        {
            await MessageSendHelper.CsClaimresourcerecycleinfo(new CS_ClaimResourceRecycleInfo());
        }

        [MessageHandler(MessageId.SC_ClaimResourceRecycleInfo)]
        private void OnSCClaimResourceRecycleInfo(SC_ClaimResourceRecycleInfo response)
        {
            SourceList.Clear();
            foreach (var item in response.Rewards.ToList())
            {
                SourceList.Add(new ResourceRewardInfo(item.Function, item.Rewards.ToList()));
            }
            Consume_Base = response.BaseConsume;
            Consume_Advanced = response.AdvancedConsume;
            action_DataUpdate?.Invoke();
        }

        public async void Send_CS_ClaimResourceRecycleReward(int claimType)
        {
            var response = await MessageSendHelper.CsClaimresourcerecyclereward(new CS_ClaimResourceRecycleReward() { ClaimType = claimType });
            if(response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //领取成功之后客户端处理清除数据
                Reset();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
    }
}
