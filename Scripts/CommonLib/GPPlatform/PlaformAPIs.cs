using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GPPlatform
{
    #region Login Server

    public class GetOneServer : BasePlatformAPI<GetOneServer.Input, GetOneServer.Output>
    {
        [Serializable]
        public class Input
        {
            public string zoneName;
            public string userId;
            public string userToken;
            public string aCode;
        }

        public class Output : BasePlatformOutput
        {
            public string gameId;
            public string zoneName;
            public int serverIndex;
            public string serverIpPort;
            public string serverVersion;
            public string userId;
        }

        public override string URLKey => "getoneserver";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public GetOneServer(Input input) : base(input)
        {
        }
    }

    public class ServerList : BasePlatformAPI<ServerList.Input, ServerList.Output>, IShowMask
    {
        [Serializable]
        public class Input
        {
            public string gameId;
            public string zoneName;
            public string userId;
            public string userToken;
            public string deviceName;
            public int source;
            public string mac;
            public string endPoint;
            public string clientVersion;
        }

        public class Output : BasePlatformOutput
        {
            public ServerInfo[] serverlist;
            public string userId;
            public string userToken;
            public int newUser;
        }

        public class ServerInfo
        {
            public string gameId;
            public string platform;
            public string serverIndex;
            public string zoneName;
            public string serverName;
            public string serverIpPort;
            public int serverState;
            public string recommend;
            public string serverVersion;
            public string apkURL;
            public int sort;
            public int retCode;
            public string retDes;
        }

        public override string URLKey => "serverlist";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public ServerList(Input input) : base(input)
        {
        }
    }

    public class UploadUserInfo : BasePlatformAPI<UploadUserInfo.Input, UploadUserInfo.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public int dataIndex;
            public string dataContent;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "upload_user_info";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public UploadUserInfo(Input input) : base(input)
        {
        }
    }

    public class ReportUserServer : BasePlatformAPI<ReportUserServer.Input, ReportUserServer.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string serverIndex;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "reportUserServer";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public ReportUserServer(Input input) : base(input)
        {
        }
    }

    public class GetNotice : BasePlatformAPI<GetNotice.Input, GetNotice.Output>
    {
        [Serializable]
        public class Input
        {
            public int noticeNum;
        }

        public class Output : BasePlatformOutput
        {
            public NoticeInfo[] noticeDetail;
        }

        public class NoticeInfo
        {
            public string noticeCont;
            public int noticeId;
            public string noticeTitle;
        }

        public override string URLKey => "get_notice";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public GetNotice(Input input) : base(input)
        {
        }
    }

    public class GetUserInfo : BasePlatformAPI<GetUserInfo.Input, GetUserInfo.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public int dataIndex;
        }

        public class Output : BasePlatformOutput
        {
            public string dataContent;
            public string userId;
        }

        public override string URLKey => "get_user_info";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.LoginServerInfo;

        public GetUserInfo(Input input) : base(input)
        {
        }
    }

    #endregion

    #region Account Server

    public class Login : BasePlatformAPI<Login.Input, Login.Output>
    {
        [Serializable]
        public class Input
        {
            public string passportId;
            public string password;
            public string channelID;
            public string thirdUserId;
            public string thirdToken;
        }

        public class Output : BasePlatformOutput
        {
            public string userId;
            public string token;
            public string interfaceName;
            public string phone;
            public string realName;
            public string idCard;
            public bool certification;
        }

#if AESGCMENCRYPT
        public override string URLKey => "v2/anti/antiLogin";
#else
        public override string URLKey => "login";
#endif

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public Login(Input input) : base(input)
        {
        }
    }


    public class UpdateUserAccount : BasePlatformAPI<UpdateUserAccount.Input, UpdateUserAccount.Output>
    {
        [Serializable]
        public class Input
        {
            public string passportId;
            public string password;
            public string userId;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "updateUserAccount";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public UpdateUserAccount(Input input) : base(input)
        {
        }
    }

    public class Password : BasePlatformAPI<Password.Input, Password.Output>
    {
        [Serializable]
        public class Input
        {
            public string passportId;
            public string password;
            public string newPassword;
            public int verifyCode;
            public string clientId;
            public string version;
            public string sign;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "password";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public Password(Input input) : base(input)
        {
        }
    }

    public class Bindphone : BasePlatformAPI<Bindphone.Input, Bindphone.Output>
    {
        [Serializable]
        public class Input
        {
            public string phone;
            public string verCode;
            public string passportId;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "bindphone";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public Bindphone(Input input) : base(input)
        {
        }
    }

    public class UnBindphone : BasePlatformAPI<UnBindphone.Input, UnBindphone.Output>
    {
        [Serializable]
        public class Input
        {
            public string phone;
            public string verCode;
            public string passportId;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "unbindphone";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public UnBindphone(Input input) : base(input)
        {
        }
    }

    public class BindIdcard : BasePlatformAPI<BindIdcard.Input, BindIdcard.Output>
    {
        [Serializable]
        public class Input
        {
            public string realName;
            public string cardValue;
            public string cardType;
            public string userId;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "certification";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public BindIdcard(Input input) : base(input)
        {
        }
    }

    public class GetVercode : BasePlatformAPI<GetVercode.Input, GetVercode.Output>
    {
        public enum EnumVercodeType : int
        {
            NULL = 0,
            BindTelephone = 1,
            UnbindTelephone = 2,
        }

        [Serializable]
        public class Input
        {
            public string phone;
            public int tmplType;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "getvercode";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public GetVercode(Input input) : base(input)
        {
        }
    }


    public class GetAlipayAuthInfo : BasePlatformAPI<GetAlipayAuthInfo.Input, GetAlipayAuthInfo.Output>
    {
        [Serializable]
        public class Input
        {

        }
        public class Output : BasePlatformOutput
        {
            public string interfaceName;
            public string authInfo;
        }

        public override string URLKey => "preauth/getAlipayAuthInfo";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public GetAlipayAuthInfo(Input input) : base(input)
        {
        }
    }


    public class RetrievePassword : BasePlatformAPI<RetrievePassword.Input, RetrievePassword.Output>
    {
        [Serializable]
        public class Input
        {
            public string passportId;
            public string email;
            public string phone;
            public string newPassword;
            public string verCode;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
        }

        public override string URLKey => "retrieve_pwd";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public RetrievePassword(Input input) : base(input)
        {
        }
    }

    public class Register : BasePlatformAPI<Register.Input, Register.Output>
    {
        [Serializable]
        public class Input
        {
            public string passportId;
            public string password;
            public string verifyCode;
            public int source;
            public string deviceName;
            public string mac;
        }

        public class Output : BasePlatformOutput
        {
            public string userId;
            public string interfaceName;
        }

        public override string URLKey => "register";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public Register(Input input) : base(input)
        {
        }
    }


    public class TouristsRegister : BasePlatformAPI<TouristsRegister.Input, TouristsRegister.Output>
    {
        public class Input
        {
            public int source;
            public string deviceName;
            public string mac;
        }

        public class Output : BasePlatformOutput
        {
            public string userId;
            public string interfaceName;
            public string passportId;
            public string password;
            public int newUser;
        }


        public override string URLKey => "touristsRegister";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public TouristsRegister(Input input) : base(input)
        {
        }
    }


    public static class TouristsRegisterExtension
    {
        /// <summary>
        /// 是否通过快速注册流程注册的临时账户
        /// </summary>
        /// <param name="accountName"></param>
        /// <returns></returns>
        public static bool IsTouristRegisterAccount(string accountName)
        {
            return accountName.StartsWith("GUEST_");
        }

        public static bool isTourists;
    }

    /// <summary>
    /// 游客绑定（游客转正， 针对第三方渠道，如果是官方渠道请直接修改账号密码）
    /// </summary>
    public class TouristsBindAccount : BasePlatformAPI<TouristsBindAccount.Input, TouristsBindAccount.Output>
    {
        public class Input
        {
            public string touristsUserId;
            public string bindChannel;
            public string bindPlatform;
            public int source;
            public string userId;
            public string userToken;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "touristsBindAccount";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public TouristsBindAccount(Input input) : base(input)
        {
        }
    }


    /// <summary>
    /// 设备激活（运营后台统计用）
    /// </summary>
    public class DeviceActive : BasePlatformAPI<DeviceActive.Input, DeviceActive.Output>
    {
        public class Input
        {
            public int sourceId;
            public string mac;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "device/active";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public DeviceActive(Input input) : base(input)
        {
        }
    }

    /// <summary>
    /// 查询防沉迷信息
    /// </summary>
    public class GetAntiInfo : BasePlatformAPI<GetAntiInfo.Input, GetAntiInfo.Output>
    {
        public class AntiInfo
        {
            /// <summary>
            /// 游客防沉迷信息
            /// </summary>
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public AntiTouristsInfo antiTouristsInfo;

            /// <summary>
            /// 未成年防沉迷信息
            /// </summary>
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public AntiUnderageInfo antiUnderageInfo;

            /// <summary>
            /// 支付防沉迷信息
            /// </summary>
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public AntiPayInfo antiPayInfo;
        }

        public class AntiTouristsInfo
        {
            public int touristsEnable; //是否开启游客防沉迷1开启，0关闭  int
            public int isTourists; //是否游客1是，0否  int
        }

        public class AntiUnderageInfo
        {
            public int underageEnable; //是否开启未成年防沉迷1开启，0关闭 int （针对的是整个项目 而不是这个玩家）
            public int isBindIdCard; //是否绑定身份证 int
            public string idCard; //身份证号 String
        }

        public class AntiPayInfo
        {
            public int payLock; //是否限制充值1是，0否 int
            public int canPay; //是否能够充值1是，0否 int
            public float paySum; //本月累计充值金额 BigDecimal
            public int payAgeFlag; //充值年龄段：1：小于8岁，2：8到16岁，3：16到18岁,4:18岁以上 int
            public float singlePay; //单次充值金额 BigDecimal
            public float limitPay; //每月累计充值上限 BigDecimal
        }

        public class Input
        {
            public string userId;
        }

        public class Output : BasePlatformOutput
        {
            public AntiInfo antiInfo;
            /// <summary>
            /// 实名认证结果(有身份和状态组成，所有判定有平台给，及调用identity和state)
            /// </summary>
            public int fcmStatus;
            /// <summary>
            /// 身份(0:成年 1:游客 2:未成年)
            /// </summary>
            //public int identity
            //{
            //    get
            //    {
            //        //if(int.TryParse(fcmStatus.Substring(0,1), out int num))
            //        //{
            //        //    return num;
            //        //}
            //        return fcmStatus;
            //    }
            //}
            /// <summary>
            /// 状态(0:认证成功 1:认证中 3:重填信息 4:未填写 5:重新登录(失败三次))
            /// </summary>
            public int state
            {
                get
                {
                    //if (int.TryParse(fcmStatus.Substring(1), out int num))
                    //{
                    //    return num;
                    //}
                    return fcmStatus;
                }
            }
        }

        public override string URLKey => "anti/getAntiInfo";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public GetAntiInfo(Input input) : base(input)
        {
        }
    }

    /// <summary>
    /// 防沉迷绑定身份证
    /// </summary>
    public class AntiBindIdCard : BasePlatformAPI<AntiBindIdCard.Input, AntiBindIdCard.Output>
    {
        public class Input
        {
            public string userId;
            public string idNum;
            public string name;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "fcm/authentication/check";    //"anti/bindIdCard";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public AntiBindIdCard(Input input) : base(input)
        {
        }
    }

    #endregion

    #region CustomService

    public class
        CustomServiceSubmitQuestion : BasePlatformAPI<CustomServiceSubmitQuestion.Input,
            CustomServiceSubmitQuestion.Output>
    {
        public CustomServiceSubmitQuestion(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string userName;
            public string serverIndex;
            public string quTitle;
            public string question;
            public string phoneType;
        }

        public class Output : BasePlatformOutput
        {
            public string interfaceName;
            public int userId;
        }

        public override string URLKey => "submit_question";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }

    public class
        CustomServiceGetWoinfos : BasePlatformAPI<CustomServiceGetWoinfos.Input, CustomServiceGetWoinfos.Output>
    {
        public CustomServiceGetWoinfos(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string serverIndex;
        }

        public class WoInfo
        {
            public long qu_time;
            public string woId;
            public bool looked;
            public long ans_time;
            public string quTitle;
            public string status;
        }

        public class Output : BasePlatformOutput
        {
            public WoInfo[] woInfos;
        }

        public override string URLKey => "get_woinfos";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }

    public class
        CustomServiceGetWoDetail : BasePlatformAPI<CustomServiceGetWoDetail.Input, CustomServiceGetWoDetail.Output>
    {
        public CustomServiceGetWoDetail(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string woId;
        }

        public class Detail
        {
            public long qu_time;
            public string qu;
            public Answer[] answer;
        }

        public class Answer
        {
            public string ans;
            public string ans_admin;
            public long ans_time;
        }

        public class Output : BasePlatformOutput
        {
            public string details;
            public bool followUp;
            public string qutitle;
        }

        public override string URLKey => "get_wo_detail";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }

    public class CustomServiceContinueQuestion : BasePlatformAPI<CustomServiceContinueQuestion.Input,
        CustomServiceContinueQuestion.Output>
    {
        public CustomServiceContinueQuestion(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string question;
            public string woId;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "continue_question";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }

    public class CustomServiceDelWoinfo : BasePlatformAPI<CustomServiceDelWoinfo.Input, CustomServiceDelWoinfo.Output>
    {
        public CustomServiceDelWoinfo(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string woId;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "del_woinfo";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }


    public class CustomServiceDelWoinfos : BasePlatformAPI<CustomServiceDelWoinfos.Input, CustomServiceDelWoinfos.Output>
    {
        public CustomServiceDelWoinfos(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public List<string> woIds;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "del_woinfos";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }

    public class CustomServiceRedPoint : BasePlatformAPI<CustomServiceRedPoint.Input, CustomServiceRedPoint.Output>
    {
        public CustomServiceRedPoint(Input input) : base(input)
        {
        }

        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string serverIndex;
        }

        public class Output : BasePlatformOutput
        {
            public bool flag;
            public int count;
        }

        public override string URLKey => "get_redpointflag";
        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;
    }


    public class SubmitQuestion : BasePlatformAPI<SubmitQuestion.Input, SubmitQuestion.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string userToken;
            public string userName;
            public int serverIndex;
            public string quTitle;
            public string question;
            public string phoneType;
        }

        public class Output : BasePlatformOutput
        {
            public string userId;
        }

        public override string URLKey => "submit_question";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ServiceCenterServerIp;

        public SubmitQuestion(Input input) : base(input)
        {
        }
    }

    #endregion

    #region PayService

    public class CreatePayOrder : BasePlatformAPI<CreatePayOrder.Input, CreatePayOrder.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string productUid;
            public string payType;
            public int serverIndex;
            public int source;
            public string deviceName;
            public int payPrice;
        }

        public class Output : BasePlatformOutput
        {
            public string order_uid;
        }

        public override string URLKey => "pay/createPayOrder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public CreatePayOrder(Input input) : base(input)
        {
        }
    }

    //支付宝预下单(H5、APP)
    public class aliPayUnifiedorder : BasePlatformAPI<aliPayUnifiedorder.Input, aliPayUnifiedorder.Output>
    {
        [Serializable]
        public class Input
        {
            public string orderUid;
            public string returnUrl;
            public string trade_type;
        }

        public class Output : BasePlatformOutput
        {
            public string unifiedData;
        }

        public override string URLKey => "pay/aliUnifiedorder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public aliPayUnifiedorder(Input input) : base(input)
        {
        }
    }

    //微信预下单(H5、APP)
    public class WeChatUnifiedorder : BasePlatformAPI<WeChatUnifiedorder.Input, WeChatUnifiedorder.Output>
    {
        [Serializable]
        public class Input
        {
            public string orderUid;
            public string trade_type;
        }

        public class Output : BasePlatformOutput
        {
            public string unifiedData;
        }

        public override string URLKey => "pay/wechatUnifiedorder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public WeChatUnifiedorder(Input input) : base(input)
        {
        }
    }

    /// 应用宝预下单
    public class YsdkUnifiedorder : BasePlatformAPI<YsdkUnifiedorder.Input, YsdkUnifiedorder.Output>
    {
        [Serializable]
        public class Input
        {
            public string openId;
            public string openKey;
            public string payType;
            public string pf;
            public string pfkey;
            public string zoneid;
            public string goodsurl;
            public string orderUid;
        }

        public class Output : BasePlatformOutput
        {
            public string url_params;
        }

        public override string URLKey => "pay/ysdkUnifiedorder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public YsdkUnifiedorder(Input input) : base(input)
        {
        }
    }


    public class ReportPayOrder : BasePlatformAPI<ReportPayOrder.Input, ReportPayOrder.Output>
    {
        [Serializable]
        public class Input
        {
            public string order_uid;
            public string payType;
            public string receipt_data;
            public string purchaseData;
            public string signture;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "pay/reportPayOrder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public ReportPayOrder(Input input) : base(input)
        {
        }
    }


    public class SimulateOrder : BasePlatformAPI<SimulateOrder.Input, SimulateOrder.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string productUid;
            public string payType;
            public int serverIndex;
            public int source;
            public string deviceName;
            public float payPrice;
        }

        public class Output : BasePlatformOutput
        {
            public string order_uid;
        }

        public override string URLKey => "pay/simulateOrder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public SimulateOrder(Input input) : base(input)
        {
        }
    }

    //哔哩哔哩支付参数签名
    public class BilibiliSignOrder : BasePlatformAPI<BilibiliSignOrder.Input, BilibiliSignOrder.Output>
    {
        [Serializable]
        public class Input
        {
            /// <summary>
            ///  商户订单号
            /// </summary>
            public string out_trade_no;
            /// <summary>
            ///  bilibili平台用户昵称
            /// </summary>
            public string username;
            /// <summary>
            /// 用户游戏内角色名，长度不超过64
            /// </summary>
            public string role;
            /// <summary>
            ///  bilibili分配的区服id
            /// </summary>
            public string serverId;
        }
        public class BilibiliPayParameter
        {
            public string uid;
            public string username;
            public string role;
            public string serverId;
            /// <summary>
            /// 本次交易金额
            /// </summary>
            public int total_fee;
            /// <summary>
            /// 游戏内货币，即本次交易购买的游戏内货币
            /// </summary>
            public int game_money;
            /// <summary>
            /// 商户订单号
            /// </summary>
            public string out_trade_no;
            /// <summary>
            /// 商品名称
            /// </summary>
            public string subject;
            /// <summary>
            /// 商品简单描述
            /// </summary>
            public string body;
            /// <summary>
            /// 支付接口的额外参数
            /// </summary>
            public string extension_info;
            /// <summary>
            /// 异步通知地址
            /// </summary>
            public string notify_url;
            /// <summary>
            /// 订单参数签名
            /// </summary>
            public string order_sign;
        }
        public class Output : BasePlatformOutput
        {
            public BilibiliPayParameter unifiedData;
        }

        public override string URLKey => "pay/bilibiliUnifiedorder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public BilibiliSignOrder(Input input) : base(input)
        {
        }
    }

    //黑鲨支付签名
    public class HeishaSignOrder : BasePlatformAPI<HeishaSignOrder.Input, HeishaSignOrder.Output>
    {
        [Serializable]
        public class Input
        {
            /// <summary>
            ///  商户订单号
            /// </summary>
            public string orderUuid;
            /// <summary>
            /// 用户ID
            /// </summary>
            public string userId;
        }

        public class Output : BasePlatformOutput
        {
            public string app_id;//游戏 ID
            public string product_code;//CP 游戏道具 ID
            public string product_body;//游戏道具名称
            public string product_detail;//游戏道具说明
            public string total_amount;//总金额，单位分
            public string out_trade_no;//CP 订单 ID
            public string notify_url;//支付回调URL
            public string uid;//黑鲨游戏账户用户 ID
            public string time_start;//订单创建时间
            public string time_expire;//订单超时时间
            public string sign;//参数签名
            public int buyNum;//道具购买的数量
        }

        public override string URLKey => "pay/blacksharkSign";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public HeishaSignOrder(Input input) : base(input)
        {
        }
    }    
    
    public class AligamesGameSign : BasePlatformAPI<AligamesGameSign.Input, AligamesGameSign.Output>
    {
        [Serializable]
        public class Input
        {
            /// <summary>
            ///  平台订单编号
            /// </summary>
            public string orderUid;
        }

        public class Output : BasePlatformOutput
        {
            /// <summary>
            /// 金额
            /// </summary>
            public string amount;
            /// <summary>
            /// 九游账号id
            /// </summary>
            public string accountId;
            /// <summary>
            /// 平台订单号
            /// </summary>
            public string cpOrderId;
            /// <summary>
            /// 签名类型 固定值：md5
            /// </summary>
            public string signType;
            /// <summary>
            /// 签名 (amount,accountId,cpOrderId字段顺序MD5加密)
            /// </summary>
            public string sign;
        }

        public override string URLKey => "pay/get9gameSign";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public AligamesGameSign(Input input) : base(input)
        {

        }
    }

    public class HuaweiReportPayOrder : BasePlatformAPI<HuaweiReportPayOrder.Input, HuaweiReportPayOrder.Output>
    {
        [Serializable]
        public class Input
        {
            public string order_uid;
            public string payType;
            public string inAppPurchaseData;
            public string inAppDataSignature;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "pay/reportPayOrder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public HuaweiReportPayOrder(Input input) : base(input)
        {
        }
    }

    /// <summary>
    /// Vivo支付加签
    /// </summary>
    public class VivoSignOrder : BasePlatformAPI<VivoSignOrder.Input,VivoSignOrder.Output>
    {
        [Serializable]
        public class Input
        {
            public string orderUuid;
        }

        public class Output : BasePlatformOutput
        {
            public string appId;
            /// <summary>
            /// 平台生成的订单号
            /// </summary>
            public string cpOrderNumber;
            public string productName;
            public string productDesc;
            public string orderAmount;
            public string notifyUrl;
            public string signature;
            public string signMethod;
        }

        public override string URLKey => "pay/vivoSign";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public VivoSignOrder(Input input) : base(input)
        {
        }
        
    }

    /// <summary>
    /// Vivo补单
    /// </summary>
    public class VivoResendOrder : BasePlatformAPI<VivoResendOrder.Input, VivoResendOrder.OutPut>
    {
        [Serializable]
        public class Input
        {
            public string orderNo;
        }

        public class OutPut : BasePlatformOutput
        {

        }

        public override string URLKey => "pay/vivoResendOrder";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public VivoResendOrder(Input input) : base(input)
        {
        }
        
    }

    /// <summary>
    /// Oppo获取支付参数
    /// </summary>
    public class OppoSignOrder : BasePlatformAPI<OppoSignOrder.Input, OppoSignOrder.OutPut>
    {

        [Serializable]
        public class Input
        {
            public string orderUuid;
        }

        public class OutPut : BasePlatformOutput
        {
            public string notifyUrl;
            public int amount;
            public string productName;
            public string productDesc;
        }

        public override string URLKey => "pay/oppoNotifyUrl";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.PayServerInfo;

        public OppoSignOrder(Input input) : base(input)
        {
        }
    }


    #endregion


    #region appsFlyer
    public class AppsflyerRegister : BasePlatformAPI<AppsflyerRegister.Input, AppsflyerRegister.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string appsflyerId;
            public string idfa;
            public string advertisingId;
            public string registrationMethod;
            public string os;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "report/register";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AppsFlyerReportServerIp;

        public AppsflyerRegister(Input input) : base(input)
        {
        }
    }

    public class AppsflyerinfoAddOrUpdate : BasePlatformAPI<AppsflyerinfoAddOrUpdate.Input, AppsflyerinfoAddOrUpdate.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string appsflyerId;
            public string idfa;
            public string advertisingId;
            public string os;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "report/infoAddOrUpdate";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AppsFlyerReportServerIp;

        public AppsflyerinfoAddOrUpdate(Input input) : base(input)
        {
        }
    }



    public class ReportActivate : BasePlatformAPI<ReportActivate.Input, ReportActivate.Output>
    {
        [Serializable]
        public class Input
        {
            public string imei;
            public string oaid;
            public string idfa;
            public string android_id;
            public string model;
            public string adType;
            public string userAgent;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "report/activate";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ChinaReportServerIp;

        public ReportActivate(Input input) : base(input)
        {
        }
    }

    public class ReportRegister : BasePlatformAPI<ReportRegister.Input, ReportRegister.Output>
    {
        [Serializable]
        public class Input
        {
            public string imei;
            public string oaid;
            public string idfa;
            public string android_id;
            public string model;
            public string adType;
            public string userAgent;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "report/register";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ChinaReportServerIp;

        public ReportRegister(Input input) : base(input)
        {
        }
    }

    public class DeviceInfoAddOrUpdate : BasePlatformAPI<DeviceInfoAddOrUpdate.Input, DeviceInfoAddOrUpdate.Output>
    {
        [Serializable]
        public class Input
        {
            public string imei;
            public string oaid;
            public string idfa;
            public string android_id;
            public string model;
            public string adType;
            public string userId;
            public string userAgent;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "device/infoAddOrUpdate";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ChinaReportServerIp;

        public DeviceInfoAddOrUpdate(Input input) : base(input)
        {
        }
    }

    public class ReportTwokeep : BasePlatformAPI<ReportTwokeep.Input, ReportTwokeep.Output>
    {
        [Serializable]
        public class Input
        {
            public string imei;
            public string oaid;
            public string idfa;
            public string android_id;
            public string model;
            public string adType;
            public string userAgent;
        }

        public class Output : BasePlatformOutput
        {

        }

        public override string URLKey => "report/twokeep";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.ChinaReportServerIp;

        public ReportTwokeep(Input input) : base(input)
        {
        }
    }

    #endregion

    #region 创角流程
    public class NewUserReport : BasePlatformAPI<NewUserReport.Input, NewUserReport.Output>
    {
        public class Input
        {
            public int sourceId;
            public string mac;
            public string deviceModel;
            public string deviceUniqueIdentifier;
            public string clientVersion;
            public string clientVersionType;
            public string step;
            public long consumeTime;
            public string osVersion;
            public string serverIndex;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "loginprocess/report";    //"anti/bindIdCard";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;


        public NewUserReport(Input input) : base(input)
        {

        }
    }
    #endregion
}