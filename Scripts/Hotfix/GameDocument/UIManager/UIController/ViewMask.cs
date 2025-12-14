using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Coffee.UIExtensions;
using GameClass;

namespace ETHotfix
{
    public class ViewMask : UIControllerBase
    {
        [UIFieldInit("bgMask")]
        public Image BgMask;
        [UIFieldInit("blurMask")]
        public RawImage BlurMask;

        public delegate void OnMaskClickHandle();
        public event OnMaskClickHandle OnMaskClicked;

        private bool m_enableBlurEffect;
        public bool EnableBlurEffect
        {
            get { return m_enableBlurEffect; }
            set
            {
                BlurMask.gameObject.SetActive(value);
                BgMask.gameObject.SetActive(!value);
                m_enableBlurEffect = value;
            }
        }

        Graphic CurrentMask
        {
            get
            {
                if (EnableBlurEffect)
                {
                    return BlurMask;
                }
                else
                {
                    return BgMask;
                }
            }
        }

        /// <summary>
        /// 设置蒙版透明度
        /// </summary>
        public float Alpha
        {
            get => CurrentMask.color.a;
            set
            {
                var color = CurrentMask.color;
                color.a = value;
                CurrentMask.color = color;
            }
        }
        /// <summary>
        /// 设置蒙版是否可被点击
        /// </summary>
        public bool EnableRaycast
        {
            get => CurrentMask.raycastTarget;
            set => CurrentMask.raycastTarget = value;
        }
        /// <summary>
        /// 设置蒙版可见
        /// </summary>
        public bool Visible
        {
            get => CurrentMask.gameObject.activeSelf;
            set => CurrentMask.gameObject.SetActive(value);
        }

        protected override void OnAwake()
        {
            BlurMask.AddListener(EventTriggerType.PointerClick, (baseData) =>
            {
                if (baseData is PointerEventData pData)
                {
                    OnMaskClicked?.Invoke();
                }
            });
            BgMask.AddListener(EventTriggerType.PointerClick, (baseData) =>
            {
                if (baseData is PointerEventData pData)
                {
                    OnMaskClicked?.Invoke();
                }
            });

            BlurMask.gameObject.SetActive(m_enableBlurEffect);
            BgMask.gameObject.SetActive(!m_enableBlurEffect);
        }

        protected override void OnShow()
        {
            if (m_enableBlurEffect)
            {
                BlurMask.color = new Color(1, 1, 1, 0);
                ILDotween.To(() => BlurMask.color, (value) => BlurMask.color = value, new Color(1, 1, 1, 1), 0.2f);
            }
        }

    }
}

