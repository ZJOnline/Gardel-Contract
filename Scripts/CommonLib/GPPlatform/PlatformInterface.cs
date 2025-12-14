using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GPCommon;
using Newtonsoft.Json;
using UnityEngine;

namespace GPPlatform
{
    public static class PlatformInterface
    {
        public static bool IsSuccess(this IPlatformOutput output)
        {
            return output.RetCode == PlatformAPISetting.SuccessRetCode;
        }

        public static bool HasNetworkIssue(this IPlatformOutput output)
        {
            return output.RetCode == PlatformAPISetting.NetworkIssueRetCode;
        }

        public static Action<IPlatformAPI, bool> OnApiRequesting;

        public const int MaxLanguageTypeNum = 5;
        public static Func<int> GetLanguageType; // 0 简体 1 英文 2 繁体 3 日文 4 韩文

        /// <summary>
        /// 注册帐号请求
        /// </summary>
        /// <param name="passportId">通行证id</param>
        /// <param name="password">密码</param>
        /// <param name="verifyCode">短信验证码</param>
        /// <param name="source">来源</param>
        /// <param name="deviceName">设备名称</param>
        public static async Task<Register.Output> Register(
            string passportId,
            string password,
            string verifyCode,
            int source,
            string deviceName,
            string mac)
        {
            var api = new Register(new Register.Input()
            {
                passportId = SafeString(passportId),
                password = SafeString(password),
                verifyCode = verifyCode,
                source = source,
                deviceName = SafeString(deviceName),
                mac = SafeString(mac)
            });

            await APISend(api);

            return api.RequestOutput;
        }


        /// <summary>
        /// 游客注册帐号请求 (快速注册流程)
        /// </summary>
        public static async Task<TouristsRegister.Output> TouristsRegister(
            int source, string deviceName, string mac)
        {
            var api = new TouristsRegister(new TouristsRegister.Input()
            {
                source = source,
                deviceName = SafeString(deviceName),
                mac = SafeString(mac)
            });

            await APISend(api);

            return api.RequestOutput;
        }


