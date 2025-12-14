using GPCommon;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform 
{
    public class DoHyzGuestApproach : BaseUserApproach
    {
        public async override Task<AccountInfo> Login()
        {
            var HyzChannel = _BaseChannel as HyzChannel;
            var userInput = await HyzChannel.StartHyzGuestLogin();

            if (userInput != null && !userInput.Account.IsNullOrEmpty() && !userInput.Pass.IsNullOrEmpty())
            {
                var accountInfo = new AccountInfo
                {
                    Account = userInput.Account,
                    PassWord = userInput.Pass,
                };
                var result = await PlatformInterface.Login(accountInfo.Account, accountInfo.PassWord, null, null, null);
                HyzChannel.ShowHyzLoginTip(result);
                if (result.IsSuccess())
                {
                    accountInfo.UserId = result.userId;
                    accountInfo.Token = result.token;
                    accountInfo.Telephone = result.phone;
                    accountInfo.BindIDNumber = result.idCard;
                    accountInfo.RealName = result.realName;
                    accountInfo.Certification = result.certification;
                    return accountInfo;
                }
            }
            return null;
        }
    }


}
