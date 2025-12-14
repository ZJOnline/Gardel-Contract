using UnityEngine;
using UnityEngine.UI;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("CompareFightNoticView", EnumUIType.Window)]
    public partial class CompareFightNoticView : UIViewModelBase
    {

        Timer timer;
        protected override void OnAwake()
        {
            ReadyBtnBack_ButtonEx.onClick.AddListener(OnBackRoom);
            EnterBtnBack_ButtonEx.onClick.AddListener(OnBackRoom);
            EnterBtnCancel_ButtonEx.onClick.AddListener(OnCancel);
        }

        protected override void OnShow()
        {
            Mask.EnableRaycast = false;
            GameDocument.Instance.CompareFightManager.action_FightCancel += OnFightCancel;
        }

        public void ShowFightReady(int seconds)
        {
            Enter.SetActive(false);
            Ready.SetActive(true);
            CompareFightRoomView view = GameDocument.Instance.UIManager.GetUIViewModel<CompareFightRoomView>();
            if (view != null && view.UIState == EnumViewState.Shown)
            {
                ReadyBtnBack_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                ReadyBtnBack_ButtonEx.gameObject.SetActive(true);
            }
            timer?.TryKill();
            SetTimeSprite(seconds);
            timer = Timer.EndlessRepeat(1, () =>
            {
                seconds -= 1;
                if(seconds < 0)
                {
                    timer?.TryKill();
                    return;
                }
                SetTimeSprite(seconds);
            });
        }

        private void SetTimeSprite(int second)
        {
            var str = string.Format("{0:D2}", second);
            ImageTen.SetSprite("qc_shuzi_" + str[0]);
            ImageOne.SetSprite("qc_shuzi_" + str[1]);
        }

        public void SomeOneEnterRoom(string name)
        {
            Ready.SetActive(false);
            Enter.SetActive(true);
            timer?.TryKill();
            EnterText.text = string.Format(GameDocument.Instance.StrLib[100010043], name);
        }

        protected override void OnHide()
        {
            timer?.TryKill();
            GameDocument.Instance.CompareFightManager.action_FightCancel -= OnFightCancel;
        }

        private void OnBackRoom()
        {
            CompareFightView v1 = GameDocument.Instance.UIManager.GetUIViewModel<CompareFightView>();
            if (v1 != null && v1.UIState != EnumViewState.Shown)
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightView>();
            }
            CompareFightRoomView v2 = GameDocument.Instance.UIManager.GetUIViewModel<CompareFightRoomView>();
            if (v2 != null && v2.UIState != EnumViewState.Shown)
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
            }
            Hide();
        }

        private void OnCancel()
        {
            Hide();
        }

        private void OnFightCancel()
        {
            if (Ready.activeInHierarchy)
            {
                //战斗取消，隐藏界面
                Hide();
            }
        }
    }
}