        /// <summary>
        /// 帐号登陆请求
        /// </summary>
        /// <param name="passportId">通行证id</param>
        /// <param name="password">密码</param>
        /// <param name="channelID">用户渠道编号</param>
        /// <param name="thirdUserId">第三方登录的UserId</param>
        /// <param name="thirdToken">第三方登录的Token</param>
        public static async Task<Login.Output> Login(
            string passportId,
            string password,
            string channelID,
            string thirdUserId,
            string thirdToken)
        {
            var api = new Login(new Login.Input()
            {
                passportId = SafeString(passportId),
                password = SafeString(password),
                channelID = SafeString(channelID),
                thirdUserId = SafeString(thirdUserId),
                thirdToken = SafeString(thirdToken),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 修改账号密码请求 (快速注册流程 游客修改账号密码，升级为正式用户)
        /// </summary>
        /// <param name="passportId">通行证id</param>
        /// <param name="password">密码</param>
        /// <param name="userId">userId</param>
        public static async Task<UpdateUserAccount.Output> UpdateUserAccount(
            string passportId,
            string password,
            string userId)
        {
            var api = new UpdateUserAccount(new UpdateUserAccount.Input()
            {
                passportId = SafeString(passportId),
                password = SafeString(password),
                userId = SafeString(userId),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 游客绑定（游客转正， 针对第三方渠道，如果是官方渠道请直接修改账号密码）
        /// </summary>
        /// <param name="touristsUserId">游客用户id	</param>
        /// <param name="bindChannel">绑定到的渠道	</param>
        /// <param name="bindPlatform">绑定到的平台	</param>
        /// <param name="source">来源	</param>
        /// <param name="userId">第三方用户id（可能为空）</param>
        /// <param name="userToken">第三方token</param>
        public static async Task<TouristsBindAccount.Output> TouristsBindAccount(
            string touristsUserId,
            string bindChannel,
            string bindPlatform,
            int source,
            string userId,
            string userToken)
        {
            var api = new TouristsBindAccount(new TouristsBindAccount.Input()
            {
                touristsUserId = SafeString(touristsUserId),
                bindChannel = SafeString(bindChannel),
                bindPlatform = SafeString(bindPlatform),
                source = source,
                userId = SafeString(userId),
                userToken = SafeString(userToken)
            });

            await APISend(api);

            return api.RequestOutput;
        }


        /// <summary>
        /// 设备激活
        /// </summary>
        /// <param name="mac"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static async Task<DeviceActive.Output> DeviceActive(
            string mac,
            int source
            )
        {
            var api = new DeviceActive(new DeviceActive.Input()
            {
                mac = SafeString(mac),
                sourceId = source,

            });
            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 修改密码请求
        /// </summary>
        /// <param name="passportId">通行证id</param>
        /// <param name="password">密码</param>
        /// <param name="newPassword">新密码</param>
        /// <param name="verifyCode">短信验证码</param>
        public static async Task<Password.Output> Password(
            string passportId,
            string password,
            string newPassword,
            int verifyCode)
        {
            var api = new Password(new Password.Input()
            {
                passportId = SafeString(passportId),
                password = SafeString(password),
                newPassword = SafeString(newPassword),
                verifyCode = verifyCode,
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 获取游戏服务器列表
        /// </summary>
        /// <param name="gameId">游戏唯一标识，可以为游戏名称</param>
        /// <param name="zoneName">大区名称</param>
        /// <param name="userId">用户ID</param>
        /// <param name="userToken">用户Token</param>
        /// <param name="deviceName">设备名</param>
        /// <param name="source">来源</param>
        /// <param name="endPoint">来源</param>
        /// <param name="clientVersion">来源</param>
        public static async Task<ServerList.Output> Serverlist(
            string gameId,
            string zoneName,
            string userId,
            string userToken,
            string deviceName,
            string mac,
            int source,
            string endPoint,
            string clientVersion)
        {
            var api = new ServerList(new ServerList.Input()
            {
                gameId = SafeString(gameId),
                zoneName = SafeString(zoneName),
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                deviceName = SafeString(deviceName),
                mac = SafeString(mac),
                endPoint = SafeString(endPoint),
                clientVersion = SafeString(clientVersion),
                source = source
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 获取一个空闲的游戏服务器
        /// </summary>
        /// <param name="gameId">游戏唯一标识，可以为游戏名称</param>
        /// <param name="zoneName">大区名称</param>
        /// <param name="userId">用户ID</param>
        /// <param name="aCode">激活码</param>
        /// <param name="userToken">用户Token</param>
        public static async Task<GetOneServer.Output> GetOneServer(
            string gameId,
            string zoneName,
            string userId,
            string userToken,
            string aCode)
        {
            var api = new GetOneServer(new GetOneServer.Input()
            {
                zoneName = SafeString(zoneName),
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                aCode = SafeString(aCode)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 绑定账号的手机
        /// </summary>
        /// <param name="phone">手机号码</param>
        /// <param name="verCode">验证码</param>
        /// <param name="passportId">账号ID</param>
        public static async Task<Bindphone.Output> BindPhone(
            string phone,
            string verCode,
            string passportId)
        {
            var api = new Bindphone(new Bindphone.Input()
            {
                phone = SafeString(phone),
                passportId = SafeString(passportId),
                verCode = SafeString(verCode)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 解绑手机号
        /// </summary>
        /// <param name="phone"></param>
        /// <param name="verCode"></param>
        /// <param name="passportId"></param>
        public static async Task<UnBindphone.Output> UnBindPhone(
            string phone,
            string verCode,
            string passportId)
        {
            var api = new UnBindphone(new UnBindphone.Input()
            {
                phone = SafeString(phone),
                passportId = SafeString(passportId),
                verCode = SafeString(verCode)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 绑定身份信息
        /// </summary>
        /// <param name="realName">真实姓名</param>
        /// <param name="idcard">身份证号</param>
        /// <param name="passportId">账号</param>
        public static async Task<BindIdcard.Output> BindingIdcard(
            string realName,
            string idcard,
            string passportId)
        {
            var api = new BindIdcard(new BindIdcard.Input
            {
                realName = SafeString(realName),
                cardValue = SafeString(idcard),
                cardType = "ID_card",
                userId = SafeString(passportId)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<GetAlipayAuthInfo.Output> GetAlipayAuthInfo()
        {
            var api = new GetAlipayAuthInfo(new GetAlipayAuthInfo.Input
            {

            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 获取手机验证码
        /// </summary>
        /// <param name="phone">要接收验证码的手机</param>
        public static async Task<GetVercode.Output> GetVercode(
            string phone,
            GetVercode.EnumVercodeType tpType)
        {
            var api = new GetVercode(new GetVercode.Input
            {
                phone = SafeString(phone),
                tmplType = (int)tpType
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 获取公告
        /// </summary>
        /// <param name="noticeNum">数量默认3</param>
        public static async Task<GetNotice.Output> GetNotice(
            int noticeNum = 3)
        {
            var api = new GetNotice(new GetNotice.Input
            {
                noticeNum = noticeNum
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 获取角色登录服务器数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userToken">用户Token</param>
        /// <param name="dataIndex">保存index （1-9）</param>
        public static async Task<GetUserInfo.Output> GetUserInfo(
            string userId,
            string userToken,
            int dataIndex)
        {
            var api = new GetUserInfo(new GetUserInfo.Input()
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                dataIndex = dataIndex,
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 上传用户登录服务器数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userToken">用户Token</param>
        /// <param name="dataIndex">保存index （1-9）</param>
        /// <param name="dataContent">保存数据（json 字符串）</param>
        public static async Task<UploadUserInfo.Output> UploadUserInfo(
            string userId,
            string userToken,
            int dataIndex,
            string dataContent)
        {
            var api = new UploadUserInfo(new UploadUserInfo.Input()
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                dataIndex = dataIndex,
                dataContent = SafeString(dataContent),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 上传用户登录服务器信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="serverIndex">服务器Index</param>
        public static async Task<ReportUserServer.Output> ReportUserServer(
            string userId,
            string serverIndex)
        {
            var api = new ReportUserServer(new ReportUserServer.Input()
            {
                userId = SafeString(userId),
                serverIndex = SafeString(serverIndex)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 找回密码请求
        /// </summary>
        /// <param name="passportId">通行证id</param>
        /// <param name="phone"></param>
        /// <param name="mail"></param>
        /// <param name="newPassword">新密码</param>
        /// <param name="verifyCode">短信验证码</param>
        public static async Task<RetrievePassword.Output> RetrievePassword(
            string passportId,
            string phone,
            string mail,
            string newPassword,
            string verifyCode)
        {
            var api = new RetrievePassword(new RetrievePassword.Input()
            {
                passportId = SafeString(passportId),
                newPassword = SafeString(newPassword),
                phone = SafeString(phone),
                email = SafeString(mail),
                verCode = verifyCode,
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 查询防沉迷信息
        /// </summary>
        /// <param name="userId">用户id</param>
        public static async Task<GetAntiInfo.Output> GetAntiInfo(string userId)
        {
            var api = new GetAntiInfo(new GetAntiInfo.Input()
            {
                userId = SafeString(userId)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 防沉迷绑定身份证
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="idCard">身份证</param>
        /// <param name="realName">真实姓名</param>
        public static async Task<AntiBindIdCard.Output> AntiBindIdCard(string userId, string idCard, string realName)
        {
            var api = new AntiBindIdCard(new AntiBindIdCard.Input()
            {
                userId = SafeString(userId),
                idNum = SafeString(idCard),
                name = SafeString(realName),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        //客服工单

        /// <summary>
        ///  第一次提问
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userToken"></param>
        /// <param name="userName"></param>
        /// <param name="serverIndex"></param>
        /// <param name="quTitle"></param>
        /// <param name="question"></param>
        /// <param name="phoneType"></param>
        /// <returns></returns>
        public static async Task<CustomServiceSubmitQuestion.Output> CustomServiceSubmitQuestion(
            string userId,
            string userToken,
            string userName,
            string serverIndex,
            string quTitle,
            string question,
            string phoneType
        )
        {
            var api = new CustomServiceSubmitQuestion(new CustomServiceSubmitQuestion.Input()
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                userName = SafeString(userName),
                serverIndex = SafeString(serverIndex),
                quTitle = SafeString(quTitle),
                question = SafeString(question),
                phoneType = SafeString(phoneType)
            });
            await APISend(api);
            return api.RequestOutput;
        }

        /// <summary>
        ///  获取工单列表
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userToken"></param>
        /// <param name="serverIndex"></param>
        /// <returns></returns>
        public static async Task<CustomServiceGetWoinfos.Output> CustomServiceGetWoinfos(
            string userId,
            string userToken,
            string serverIndex
        )
        {
            var api = new CustomServiceGetWoinfos(
                new CustomServiceGetWoinfos.Input
                {
                    userId = SafeString(userId),
                    userToken = SafeString(userToken),
                    serverIndex = SafeString(serverIndex)
                }
            );
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<CustomServiceGetWoDetail.Output> CustomServiceGetWoDetail(
            string userId,
            string userToken,
            string woId
        )
        {
            var api = new CustomServiceGetWoDetail(new CustomServiceGetWoDetail.Input
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                woId = SafeString(woId),
            });
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<CustomServiceContinueQuestion.Output> CustomServiceContinueQuestion(
            string userId,
            string userToken,
            string question,
            string woId
        )
        {
            var api = new CustomServiceContinueQuestion(new CustomServiceContinueQuestion.Input
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                question = SafeString(question),
                woId = SafeString(woId),
            });
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<CustomServiceDelWoinfo.Output> CustomServiceDelWoinfo(
            string userId,
            string userToken,
            string woId
        )
        {
            var api = new CustomServiceDelWoinfo(new CustomServiceDelWoinfo.Input
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                woId = SafeString(woId),
            });
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<CustomServiceDelWoinfos.Output> CustomServiceDelWoinfos(
          string userId,
          string userToken,
          List<string> woIds
      )
        {
            var api = new CustomServiceDelWoinfos(new CustomServiceDelWoinfos.Input
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                woIds = woIds,
            });
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<CustomServiceRedPoint.Output> CustomServiceRedPoint(
            string userId,
            string userToken,
            string serverIndex
        )
        {
            var api = new CustomServiceRedPoint(new CustomServiceRedPoint.Input
            {
                userId = SafeString(userId),
                userToken = SafeString(userToken),
                serverIndex = SafeString(serverIndex),
            });
            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<SubmitQuestion.Output> SubmitQuestion(
            string userIds,
            string userTokens,
            string userNames,
            string quTitles,
            string questions,
            string phoneTypes,
            int index)
        {
            var api = new SubmitQuestion(new SubmitQuestion.Input()
            {
                userId = SafeString(userIds),
                userToken = SafeString(userTokens),
                userName = SafeString(userNames),
                serverIndex = index,
                quTitle = SafeString(quTitles),
                question = SafeString(questions),
                phoneType = SafeString(phoneTypes),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="userId">必填</param>
        /// <param name="productUid">在第三方后台配的产品Id</param>
        /// <param name="payType">可传参数(APPLE，GOOGLE，FACEBOOK，STEAM，WECHAT，ALIPAY，WANBA)</param>
        /// <param name="serverIndex">必传</param>
        /// <param name="source">來源</param>
        /// <param name="deviceName">設備名稱</param>
        /// <returns></returns>
        public static async Task<CreatePayOrder.Output> CreatePayOrder(
            string userId,
            string productUid,
            string payType,
            int serverIndex,
            int source,
            string deviceName,
            int payPrice = 0)
        {
            var api = new CreatePayOrder(new CreatePayOrder.Input()
            {
                userId = SafeString(userId),
                productUid = SafeString(productUid),
                payType = SafeString(payType),
                serverIndex = serverIndex,
                source = source,
                deviceName = SafeString(deviceName),
                payPrice = payPrice,
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 支付宝预下单
        /// </summary>
        /// <param name="orderuid"></param>
        /// <returns></returns>
        public static async Task<aliPayUnifiedorder.Output> AliPayUnifiedorder(string orderuid)
        {
            var api = new aliPayUnifiedorder(new aliPayUnifiedorder.Input()
            {
                orderUid = SafeString(orderuid),
                returnUrl = string.Empty,
                trade_type = "APP"
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 微信预下单(H5、APP)
        /// </summary>
        /// <param name="orderuid"></param>
        /// <returns></returns>
        public static async Task<WeChatUnifiedorder.Output> WeChatUnifiedorder(string orderuid)
        {
            var api = new WeChatUnifiedorder(new WeChatUnifiedorder.Input()
            {
                orderUid = SafeString(orderuid),
                trade_type = "APP"
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 应用宝预下单
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="openKey"></param>
        /// <param name="payType"></param>
        /// <param name="pf"></param>
        /// <param name="pfkey"></param>
        /// <param name="zoneid"></param>
        /// <param name="goodsurl"></param>
        /// <param name="orderUid"></param>
        /// <returns></returns>
        public static async Task<YsdkUnifiedorder.Output> YsdkUnifiedorder(string openId,
         string openKey,
         string payType,
         string pf,
         string pfkey,
         string zoneid,
         string goodsurl,
         string orderUid)
        {
            var api = new YsdkUnifiedorder(new YsdkUnifiedorder.Input()
            {
                openId = SafeString(openId),
                openKey = SafeString(openKey),
                payType = SafeString(payType),
                pf = SafeString(pf),
                pfkey = SafeString(pfkey),
                zoneid = SafeString(zoneid),
                goodsurl = SafeString(goodsurl),
                orderUid = SafeString(orderUid),
            }); 

            await APISend(api);

            return api.RequestOutput;
        }

        
        /// <summary>
        /// 上报订单数据
        /// </summary>
        /// <param name="order_uid">必填</param>
        /// <param name="payType">可传参数(APPLE，GOOGLE，FACEBOOK，STEAM，WECHAT，ALIPAY，WANBA)</param>
        /// <param name="receipt_data">苹果上报参数	其他支付方式不传</param>
        /// <param name="purchaseData">google上报参数	其他支付方式不传</param>
        /// <param name="signture">google上报参数	其他支付方式不传</param>
        /// <returns></returns>
        public static async Task<ReportPayOrder.Output> ReportPayOrder(
            string order_uid,
            string payType,
            string receipt_data,
            string purchaseData,
            string signture)
        {
            var api = new ReportPayOrder(new ReportPayOrder.Input()
            {
                order_uid = SafeString(order_uid),
                payType = SafeString(payType),
                receipt_data = SafeString(receipt_data),
                purchaseData = SafeString(purchaseData),
                signture = SafeString(signture)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<SimulateOrder.Output> SimulateOrder(
         string userId,
         string productUid,
         string payType,
         int serverIndex,
         int source,
         string deviceName,
         float payPrice)
        {
            var api = new SimulateOrder(new SimulateOrder.Input()
            {
                userId = SafeString(userId),
                productUid = SafeString(productUid),
                payType = SafeString(payType),
                serverIndex = serverIndex,
                source = source,
                payPrice = payPrice,
                deviceName = SafeString(deviceName)
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 哔哩哔哩订单签名请求
        /// </summary>
        /// <param name="uid"> bilibili平台用户的唯一标识</param>
        /// <param name="username">bilibili平台用户昵称</param>
        /// <param name="serverId">bilibili分配的区服id</param>
        /// <param name="role"> 用户游戏内角色名，长度不超过64</param>
        /// <param name="out_trade_no">商户订单号</param>
        /// <returns></returns>
        public static async Task<BilibiliSignOrder.Output> BiliBiliSignOrder(string out_trade_no, string username, string role, string serverId)
        {
            var api = new BilibiliSignOrder(new BilibiliSignOrder.Input()
            {
                out_trade_no = out_trade_no,
                username = username,
                role = role,
                serverId = serverId
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<AligamesGameSign.Output> AligamesGameSign(string orderUid)
        {
            var api = new AligamesGameSign(new AligamesGameSign.Input()
            {
                orderUid = orderUid
            });

            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<HeishaSignOrder.Output> HeishaSignOrder(string uid,string orderId)
        {
            var api = new HeishaSignOrder(new HeishaSignOrder.Input()
            {
                orderUuid = orderId,
                userId = uid,
            });

            await APISend(api);
            return api.RequestOutput;
        }
        
        /// <summary>
        /// 上报订单数据
        /// </summary>
        /// <param name="order_uid">必填</param>
        /// <param name="payType">可传参数(APPLE，GOOGLE，FACEBOOK，STEAM，WECHAT，ALIPAY，WANBA)</param>
        /// <param name="purchaseData">google上报参数	其他支付方式不传</param>
        /// <param name="signture">google上报参数	其他支付方式不传</param>
        /// <returns></returns>
        public static async Task<HuaweiReportPayOrder.Output> HuaweiReportPayOrder(
            string order_uid,
            string payType,
            string inAppPurchaseData,
            string inAppDataSignature)
        {
            var api = new HuaweiReportPayOrder(new HuaweiReportPayOrder.Input()
            {
                order_uid = SafeString(order_uid),
                payType = SafeString(payType),
                inAppPurchaseData = SafeString(inAppPurchaseData),
                inAppDataSignature = SafeString(inAppDataSignature),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// Vivo加签
        /// </summary>
        /// <param name="orderUuid">平台订单编号</param>
        /// <returns></returns>
        public static async Task<VivoSignOrder.Output> VivoSignOrderI(string orderUuid)
        {
            var api = new VivoSignOrder(new VivoSignOrder.Input()
            {
                orderUuid = orderUuid
            });

            await APISend(api);
            return api.RequestOutput;
        }

        /// <summary>
        /// Vivo补单
        /// </summary>
        /// <param name="orderNo">平台订单编号</param>
        /// <returns></returns>
        public static async Task<VivoResendOrder.OutPut> VivoResendOrderI(string orderNo)
        {
            var api = new VivoResendOrder(new VivoResendOrder.Input()
            {
                orderNo = orderNo
            });

            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<OppoSignOrder.OutPut> OppoSignOrderI(string orderUuid)
        {
            var api = new OppoSignOrder(new OppoSignOrder.Input()
            {
                orderUuid = orderUuid
            });

            await APISend(api);
            return api.RequestOutput;
        }

        public static async Task<AppsflyerRegister.Output> AppsflyerRegister(
        string userId,
        string registrationMethod)
        {
            var api = new AppsflyerRegister(new AppsflyerRegister.Input()
            {
                userId = SafeString(userId),
                registrationMethod = SafeString(registrationMethod),
                appsflyerId = SDKManager.GetAppsflyerId(),
                advertisingId = SDKManager.GetAdvertisingID(true),
                idfa = SDKManager.GetAdvertisingID(false),
                os = SystemInfo.operatingSystem
            });
            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<AppsflyerinfoAddOrUpdate.Output> AppsflyerinfoAddOrUpdate(
        string userId)
        {
            var api = new AppsflyerinfoAddOrUpdate(new AppsflyerinfoAddOrUpdate.Input()
            {
                userId = SafeString(userId),
                appsflyerId = SDKManager.GetAppsflyerId(),
                advertisingId = SDKManager.GetAdvertisingID(true),
                idfa = SDKManager.GetAdvertisingID(false),
                os = SystemInfo.operatingSystem
            });

            await APISend(api);

            return api.RequestOutput;
        }


        public static async Task<ReportActivate.Output> ReportActivate(string adType, string oaid)
        {

            var api = new ReportActivate(new ReportActivate.Input()
            {
                adType = SafeString(adType),
                android_id = SDKManager.GetAndroidId(),
                idfa = SDKManager.GetAdvertisingID(false),//苹果
                imei = SDKManager.GetAndroidIMEI(),
                model = SystemInfo.deviceModel,
                oaid = SDKManager.GetOAID(),
                userAgent = SDKManager.GetUserAgent()
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<ReportRegister.Output> ReportRegister(string adType, string oaid)
        {
            var api = new ReportRegister(new ReportRegister.Input()
            {
                adType = SafeString(adType),
                android_id = SDKManager.GetAndroidId(),
                idfa = SDKManager.GetAdvertisingID(false),//苹果
                imei = SDKManager.GetAndroidIMEI(),
                model = SystemInfo.deviceModel,
                oaid = SDKManager.GetOAID(),
                userAgent = SDKManager.GetUserAgent()
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<ReportTwokeep.Output> ReportTwokeep(string adType, string oaid)
        {
            var api = new ReportTwokeep(new ReportTwokeep.Input()
            {
                adType = SafeString(adType),
                android_id = SDKManager.GetAndroidId(),
                idfa = SDKManager.GetAdvertisingID(false),//苹果
                imei = SDKManager.GetAndroidIMEI(),
                model = SystemInfo.deviceModel,
                oaid = SDKManager.GetOAID(),
                userAgent = SDKManager.GetUserAgent()
            });

            await APISend(api);

            return api.RequestOutput;
        }

        public static async Task<DeviceInfoAddOrUpdate.Output> DeviceInfoAddOrUpdate(string userId, string adType, string oaid)
        {
            var api = new DeviceInfoAddOrUpdate(new DeviceInfoAddOrUpdate.Input()
            {
                adType = SafeString(adType),
                android_id = SDKManager.GetAndroidId(),
                idfa = SDKManager.GetAdvertisingID(false),//苹果
                imei = SDKManager.GetAndroidIMEI(),
                model = SystemInfo.deviceModel,
                oaid = SDKManager.GetOAID(),
                userId = SafeString(userId),
                userAgent = SDKManager.GetUserAgent()
            });

            await APISend(api);

            return api.RequestOutput;
        }


        public static void CompilerHints<TStateMachine>() where TStateMachine : IAsyncStateMachine
        {
            if (!Application.unityVersion.IsNullOrEmpty())
                return;

            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<Register.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<TouristsRegister.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<Login.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<UpdateUserAccount.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<Password.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<ServerList.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<GetOneServer.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<Bindphone.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<UnBindphone.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<BindIdcard.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<GetVercode.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<GetNotice.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<GetUserInfo.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<UploadUserInfo.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<ReportUserServer.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<RetrievePassword.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CustomServiceSubmitQuestion.Output>(),
                default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CustomServiceGetWoinfos.Output>(),
                default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CustomServiceContinueQuestion.Output>(),
                default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CustomServiceDelWoinfo.Output>(),
                default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CustomServiceRedPoint.Output>(),
                default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<SubmitQuestion.Output>(), default(TStateMachine));

            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<ReportPayOrder.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<CreatePayOrder.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<TouristsBindAccount.Output>(), default(TStateMachine));

            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<AntiBindIdCard.Output>(), default(TStateMachine));
            AssemblyUtils.AsyncAwaitHintBuilder(new TaskAwaiter<GetAntiInfo.Output>(), default(TStateMachine));
        }

        public static string ParsePlatformText(this string content)
        {
            try
            {
                var list = JsonConvert.DeserializeObject<string[]>(content);
                if (list.Length != MaxLanguageTypeNum)
                {
                    Debug.LogError($"GPPlatform::返回多语言字符串数组长度不为{MaxLanguageTypeNum}, {content}");
                    return "";
                }

                return list[GetLanguageType == null ? 0 : GetLanguageType.Invoke()];
            }
            catch (Exception e)
            {
                Debug.LogWarning("解析平台服务器返回的json文本出错，需要开启平台服务器的多语言支持");
                return content;
            }
        }

        private static string SafeString(string src)
        {
            return src ?? "";
        }

        private static async Task APISend(IPlatformAPI api)
        {
            OnApiRequesting?.Invoke(api, true);

            if (PlatformAPISetting.SpinRequestMode)
            {
                while (true)
                {
                    api.Send();

                    while (api.Waiting)
                        await Awaiters.NextFrame;

                    if (api.PlatformOutput.HasNetworkIssue())
                        await new WaitForSeconds(PlatformAPISetting.SpinRetryInterval);
                    else
                        break;
                }
            }
            else
            {
                api.Send();

                while (api.Waiting)
                    await Awaiters.NextFrame;
            }

            OnApiRequesting?.Invoke(api, false);
        }

        /// <summary>
        /// 创角流程上报
        /// </summary>
        public static async Task<NewUserReport.Output> NewUserReport(
            string clientVersion,
            string clientVersionType,
            string step,
            long consumeTime,
            string serverIndex = "-1"
            )
        {
            //只要完成了这个埋点的处理就会保存这个数据，之后就不用再发
            if (!PlayerPrefs.HasKey("NEWUSERREPORT") || PlayerPrefs.GetString("NEWUSERREPORT") != "true")
            {
                var api = new NewUserReport(new NewUserReport.Input()
                {
                    sourceId = SDKManager.SourceId,
                    mac = SafeString(SystemInfo.deviceUniqueIdentifier),
                    deviceModel = SafeString(SystemInfo.deviceModel),
                    deviceUniqueIdentifier = SafeString(SystemInfo.deviceUniqueIdentifier),
                    clientVersion = SafeString(clientVersion),
                    clientVersionType = SafeString(clientVersionType),
                    step = SafeString(step),
                    consumeTime = consumeTime,
                    osVersion = SafeString(SystemInfo.operatingSystem),
                    serverIndex = SafeString(serverIndex),
                });
                await APISend(api);

                return api.RequestOutput;
            }
            else
            {
                return new NewUserReport.Output();
            }
        }
    }
}