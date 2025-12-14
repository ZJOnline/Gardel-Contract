using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("StoneRiftOneKeyView", EnumUIType.Window)]
    public partial class StoneRiftOneKeyView : UIViewModelBase
    {
        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        Action call;

        protected override void OnAwake()
        {
            ButtonSure_ButtonEx.onClick.Add(OnClick_Sure);
        }

        protected override void OnShow()
        {
        }

        public void Init(List<Reward> _list, Action _sureCall)
        {
            call = _sureCall;
            List<RewardView> list = new List<RewardView>();
            for (int i = 0; i < _list.Count; i++)
            {
                list.Add(new RewardView(_list[i]));
            }
            RewardParent_UIControlPool.UpdateList<RewardView, CommItem>(list);
        }

        private async void OnClick_Sure()
        {
            call?.Invoke();
            Hide();
        }
    }
}
