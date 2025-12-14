using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ChoosePayWayView", EnumUIType.Window)]
    public partial class ChoosePayWayView : UIViewModelBase
    {
        private HyzHandler hyzHandler;
        protected override void OnAwake()
        {
             hyzHandler = GameDocument.Instance.LoginManager.baseChannelHandler as HyzHandler;
            //Btn_Close.onClick.Add(()=>{ GameDocument.Instance.RechargeManager.PayWay = 0;Hide(); });
            alipayGame_ButtonEx.onClick.Add(()=> { hyzHandler.PayWay = 1; Hide(); });
            wechatGame_ButtonEx.onClick.Add(() => { hyzHandler.PayWay = 2; Hide(); });
        }

        protected override void OnClickMask()
        {
            hyzHandler.PayWay= 0;
            Hide();
        }
    }
}
