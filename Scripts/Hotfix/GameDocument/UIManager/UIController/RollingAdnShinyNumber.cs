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
    public partial class RollingAdnShinyNumber : UIControllerBase
    {
        public float duration = 1f;
        [UIFieldInit("RollingAdnShinyNumber")]
        Text numberText;
        [UIFieldInit("RollingAdnShinyNumber")]
        Coffee.UIExtensions.UIShiny shiny;
        [UISerializable]
        public bool isPlaySound = true;
        [UISerializable]
        public bool isPlayShiny = true;
        private string insId;
        long lastValue = -1;
        long value = 0;
        public bool IsPlayRoll = true;
        Tweener to;
        public void SetNumber(long newValue, string insId = null)
        {
            if (IsPlayRoll && (insId == this.insId) && (lastValue >= 0))
            {
                Rolling(newValue);
            }
            else
            {
                if (to != null)
                {
                    to.Complete();
                }
                lastValue = newValue;
                numberText.text = lastValue.ToKMString();
                if (shiny != null)
                    shiny.Stop();
            }
            this.insId = insId;
        }
        private void Rolling(long newValue)
        {
            numberText.text = lastValue.ToKMString();
            value = lastValue;
            lastValue = newValue;
            if (to != null)
            {
                to.Complete();
                to.ChangeStartValue(value);
                to.ChangeEndValue(newValue);
                to.Restart();
            }
            else
            {
                to = DOTween.To(() => value, (number) =>
                {
                    numberText.text = number.ToKMString();
                }, newValue, duration).SetAutoKill(false).OnComplete(() =>
                {
                    if (value < lastValue)
                    {
                        if (isPlayShiny && shiny != null)
                            shiny.Play();
                        if (isPlaySound)
                            AudioManager.PlaySound(8);
                    }
                });
            }
        }

        protected override void OnHide()
        {
            base.OnHide();
            to.Kill();
            to = null;
            insId = null;
        }
    }
}