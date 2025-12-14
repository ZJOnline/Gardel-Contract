using System;
using System.Threading.Tasks;

namespace GPPlatform 
{
    public interface ISDKUserApproach
    {
        Task<Tuple<bool, string>> Init();
        Task<AccountInfo> Login();
        Task<bool> Logout();
    }

}

