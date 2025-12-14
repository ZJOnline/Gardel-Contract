using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using System.Threading.Tasks;
using System;

namespace ETHotfix
{
    public abstract class BaseChannelHandler
    {
        public virtual UserLoginApproach curApproach { private set; get; }

        public virtual bool isSingleLogin => true;

        protected virtual bool isWaitUseChooser => false;

        private BaseChannel _baseChannel;
        public static BaseChannelHandler GetChannelHandler()
        {
            BaseChannelHandler baseUser = null;
            var baseChannel = SDKManager.SDKChannel as BaseChannel;
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Ali:
                    baseUser = new AligamesHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Firebase:
                    baseUser = new FirebaseHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Hyz:
                    baseUser = new HyzHandler(baseChannel);
                    break;
                case GameClass.ChannelType.M4399:
                    baseUser = new M4399Handler(baseChannel);
                    break;
                case GameClass.ChannelType.Bilibili:
                    baseUser = new BilibiliHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Ys:
                    baseUser = new TencentyybHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Downjoy:
                    baseUser = new DownjoyHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Huawei:
                    baseUser = new HuaweiHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Xiaomi:
                    baseUser = new XiaomiHandler(baseChannel);
                    break;        
                case GameClass.ChannelType.Heisha:
                    baseUser = new HeishaHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Oppo:
                    baseUser = new OppoHandler(baseChannel);
                    break;
                case GameClass.ChannelType.Vivo:
                    baseUser = new VivoHandler(baseChannel);
                    break;
                default:
                    break;
            }
            return baseUser;
        }

        public BaseChannelHandler(BaseChannel baseChannel)
        {
            curApproach = UserLoginApproach.None;
            _baseChannel = baseChannel;
            baseChannel.WaitUserChoose = WaitUserChoose;
        }


        private async Task<UserLoginApproach> WaitUserChoose()
        {
            if (isWaitUseChooser)
            {
                curApproach = UserLoginApproach.None;
                await Awaiters.Until(() => curApproach != UserLoginApproach.None);
            }
            return curApproach;
        }
        public virtual void UserChoose(UserLoginApproach iCurApproach)
        {
            curApproach = iCurApproach;
        }

        public abstract void Pay(int productId);
    }
}
