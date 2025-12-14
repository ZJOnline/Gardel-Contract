namespace GPPlatform
{
    public class DefaultLoginServerTranslator : IPlatformServerRetCodeTranslator
    {
        public string Translate(int retCode)
        {
            switch (retCode)
            {
                case 0:
                    return "成功";

                case 100:
                    return "服务器维护";
                case 101:
                    return "客户端未授权";
                case 102:
                    return "签名错误";
                case 103:
                    return "版本号错误";
                case 104:
                    return "无效的用户Id";
                case 105:
                    return "服务器列表为空";
                case 106:
                    return "登录凭证失效";
                case 107:
                    return "登录凭证过期";
                case 108:
                    return "激活码失效";
                case 109:
                    return "激活码已被使用";
                case 110:
                    return "激活码错误";
                case 111:
                    return "对不起，该账户已被锁定";

                case 112:
                    return "未添加大区数据";

                case 113:
                    return "已激活同类礼包激活码（礼包不可重复领取）";

                case 200:
                    return "通行证格式错误";
                case 201:
                    return "通行证不存在";
                case 202:
                    return "对不起，密码错误,您还有{0}次机会";
                case 203:
                    return "密码强度过低";
                case 204:
                    return "账号锁定5五分钟";
                case 205:
                    return "账号锁定1小时";
                case 400:
                    return "账号已被锁定，请于{0}后重试";
                case 600:
                    return "邮箱重复";
                case 601:
                    return "电话号码格式错误";
                case 602:
                    return "邮箱格式错误";
                case 603:
                    return "验证码无效";
                case 604:
                    return "验证码过期";
                case 605:
                    return "验证码验证失败";
                case 606:
                    return "手机号已被占用";
                case 607:
                    return "身份证号格式错误";
                case 608:
                    return "身份证号已被绑定";
                case 609:
                    return "该电话号码未绑定账号";
                case 610:
                    return "该邮箱绑定未账号";
                case 611:
                    return "账号格式错误";
                case 612:
                    return "验证码获取失败";
                case 613:
                    return "身份认证失败";
                case 614:
                    return "已绑定手机号，请联系客服";
                case 615:
                    return "已绑定qq号,请联系客服";

                case 802:
                    return "该账号已使用过同类激活码";
                case 805:
                    return "未检测到激活码";
                case 806:
                    return "提交失败，请稍后重试";
                case 807:
                    return "删除信息失败";
                case 808:
                    return "获取问题详情失败";
                case 809:
                    return "账号重复";
                case 810:
                    return "身份证号未绑定";

                case 90:
                    return "网络链接错误，请稍后重试";

                case 98:
                    return "参数错误";

                case 99:
                    return "平台服务器异常";

                default:
                    return "";
            }
        }
    }

}