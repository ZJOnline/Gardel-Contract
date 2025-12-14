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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PropertyLvlUpdata
    {
        public int type;
        public int current;
        public int target;
    }
    public partial class RuneLvlUpBaseProperty : UIControllerBase, IUIPool<PropertyLvlUpdata>
    {
        [UIFieldInit("fronPropertyAdd")]
        Text fronPropertyAdd;
        [UIFieldInit("queenPropertyAdd")]
        Text queenPropertyAdd;
        [UIFieldInit("effect")]
        GameObject effect;
        [UIFieldInit("propertyName")]
        Text propertyName;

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
        public void SetProperty(int type, int current, int target)
        {
            fronPropertyAdd.text = PetTools.LoadPropertyStr(type,current);
            queenPropertyAdd.text = PetTools.LoadPropertyStr(type, target);
            propertyName.text = PetTools.GetPropertyNameByType(type);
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

        public void PoolSetData(PropertyLvlUpdata data)
        {
            SetProperty(data.type, data.current, data.target); ;
        }
    }
}