using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class RuneBlessBaseUpItem : UIControllerBase, IUIPool<RuneBasePropertyData>
    {
        [UIFieldInit("RuneBasePropertyItem")]
        public ETHotfix.RuneBasePropertyItem RuneBasePropertyItem;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        Coroutine effectCor;
        public float effctTime => 1f;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            effectCor = null;
        }

        public void PoolSetData(RuneBasePropertyData data)
        {
            RuneBasePropertyItem.PoolSetData(data);
        }
        public void PlayAnimation(RuneBasePropertyData data) {
            RuneBasePropertyItem.PoolSetData(data);
            PlayEffect();
        }

        public void PlayEffect()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            if (!gameObject.activeInHierarchy)
            {
                //Debug.Log("-----activeInHierarchy-----" + Time.time);
            }
            else
            {
                effectCor = StartCoroutine(PlayEffectCor());
            }
        }
        public IEnumerator PlayEffectCor()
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