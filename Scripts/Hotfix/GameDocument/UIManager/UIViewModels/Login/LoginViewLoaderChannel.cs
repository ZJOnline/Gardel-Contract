using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    public class LoginViewLoaderChannel : UIControllerBase
    {

        private UIControllerBase btnController;
        public void Load()
        {
            if (Defines.channelType == GameClass.ChannelType.Hyz&& btnController == null)
            {
#if HyzPhoneAccount
                btnController = CreateChildController<HyzChannelController>(AssetList.HyzChannelController, gameObject.transform);
#endif
            }
            else if (Defines.channelType == GameClass.ChannelType.Ys && btnController == null)
            {
                btnController = CreateChildController<YsChannelController>(AssetList.YsChannelController, gameObject.transform);
            }
            else if (Defines.channelType == GameClass.ChannelType.Firebase && btnController == null)
            {
                btnController = CreateChildController<FirebaseChannelController>(AssetList.FirebaseChannelController, gameObject.transform);
            }
            else if (Defines.channelType == GameClass.ChannelType.Huawei && btnController == null)
            {
                btnController = CreateChildController<HuaweiChannelController>(AssetList.HuaweiChannelController, gameObject.transform);
            }
            else if (Defines.channelType == GameClass.ChannelType.Xiaomi && btnController == null)
            {
                btnController = CreateChildController<XiaomiChannelController>(AssetList.XiaomiChannelController, gameObject.transform);
            }
            else if (Defines.channelType == GameClass.ChannelType.Heisha && btnController == null)
            {
                btnController = CreateChildController<HeishaChannelController>(AssetList.HeishaChannelController, gameObject.transform);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
    }
}
