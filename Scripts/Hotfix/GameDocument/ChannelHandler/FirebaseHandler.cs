using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using System.Threading.Tasks;

namespace ETHotfix
{
    public class FirebaseHandler : BaseChannelHandler
    {
        protected override bool isWaitUseChooser => true;

        private FirebaseChannel firebaseChannel;
        public FirebaseHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            firebaseChannel = baseChannel as FirebaseChannel;
            firebaseChannel.NeedGameCenterAction = NeedGameCenter;
            firebaseChannel.HyzBindGues = HyzBindGues;
            firebaseChannel.OutAction = ShowTips;
        }
        public override void Pay(int productId)
        {
           GameDocument.Instance.RechargeManager.UnityIapById(productId);
        }

        private void ShowTips(Login.Output output)
        {
            if (output.RetCode > 0)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], output.RetDesc, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {

                });
            }
        }
        private void NeedGameCenter()
        {
            TipsView.ShowTipsView("ÐèÒªÏÈµÇÂ¼GameCenter");
        }
        private async Task<int> HyzBindGues()
        {
            //var view = GameDocument.Instance.UIManager.ShowUI<HyzAccountView>();
            // await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
            return LoginManager.HyzAccountOperating;
        }

    }
}
