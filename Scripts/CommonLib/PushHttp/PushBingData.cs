

namespace PushSDK
{
    public class PushData
    {
        public string clientId;
        public string salt; //"huanyouzhe"
        public string data;
        public string channel;  //"Hyz"
        public string sign;
        public string version;  //"2.0.2"
        public string platform; //"Android"
    }

    //业务参数
    public class PushServiceData
    {
        public string userId;
        public string deviceToken;
        public int channel;
        public int serverIndex = -1;
    }
    //********************* Tag相关 ****************************
    public class PushServiceTagData : PushServiceData
    {
        public string id;
        public string tag;
    }
    //public class PushServiceQueryTagData : PushServiceTagData
    //{
    //    public int pageSize;
    //    public int currentPage;
    //    public string beginTime;
    //    public string endTime;
    //}

    //********************* 设备号相关 ****************************
    //public class PushServiceDeviceData : PushServiceData
    //{
    //    public string deviceToken;
    //}
    //public class PushServiceQueryDeviceData : PushServiceDeviceData
    //{
    //    public string id;
    //    public int pageSize;
    //    public int currentPage;
    //    public string beginTime;
    //    public string endTime;
    //}
    //********************* 通知相关 ****************************
    public class PushServiceNotificationData : PushServiceData
    {
        public string title;
        public string body;
        public string multimedia;
        public string targetType;
        public string targetValue;
        public int sourceType;
        public int pushType;
    }
}
