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
    public partial class BallProgressItem : UIControllerBase
    {
        [UIFieldInit("diguang")]
        public UnityEngine.UI.Image diguang;
        [UIFieldInit("qiunei_01")]
        public Coffee.UIExtensions.UIParticle qiunei_01;
        [UIFieldInit("qiunei_02")]
        public Coffee.UIExtensions.UIParticle qiunei_02;
        [UIFieldInit("lizi")]
        public Coffee.UIExtensions.UIParticle lizi;
        [UIFieldInit("bolang")]
        public Coffee.UIExtensions.UIParticle bolang;

        float max = -0.33f;
        float min = 0.37f;
        float liziMin = -76;
        float liziMax = 30;
        float bolangMaxScale = 1.1f;
        /// <summary>
        /// 最大长度时的进度
        /// </summary>
        float maxBolangScaleProgress = 0.5f;
        float bolangMinY = -38.04f;
        //圆半径
        float r = 38.5f;
        Renderer renderer1;
        Renderer renderer2;
        protected override void OnAwake()
        {
            renderer1 = qiunei_01.GetComponent<Renderer>();
            renderer2 = qiunei_02.GetComponent<Renderer>();
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetProgress(float progress)
        {
            if (progress <= 0) {
                progress = 0;
            }
            progress = Mathf.Min(1, progress);
            diguang.fillAmount = progress;
            float p = min + (max - min) * progress;
            var offset = new Vector2(0, p);
            renderer1.material.SetTextureOffset("_Mask", offset);
            renderer2.material.SetTextureOffset("_Mask", offset);
            float liziY = liziMin + (liziMax - liziMin) * progress;
            lizi.rectTransform.anchoredPosition = new Vector2(0, liziY);
            //波浪缩放参数
            //float boLangScaleP = 1 - Mathf.Abs(maxBolangScaleProgress - progress) * 2;

            float h = 2 * r * progress;
            float boLangY = bolangMinY + h;
            float scale = 0;
            float l = Mathf.Sqrt(r * r - (r - h) * (r - h)) * 2;
            scale = bolangMaxScale * (l / (2 * r));
            bolang.transform.localScale = new Vector3(scale, scale);
            bolang.transform.localPosition = new Vector3(bolang.transform.localPosition.x, boLangY);
        }
    }
}