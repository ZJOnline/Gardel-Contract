/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 17:05:35
* 文件名：CAHonor_HisItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
using DG.Tweening;

namespace ETHotfix
{
    /// <summary>
    /// 
    /// </summary>
    public class CAHonor_HisItem : UIControllerBase, ILoopListItem<Excel.CrossArenaHonor>
    {
        [UIFieldInit("btn")]
        public SimpleRaycast btn_SimpleRaycast;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Lock")]
        public UnityEngine.GameObject Lock;
        [UIFieldInit("jiangbei")]
        public UnityEngine.GameObject jiangbei;
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("dizuo")]
        public CImage dizuo;






        CrossArenaHonorManager manager;
        public System.Action<CAHonor_HisItem> ChoesIt;
        private CrossArenaHonorHisCfg m_cfg;
        public CrossArenaHonorHisCfg Cfg => m_cfg;
        public float smallScale = 0.6f;
        public float bigScale = 1;
        public Vector3 smallScaleV3 = new Vector3(0.6f, 0.6f, 0.6f);
        public Vector3 bigScaleV3 = Vector3.one;
        public float time = 0.2f;
        public Vector2 bigRectSize = new Vector2(300f, 351f);
        public Vector2 smallRectSize = new Vector2(180f, 200);
        RectTransform rectTransform;
        Color blackColor = new Color(0.6f, 0.6f, 0.6f);
        float range = 250f;
        const float floatR = 50f;
        //public event Action OnSizeChanged;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
            //btn_ButtonEx.onClick.Add(OnClick);
            rectTransform = gameObject.transform as RectTransform;
            range = rectTransform.sizeDelta.x + floatR;
        }

        //private void OnClick()
        //{
        //    if (turnBigTweener == null && turnSmallTweener == null)
        //    {
        //        ChoesIt?.Invoke(this);
        //        PitchOn(true);
        //    }
        //}

        //public void SetPitchState(bool v)
        //{
        //    KillAllTeween();
        //    if (v)
        //    {
        //        target.transform.localScale = bigScaleV3;
        //        if (rectTransform.sizeDelta != bigRectSize)
        //        {
        //            rectTransform.sizeDelta = bigRectSize;
        //            OnSizeChanged?.Invoke();
        //        }
        //    }
        //    else
        //    {
        //        target.transform.localScale = smallScaleV3;
        //        if (rectTransform.sizeDelta != smallRectSize)
        //        {
        //            rectTransform.sizeDelta = smallRectSize;
        //            OnSizeChanged?.Invoke();
        //        }
        //    }
        //}
        //Tweener turnBigTweener;
        //Tweener turnSmallTweener;
        //public void PitchOn(bool v)
        //{
        //    if (v)
        //    {
        //        turnBigTweener = target.transform.DOScale(bigScale, time);
        //        turnBigTweener.OnCompleteEx(OnTurnBigEnd);
        //        rectTransform.sizeDelta = bigRectSize;
        //    }
        //    else
        //    {
        //        turnSmallTweener = target.transform.DOScale(smallScale, time);
        //        turnSmallTweener.OnCompleteEx(OnTurnSmallEnd);
        //        rectTransform.sizeDelta = smallRectSize;
        //    }
        //    OnSizeChanged?.Invoke();
        //}

        //private void OnTurnSmallEnd()
        //{
        //    if (turnSmallTweener != null)
        //        turnSmallTweener.Kill();
        //    turnSmallTweener = null;
        //}

        //private void OnTurnBigEnd()
        //{
        //    if (turnBigTweener != null)
        //        turnBigTweener.Kill();
        //    turnBigTweener = null;
        //}

        protected override void OnShow()
        {
        }

        //private void KillAllTeween()
        //{
        //    if (turnSmallTweener != null)
        //        turnSmallTweener.Kill();
        //    turnSmallTweener = null;
        //    if (turnBigTweener != null)
        //        turnBigTweener.Kill();
        //    turnBigTweener = null;
        //}

        protected override void OnHide()
        {
            //KillAllTeween();

        }
        bool isUnLock = false;
        public void SetData(Excel.CrossArenaHonor data)
        {
            m_cfg = manager.GetCrossArenaHonorHisCfg(data.id);
            Icon.SetSprite(m_cfg.icon);
            isUnLock = manager.CrossArenaHonorHis.ContainsKey(data.id);
            effect.gameObject.SetActive(isUnLock);
            if (manager.CrossArenaHonorHis.ContainsKey(data.id))
            {
                Lock.gameObject.SetActive(false);
                dizuo.color = Color.white;
                Icon.color = Color.white;
            }
            else
            {
                Lock.gameObject.SetActive(true);
                dizuo.color = blackColor;
                Icon.color = blackColor;
            }
        }
        public void DistanceCenter(float distance)
        {
            float abs = Mathf.Abs(distance);
            if (abs < range)
            {
                var val = Mathf.Clamp((1 - abs / range), smallScale, bigScale);
                target.transform.localScale = new Vector3(val, val, 1);
            }
            else
            {
                target.transform.localScale = smallScaleV3;
            }
        }
    }
}