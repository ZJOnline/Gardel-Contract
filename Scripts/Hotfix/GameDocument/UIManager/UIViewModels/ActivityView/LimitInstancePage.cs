using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class LimitInstancePage : UIControllerBase
    {
        [UIFieldInit("FocusEffect")]
        public GameObject FocusEffect;
        [UIFieldInit("DetailBtn_EnemyIntrusion")]
        public ActivityDetailBtnControl DetailBtn_EnemyIntrusion;

        public GPCommon.Timer FocusEffectTimer { get; private set; }

        protected override void OnShow()
        {
            FocusEffectTimer.TryKill();
            FocusEffectTimer = null;
            UpdateFocusEffect();
            FocusEffectTimer = GPCommon.Timer.EndlessRepeat(1, UpdateFocusEffect);

            DetailBtn_EnemyIntrusion.SetDetail(GameDocument.Instance.ActivityManager.EnemyIntrusionActivity);
        }

        private void UpdateFocusEffect()
        {
            FocusEffect.SetActive(GameDocument.Instance.ActivityManager.TimeLimitActivity.EnableEffect);
        }

        protected override void OnHide()
        {
            FocusEffectTimer.TryKill();
            FocusEffectTimer = null;
        }
    }
}