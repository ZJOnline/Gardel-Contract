using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using LitJson;

namespace ETHotfix
{
    public class XiaomiHandler : BaseChannelHandler
    {
        public class GameInfoField {
            public const string GAME_USER_ROLEID = "roleId";
            public const string GAME_USER_ROLE_NAME = "roleName";
            public const string GAME_USER_LV = "lv";
            public const string GAME_USER_SERVER_NAME = "serverName";
            public const string GAME_USER_BALANCE = "balance";
            public const string GAME_USER_GAMER_VIP = "vip";
            public const string GAME_USER_PARTY_NAME = "partyName";
        }
        
        protected override bool isWaitUseChooser => true;
        private XiaomiChannel channel;
        public const string payType = "XIAOMI";
        public XiaomiHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            channel = (XiaomiChannel)baseChannel;
            channel.MiAppId = "2882303761520149194";
            channel.MiAppKey = "5752014951194";
        }

        /// <summary>
        /// 小米用户协议，进游戏必调
        /// </summary>
        public void AgreedUserAgreement()
        {
            channel.AgreedUserAgreement();
        }
        
        public async override void Pay(int productId)
        {
            // var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex == -1)
            {
                return;
            }

            var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, payType,
                serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
            if (!response.IsSuccess())
            {
                if (response.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
                return;
            }

            JsonData jsonData = new JsonData();
            
            jsonData[GameInfoField.GAME_USER_BALANCE] = GameDocument.Instance.PlayerManager.Diamond.ToString(); //用户余额
            jsonData[GameInfoField.GAME_USER_GAMER_VIP] = GameDocument.Instance.PlayerManager.VipLevel.ToString(); //vip等级
            jsonData[GameInfoField.GAME_USER_LV] = GameDocument.Instance.PlayerManager.PlayerLv.ToString(); //角色等级
            jsonData[GameInfoField.GAME_USER_PARTY_NAME] = "无"; //工会，帮派
            jsonData[GameInfoField.GAME_USER_ROLE_NAME] = GameDocument.Instance.PlayerManager.PlayerName; //角色名称
            jsonData[GameInfoField.GAME_USER_ROLEID] = GameDocument.Instance.PlayerManager.PlayerId; //角色id
            string serverName = GameDocument.Instance.LoginManager.GetServerNameByIndex(serverIndex);
            jsonData[GameInfoField.GAME_USER_SERVER_NAME] = serverName; //所在服务器
            var isSuccess = await SDKManager.Pay(productIdStr,response.order_uid,jsonData.ToJson());
            if (!isSuccess)
            {
                return;
            }
            
            // var r = await PlatformInterface.HuaweiReportPayOrder(response.order_uid, payType,
            //     channel.PayInAppPurchaseData, channel.PayInAppDataSignature);
            // GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
            // if (!r.IsSuccess())
            // {
            //     if (response.HasNetworkIssue())
            //     {
            //         TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
            //     }
            //     else
            //     {
            //         TipsView.ShowTipsView(response.RetDesc);
            //     }
            //     return;
            // }
            // channel.DonePay(channel.PayInAppPurchaseData);
        }
    }
}
