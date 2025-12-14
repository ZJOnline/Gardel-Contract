using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 加锁的属性
    /// </summary>
    public class RuneLockItem : UIControllerBase, RuneNumberItem, IUIPool<RuneExPropertyData>
    {
        [UIFieldInit("PropertyItem")]
        public RuneNumberProperty propertyItem;
        [UIFieldInit("lockItem")]
        public GameObject lockItem;
        [UIFieldInit("newProperty")]
        public GameObject newProperty;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText lockText;
        [UIFieldInit("effect")]
        public GameObject effect;

        public float effctTime => 1f;
        Coroutine effectCor;
        /// <summary>
        /// 是不是空闲的
        /// </summary>
        public bool IsFree = true;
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
        protected override void OnHide()
        {
            if (effectCor != null)
            {
                StopCoroutine(effectCor);
            }
            effectCor = null;
            IsFree = true;
            //Debug.Log("----- RuneLockItem Hide-----" + Time.time);
        }

        private void RestEffect()
        {
            IsFree = false;
            effect.SetActive(false);
        }

        protected override void OnShow()
        {


        }
        public void SetInfo(RuneExPropertyData propertyData)
        {
            RestEffect();
            if (propertyData.propertyType == 0)
            {
                propertyItem.Hide();
                lockItem.gameObject.SetActive(true);
            }
            else
            {
                propertyItem.Show();
                lockItem.gameObject.SetActive(false);
                propertyItem.SetInfo(propertyData);
            }
        }
        public void Init(int lvl)
        {
            RestEffect();
            propertyItem.Hide();
            lockItem.gameObject.SetActive(true);
            lockText.text = string.Format(GameDocument.Instance.StrLib[920], lvl);
        }

        public void PoolSetData(RuneExPropertyData data)
        {
            if (data.isLock)
            {
                Init(data.lvl);
            }
            else
            {
                SetInfo(data);
            }
        }
    }
}