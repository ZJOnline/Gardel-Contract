using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class NewbieTaskNpcUnit : MistClientUnit
    {
        public event Action OnTaskStateChange;
        private bool _canShowDynamicBtn;

        public NewbieTaskNpcUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            EventManager.Regist(EventId.OnMistNewBieTaskStateChanged, RefreshTaskState);
            RefreshTaskState();
            base.Reactive(meta);
        }

        public override void Dismiss()
        {
            EventManager.UnRegist(EventId.OnMistNewBieTaskStateChanged, RefreshTaskState);
            OnTaskStateChange = null;
            base.Dismiss();
        }


        private void RefreshTaskState()
        {
            _canShowDynamicBtn = MistBattleEnvironment.Instance.CanShowNbNpcDynamicBtn();
            RefreshShowDynamicBtn();
            OnTaskStateChange?.Invoke();
        }

        public override bool IsShowDynamicBtn => base.IsShowDynamicBtn && _canShowDynamicBtn;
    }
}