using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class DoWeChatUserApproach : BaseUserApproach
    {
        public async override Task<AccountInfo> Login()
        {
            _BaseChannel.OnLoginCallback("-1");
#if UNITY_ANDROID && !UNITY_EDITOR
            StaticCallJavaClass = "com.hyz.wechatlib.UnitybridgeAndroidWeChat";
            var ret = await _Init(() =>
             {
                 StaticCall("U2A_RegistAppIDtoWX",
                       "wxc5adb2a1980e9b42", SDKManager.GameObjectName);
             });
            if (ret.Item1)
            {
                var loginRet = await _Login(() =>
                  {
                      StaticCall("U2A_Login", "snsapi_userinfo", "g06_wx_Login");
                  });
                if (loginRet.Item1)
                {
                    var tokenAndUid = loginRet.Item2.Split('@');
                    if (tokenAndUid.Length == 2)
                    {
                        return new AccountInfo() //
                        {
                            //UserId = tokenAndUid[0],//openId
                            UserId = string.Empty,
                            Token = tokenAndUid[1],//Code
                        };
                    }

                }
            }
#endif
            return null;
        }
    }
}

