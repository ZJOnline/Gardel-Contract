using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class DoAliPayUserApproach : BaseUserApproach
    {
        public async override Task<AccountInfo> Login()
        {
            _BaseChannel.OnLoginCallback("-1");
            var result = await PlatformInterface.GetAlipayAuthInfo();
            if (result.IsSuccess())
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                StaticCallJavaClass = "com.hyz.alilib.UnitybridgeAndroid";
                var ret = await _Init(() =>
                 {
                     StaticCall("initSDK",
                           SDKManager.GameObjectName);
                 });
                if (ret.Item1)
                {
                    var loginRet = await _Login(() =>
                      {
                          StaticCall("U2A_AppLoginUsingZFB", result.authInfo, true);
                      });
                    if (loginRet.Item1)
                    {
                        var tokenAndUid = loginRet.Item2.Split('@');
                        if (tokenAndUid.Length == 2)
                        {
                            return new AccountInfo() //
                            {
                                UserId = tokenAndUid[0],//getUserId
                                Token = tokenAndUid[1],//AuthCode
                            };
                        }

                    }
                }
#endif
            }
            return null;
        }
    }

}
