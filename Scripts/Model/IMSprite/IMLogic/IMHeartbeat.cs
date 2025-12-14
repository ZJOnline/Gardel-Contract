
namespace IMModel
{
    public class IMHeartbeat
    {
        private float duration = 30f;    //发送间隔时间
        private float timeout = 120f;  //心跳超时时间
        
        private bool isOvertime = false;   //是否超时
        private bool isBegin = false;   //是否开始心跳
        private bool isBeginOvertime = false;   //是否开始心跳超时计时
        private float lastHeartTime = 0f;    //上次发送心跳的时间
        private float heartOvertime = 0f;    //心跳的超时时间

        private float reconnection = 3f; //重连一次的时间 秒
        private float lastReconnection = 0f; //上次重连的时间

        private IMSession imSession;

        public IMHeartbeat(IMSession imSessionPar)
        {
            imSession = imSessionPar;
        }
        public void Close()
        {
            isBegin = false;
        }
        public void Begin(bool isOffLine = false)
        {
            isBegin = true;
            isBeginOvertime = false;
            isOvertime = isOffLine;
            lastHeartTime = IMSDK.SDKRealtime;
            lastReconnection = IMSDK.SDKRealtime;
        }
        public void Update()
        {
            if (!isBegin)
                return;

            if(isOvertime)
            {
                float deltaRecTime = IMSDK.SDKRealtime - lastReconnection;
                if (deltaRecTime > reconnection)//重连间隔
                {
                    lastReconnection = IMSDK.SDKRealtime;
                    imSession.Reconnection();
                }
                return;
            }

            float deltaTime = IMSDK.SDKRealtime - lastHeartTime;
            if (deltaTime > duration)//心跳间隔
            {
                SendHeart();
            }

            if(isBeginOvertime)
            {
                if (IMSDK.SDKRealtime > heartOvertime)//心跳超时
                {
                    isOvertime = true;
                    lastReconnection = IMSDK.SDKRealtime;
                }
            }
        }
        private void SendHeart()
        {
            ResetHearTime();
            HeartRequest msgData = new HeartRequest();
            msgData.Data = "ping";
            imSession.Send(msgData);
        }
        public void RecvHeart()
        {
            isBeginOvertime = false;
        }
        public void ResetHearTime()
        {
            lastHeartTime = IMSDK.SDKRealtime;
            if (!isBeginOvertime)
            {
                isBeginOvertime = true;
                heartOvertime = IMSDK.SDKRealtime + timeout;
            }
        }
    }
}
