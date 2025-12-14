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
using DG.Tweening;

namespace ETHotfix
{
    public partial class AddImage : UIControllerBase
    {
        public static Action RestartAction;
        [UIFieldInit("addImage")]
        DOTweenAnimation tweenAnimation;

        private void OnRestartAction()
        {
            tweenAnimation.DORestart();
        }

        protected override void OnShow()
        {
            RestartAction += OnRestartAction;
            RestartAction?.Invoke();
        }

        protected override void OnHide()
        {
            RestartAction -= OnRestartAction;
            tweenAnimation.DOPause();
        }
        protected override void OnDispose()
        {
            base.OnDispose();
            tweenAnimation.DOKill();
        }

    }
}