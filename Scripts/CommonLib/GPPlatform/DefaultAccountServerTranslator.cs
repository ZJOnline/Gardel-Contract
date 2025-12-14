namespace GPPlatform
{
    public class DefaultAccountServerTranslator : IPlatformServerRetCodeTranslator
    {
        public string Translate(int retCode)
        {
            switch (retCode)
            {
                case 0:
                    return "成功";
                case 99:
                case 100:
                    return "服务器异常";
                case 101:
                    return "签名错误";
                case 102:
                    return "clientId不存在";
                case 103:
                    return "参数错误";

                case 200:
                    return "通行证格式错误";
                case 201:
                    return "通行证不存在";
                case 202:
                    return "密码错误";
                case 203:
                    return "密码强度过低";

                case 300:
                    return "无效的用户id";
                case 301:
                    return "登录凭证无效";
                case 302:
                    return "登录凭证过期";

                case 400:
                    return "账号锁定";
                case 401:
                    return "账号错误锁定1小时";
                case 402:
                    return "账号锁定24小时";

                case 500:
                    return "客户端id错误";
                case 501:
                    return "客户端安全key错误";

                case 601:
                    return "电话号码格式错误";
                case 602:
                    return "邮箱格式错误";
                case 603:
                    return "验证码错误";
                case 604:
                    return "验证码过期";
                case 605:
                    return "验证失败";
                case 606:
                    return "手机号已被绑定";
                case 607:
                    return "身份证号码错误";

                case 809:
                    return "帐号重复";
                default:
                    return "";
            }
        }
    }

}