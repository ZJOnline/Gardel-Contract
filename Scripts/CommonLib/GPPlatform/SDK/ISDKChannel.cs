using System;
using System.Threading.Tasks;

namespace GPPlatform
{
    public interface ISDKChannel
    {
        ChannelType Channel { get; }
        bool IsGuestAccount { get; }
        void PreCall();
        Task<Tuple<bool, string>> Init();
        Task<AccountInfo> Login();
        Task<bool> Pay(int RmbNum, string mark, string productName);
        Task<bool> Pay(params string[] paramList);
        Task<bool> Logout();
        void DoGuestBind();
        void DoQuite();
        void Update();
        void BindDevice(string userId,int serverIndex=-1);
        void OnInitCallback(string ret);
        void OnLoginCallback(string ret);
        void OnLogoutCallback(string ret);
        void OnPayCallback(string ret);
        void SubmitSDKData(CommonSDKSubmitData data);
        void NotifyZone(NotifyZoneInfo data);
        void SetServerID(string serverId);
        void CreateRole(CommonSDKSubmitData data);
    }
}