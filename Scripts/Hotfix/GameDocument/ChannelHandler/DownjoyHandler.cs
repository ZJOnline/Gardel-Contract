using ETHotfix.GameManager;
using GPPlatform;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class DownjoyHandler : BaseChannelHandler
    {
        public override UserLoginApproach curApproach => UserLoginApproach.Downjoy;

        public DownjoyHandler(BaseChannel baseChannel) : base(baseChannel)
        {

        }

        public override async void Pay(int productId)
        {
            var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex != -1)
            {
                var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, string.Empty, ChannelType.Downjoy.ToString(),
                    serverIndex, SDKManager.SourceId, SystemInfo.deviceModel, rmb);
                if (response.IsSuccess())
                {
                    var ret = await SDKManager.Pay(response.order_uid);
                    Debug.Log(ret);
                }
                else if (response.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
            }
        }
    }
}