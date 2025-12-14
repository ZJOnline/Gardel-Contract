using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("CompareFightErrorView", EnumUIType.Window)]
    public partial class CompareFightErrorView : UIViewModelBase
    {
        Action actionquit;

        protected override void OnAwake()
        {
            EnterBtnBack_ButtonEx.onClick.Add(OnBackRoom);
            EnterBtnClose_ButtonEx.onClick.Add(OnCloseRoom);
            EnterBtnCancel_ButtonEx.onClick.AddListener(Hide);
        }

        protected override void OnShow()
        {
        }

        public void SetQuitAction(Action action)
        {
            actionquit = action;
        }

        private void OnBackRoom()
        {
            GameDocument.Instance.CompareFightManager.JumpToRoom();
            Hide();
        }

        private async void OnCloseRoom()
        {
            if (GameDocument.Instance.CompareFightManager.SelfRoomOwner)
            {
                _ = await GameDocument.Instance.CompareFightManager.Send_CS_CrossArenaPvpClose(GameDocument.Instance.CompareFightManager.SelfRoom.Id);
            }
            Hide();
            actionquit?.Invoke();
        }
    }
}
