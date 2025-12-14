using ETHotfix.PetUtils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public interface RuneNumberItem
    {
        float effctTime
        {
            get;
        }
        void SetInfo(RuneExPropertyData propertyData);
        void PlayEffect();
    }

    public class RuneNumberProperty : UIControllerBase
    {
        [UIFieldInit("plusPropertyAddNumber")]
        public Text plusPropertyAddNumber;
        [UIFieldInit("propettyName")]
        public Text propettyName;
        [UIFieldInit("number")]
        public Text number;
        [UIFieldInit("propertyCount")]
        public Text propertyCount;
        [UIFieldInit("BlessLvlItem")]
        public ETHotfix.BlessLvlItem BlessLvlItem_BlessLvlItem;
        [UIFieldInit("BlessLvlChangeEffect")]
        public UnityEngine.Animation BlessLvlChangeEffect;
        [UIFieldInit("RuneBlessLvlItem")]
        public ETHotfix.BlessLvlItem RuneBlessLvlItem_BlessLvlItem;
        [UIFieldInit("BlessLvlTarget")]
        public UnityEngine.GameObject BlessLvlTarget;


        private string numbers;

        public float effctTime => 0.8f;
        /// <summary>
        /// 符文等级祝福时间
        /// </summary>
        public float runeBlessDisableTime => 0.3f;
        /// <summary>
        /// 等待播放时间
        /// </summary>
        public float waitEffctTime => 0.2f;
        Coroutine effectCor;
        int m_blessLvl;
        public void PlayBlessEffect(int blessLvl, RuneExPropertyData propertyData)
        {
            SetInfo(propertyData.propertyType, propertyData.propertyValue,
               propertyData.minNumber, propertyData.maxNumber, m_blessLvl, propertyData.upTimes);
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            effectCor = StartCoroutine(PlayBlessEffectCor(blessLvl));
        }

        public IEnumerator PlayBlessEffectCor(int blessLvl)
        {
            yield return new WaitForSeconds(waitEffctTime);
            SetBlessLvl(blessLvl);
            BlessLvlChangeEffect.gameObject.SetActive(true);
            RuneBlessLvlItem_BlessLvlItem.SetLvl(blessLvl);
            yield return new WaitForSeconds(runeBlessDisableTime);
            BlessLvlItem_BlessLvlItem.Hide();
            yield return new WaitForSeconds(effctTime - runeBlessDisableTime);
            BlessLvlChangeEffect.gameObject.SetActive(false);
            BlessLvlItem_BlessLvlItem.Show();
            BlessLvlItem_BlessLvlItem.SetLvl(blessLvl);
        }
        protected override void OnHide()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            BlessLvlChangeEffect.gameObject.SetActive(false);
        }
        public void SetInfo(RuneExPropertyData propertyData)
        {
            SetInfo(propertyData.propertyType, propertyData.propertyValue,
                propertyData.minNumber, propertyData.maxNumber, propertyData.blessLvl, propertyData.upTimes);
        }
        public void SetInfo(int type, int value, int min, int max, int blessLvl, int upTimes = 0)
        {
            numbers = PetTools.GetRuneExRangePropStr(type, min, max);
            plusPropertyAddNumber.text = PetTools.LoadPropertyStr(type, value);
            propettyName.text = PetTools.GetPropertyNameByType(type);
            number.text = numbers;
            propertyCount.gameObject.SetActive(upTimes > 0);
            propertyCount.text = "+" + upTimes;
            number.gameObject.SetActive(true);
            SetBlessLvl(blessLvl);
            //effect.SetActive(false);
        }
        public void SetBlessLvl(int blessLvl)
        {
            this.m_blessLvl = blessLvl;
            if (blessLvl > 0)
            {
                BlessLvlTarget.SetActive(true);
                BlessLvlItem_BlessLvlItem.Show();
                BlessLvlItem_BlessLvlItem.SetLvl(blessLvl);
            }
            else
            {
                BlessLvlTarget.SetActive(false);
            }
        }
        public void SetSimpleValue(int type, long value)
        {
            Show();
            propettyName.text = PetTools.GetPropertyNameByType(type);
            plusPropertyAddNumber.text = PetTools.LoadPropertyStr(type, (int)value);
            propertyCount.gameObject.SetActive(false);
            number.text = "";
        }

    }
}