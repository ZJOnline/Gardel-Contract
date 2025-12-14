using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform 
{
    public class DoSignInWithAppleUserApproach : BaseUserApproach
    {
        private bool _signInWithAppleComplete;
        private UserInfo appleUserInfo;
        private string error;
        private HyzChannel channel;
        public async override Task<AccountInfo> Login()
        {
             channel = _BaseChannel as HyzChannel;
            if (channel.signInWithApple == null)
            {
                channel.signInWithApple = new SignInWithApple();
            }
            Debug.Log("DoSignInWithApple");
            channel.signInWithApple.Login(SignInWithAppleComplet);
            _signInWithAppleComplete = false;
            //while (!_signInWithAppleComplete)
            //{
            //    await Awaiters.NextFrame;
            //}
            await Awaiters.Until(() => _signInWithAppleComplete);
            Debug.Log("DoSignInWithApple Complete");
            if (string.IsNullOrEmpty(error))
            {
                return new AccountInfo() { Token = $"{appleUserInfo.userId},{appleUserInfo.authorizationCode},{appleUserInfo.idToken}" };
            }
            return null;
        }
        void SignInWithAppleComplet(SignInWithApple.CallbackArgs args)
        {
            _signInWithAppleComplete = true;
            error = args.error;
            Debug.Log(args.error);
            if (string.IsNullOrEmpty(args.error))
            {
                appleUserInfo = args.userInfo;
            }
        }
        public  void Update()
        {
            if (channel.signInWithApple != null)
            {
                channel.signInWithApple.Update();
            }
        }
    }
}

