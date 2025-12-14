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

namespace ETHotfix
{
    public partial class RuneUpLevelItem : UIControllerBase
    {
        [UIFieldInit("currentLvl")]
        Text currentLvl_Text;
        [UIFieldInit("targetLvl")]
        Text targetLvl_Text;
        [UIFieldInit("effect")]
        GameObject effect;

        Coroutine effectCor;

        public float effctTime => 1f;
        protected override void OnShow()
        {
            effect.SetActive(false);
        }
        protected override void OnHide()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
        }
        public void SetLvl(int currentLvl, int targetLvl)
        {
            currentLvl_Text.text = CommonTools.GetLvlString(currentLvl);
            targetLvl_Text.text = CommonTools.GetLvlString(targetLvl);
        }
        public void PlayEffect()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            effectCor = StartCoroutine(PlayEffectCor());
        }

        IEnumerator PlayEffectCor()
        {
            effect.SetActive(false);
            //等待一帧开始播放
            yield return 1;
            effect.SetActive(true);
            yield return new WaitForSeconds(effctTime);
            effect.SetActive(false);
        }

    }
}