using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("WishConfirmView", EnumUIType.Window)]
    public partial class WishConfirmView : UIViewModelBase
    {
        private bool m_clickedCancel;
        private bool m_clickedOk;

        public static async ETTask<bool> ConfirmWish(RewardView reward, RewardView remedyPrice = null)
        {
            return await GameDocument.Instance.UIManager.ShowUI<WishConfirmView>().confirmWish(reward, remedyPrice);
        }

        protected override void OnAwake()
        {
            OkBtn_ButtonEx.onClick.Add(() =>
            {
                m_clickedOk = true;
                Hide();
            });

            CancelBtn_ButtonEx.onClick.Add(() =>
            {
                m_clickedCancel = true;
                Hide();
            });

            CloseBtn.onClick.Add(() =>
            {
                m_clickedCancel = true;
                Hide();
            });
        }

        private async ETTask<bool> confirmWish(RewardView reward, RewardView remedyPrice = null)
        {
            consumeBar_ConsumeBar.gameObject.SetActiveEx(remedyPrice != null);
            if (remedyPrice != null)
            {
                consumeBar_ConsumeBar.SetRewardView(remedyPrice);
            }
            m_clickedCancel = false; m_clickedOk = false;
            CommItem.SetData(reward);

            await Awaiters.Until(() => m_clickedCancel || m_clickedOk);

            if (m_clickedOk) return true;

            return false;
        }
    }
}
