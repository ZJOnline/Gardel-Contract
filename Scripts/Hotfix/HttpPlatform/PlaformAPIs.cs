using System;
using System.Collections.Generic;
using GPPlatform;
using Newtonsoft.Json;

namespace ETHotfix.HttpPlatform
{
    #region Login Server

    public class ReportServer : BasePlatformAPI<ReportServer.Input, ReportServer.Output>
    {
        [Serializable]
        public class Input
        {
            public string userId;
            public string deviceModel;
            public string deviceUniqueIdentifier;
            public int isWify;
            public string clientVersion;
            public string clientVersionType;
            public int sourceId;
            public long duration;
            public int serverIndex;
            public string operationName;
            public string osVersion;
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

        public override string URLKey => "action/report";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public ReportServer(Input input) : base(input)
        {
        }
    }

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

        //public override string URLKey => "login";
        public override string URLKey => "v2/anti/antiLogin";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public Login(Input input) : base(input)
        {
        }
    }

    #endregion


    public class ReportAnimation : BasePlatformAPI<ReportAnimation.Input, ReportAnimation.Output>
    {
        [Serializable]
        public class Input
        {
            public int sourceId;
            public string mac;
            public string uid;
            public string roleId;
            public string roleName;
            public string deviceModel;
            public string deviceUniqueIdentifier;
            public string clientVersion;
            public string clientVersionType;
            public string animation;
            public bool skip;
            public long watchTime;
            public string osVersion;
            public string serverIndex;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "animation/report";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public ReportAnimation(Input input) : base(input)
        {
        }
    }


    public class ReportDialogue : BasePlatformAPI<ReportDialogue.Input, ReportDialogue.Output>
    {
        [Serializable]
        public class Input
        {
            public int sourceId;
            public string mac;
            public string uid;
            public string roleId;
            public string roleName;
            public string deviceModel;
            public string deviceUniqueIdentifier;
            public string clientVersion;
            public string clientVersionType;
            public int plotType;
            public List<int> watchList;
            public List<int> skipList;
            public string osVersion;
            public string serverIndex;
        }

        public class Output : BasePlatformOutput
        {
        }

        public override string URLKey => "plot/report";

        public override PlatformServerInfo PlatformServer => PlatformAPISetting.AccountServerInfo;

        public ReportDialogue(Input input) : base(input)
        {
        }
    }
}