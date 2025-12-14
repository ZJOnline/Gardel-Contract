using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;

namespace ETHotfix
{
    public class AlienRequestPage : UIControllerBase
    {
        [UIFieldInit("PetScrollList")]
        public LoopListView PetExchangeList;
        [UIFieldInit("desStr")]
        public Text DescribTxt;
        [UIFieldInit("remainTimeValue")]
        public Text TextValue;
        [UIFieldInit("ActivityDetailBtnControl")]
        public ActivityDetailBtnControl ActivityDetailBtnControl;

        private GPCommon.Timer timeRemainTimer;

        private AlienRequestActivity activity;

        public void SetInfo(AlienRequestActivity activity)
        {
            this.activity = activity;
            UpdateView();

        }

        private void UpdateView()
        {
            if (activity == null)
                return;
            ActivityDetailBtnControl.SetDetail(activity);
            DescribTxt.text = activity.ActivityDescrib;
            PetExchangeList.UpdateList<ActivityExchange, AlienRequestItem>(this, activity.RequestTask);
            UpdateTime();

            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
            timeRemainTimer = GPCommon.Timer.EndlessRepeat(1, UpdateTime);
        }

        private void UpdateTime()
        {
            if (activity != null)
                TextValue.text = activity.GetStateRelativeTimeSpan().GetACTEndCountDown();
        }

        protected override void OnHide()
        {
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
        }
    }
}
