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
    public class HeishaHandler : BaseChannelHandler
    {
        protected override bool isWaitUseChooser => true;
        private HeishaChannel channel;
        public const string payType = "BLACKSHARK";
        public HeishaHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            channel = (HeishaChannel)baseChannel;
            channel.AppId = "7365239278";
            channel.AppKey = "db770bf509ab40f598ed7402167321b7";
        }

        /// <summary>
        /// 黑鲨用户协议，进游戏必调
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

            var signOrder = await PlatformInterface.HeishaSignOrder(GameDocument.Instance.PlayerManager.PlayerId,
                response.order_uid);
            
            
            JsonData jsonData = new JsonData();
            jsonData["app_id"] = signOrder.app_id;//游戏 ID
            jsonData["product_code"] = signOrder.product_code;//CP 游戏道具 ID
            jsonData["product_body"] = signOrder.product_body;//游戏道具名称
            jsonData["product_detail"] = signOrder.product_detail;//游戏道具说明
            jsonData["total_amount"] = signOrder.total_amount;//总金额，单位分
            jsonData["out_trade_no"] = signOrder.out_trade_no;//CP 订单 ID
            jsonData["notify_url"] = signOrder.notify_url;//CP 订单 ID
            jsonData["uid"] = signOrder.uid;//黑鲨游戏账户用户 ID
            jsonData["time_start"] = signOrder.time_start;//订单创建时间
            jsonData["time_expire"] = signOrder.time_expire;//订单超时时间
            jsonData["sign"] = signOrder.sign;//参数签名
            jsonData["buyNum"] = signOrder.buyNum;//道具购买的数量
            
            var isSuccess = await SDKManager.Pay(jsonData.ToJson());
            if (!isSuccess)
            {
                return;
            }
            
            
        }
    }
}
