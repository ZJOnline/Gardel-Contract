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
    public class BilibiliHandler : BaseChannelHandler
    {
        private BilibiliChannel bilibiliChannel;
        public const string payType = "BILIBILI";
        public BilibiliHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            BilibiliChannel.app_id = "5535";
            BilibiliChannel.server_id = "4683";
            BilibiliChannel.merchant_id = "1659";
            BilibiliChannel.app_key = "770cdd21399c49a397d693adf4b77dd2";
            bilibiliChannel = (BilibiliChannel)baseChannel;
            EventManager.Regist(HotfixEventId.OnLoginSuccess, OnLoginSuccess);
            EventManager.Regist(HotfixEventId.OnExitLogin, OnExitLogin);
            bilibiliChannel.InvalidCallbackAction += BilibiliChannel_InvalidCallbackAction;
        }

        private void BilibiliChannel_InvalidCallbackAction()
        {
            GameDocument.Instance.ResetToLoginview();
        }

        private void OnExitLogin()
        {
            StopHeart();
        }

        private void OnLoginSuccess()
        {
            StartHeart();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="productId"></param>
        public async override void Pay(int productId)
        {
            var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex != -1)
            {
                var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, payType,
 serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
                if (response.IsSuccess())
                {
                    string out_trade_no = response.order_uid;
                    //bilibiliChannel.uid
                    var r = await PlatformInterface.BiliBiliSignOrder(out_trade_no,  bilibiliChannel.userName, GameDocument.Instance.PlayerManager.PlayerName, BilibiliChannel.server_id);
                    if (r.IsSuccess())
                    {
                        var parameter = r.unifiedData;
                        var flag = await SDKManager.Pay(
                                      parameter.uid,//uid
                                      parameter.username,//username
                                      parameter.role,//role
                                      parameter.serverId,//serverid
                                      parameter.total_fee.ToString(),//total_fee
                                      parameter.game_money.ToString(), //game_money 
                                      parameter.out_trade_no,//out_trade_no  
                                      parameter.subject, ///subject 充值主题 
                                    parameter.body, ///body 充值描述 
                                    parameter.extension_info, //extension_info 附件信息
                                      parameter.notify_url, //notify_url 异步通知地址 
                                      parameter.order_sign  //order_sign 订单参数签名
                                );
                        if (flag)
                        {
                            GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
                        }
                    }

                }

            }



            ///--------------------------下面为充值测试----------------------------
            ///--------------------------下面为充值测试----------------------------
            ///--------------------------下面为充值测试----------------------------

            //var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            ////TODO:zxl 充值测试
            //string uid = bilibiliChannel.uid;
            //string out_trade_no = "u3d-" + uid + System.DateTime.Now.ToString("yyyyMMddHHmmss");
            //string notify_url = "";
            //string game_money = "100";
            //string money = "1";
            //string data = game_money + money + notify_url + out_trade_no + "wgfykwenagycuf92zzuragjm7mxhvytt";//加密前数据  

            //System.Security.Cryptography.MD5CryptoServiceProvider md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
            //string sign; //加密后数据  
            //byte[] result = md5.ComputeHash(System.Text.Encoding.Default.GetBytes(data));
            //sign = System.BitConverter.ToString(result).Replace("-", "");

            //await SDKManager.Pay(
            //                      uid,//uid
            //                      bilibiliChannel.userName,//username
            //                      GameDocument.Instance.PlayerManager.PlayerName,//role
            //                     "2",//serverid
            //                     money,//total_fee
            //                      game_money, //game_money 
            //                     out_trade_no,//out_trade_no  
            //                       "test subject", ///subject 充值主题 
            //                       "test body", ///body 充值描述 
            //                        string.Empty, //extension_info 附件信息
            //                      notify_url, //notify_url 异步通知地址 
            //                       sign.ToLower()  //order_sign 订单参数签名
            //                );
        }
        public void StartHeart()
        {
            bilibiliChannel.StartHeart();
        }


        private void StopHeart()
        {
            bilibiliChannel.StopHeart();
        }
    }
}
