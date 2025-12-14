using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using GameClass;
using GameClass.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("NewbeeIntroImage", EnumUIType.Window)]
    public partial class NewbeeIntroImage : UIViewModelBase
    {
        private List<LocalizationImage> images = new List<LocalizationImage>();
        private List<float> imageScrollPoint = new List<float>();

        private int m_pageIndex;
        private TweenerCore<Vector2, Vector2, VectorOptions> pageAni;
        private List<Image> PageFlags = new List<Image>();
        private RectTransform openOrgin = null;

        public int PageIndex
        {
            get { return m_pageIndex; }
            set
            {
                m_pageIndex = value;
                m_pageIndex = Mathf.Clamp(m_pageIndex, 0, imageScrollPoint.Count - 1);
                UpdatePageScroll();
            }
        }

        protected override void OnClickMask() { }

        protected override void OnAwake()
        {
            ImageTemplate.gameObject.SetActive(false);
            flagItemTemplate.gameObject.SetActive(false);

            Button_ButtonEx.onClick.Add(OnClickButton);
            btn_left_Button.onClick.Add(() => PageIndex--);
            btn_right_Button.onClick.Add(() => PageIndex++);
        }

        private void OnClickButton()
        {
            Hide();
        }

        private void UpdatePageScroll(bool immediate = false)
        {
            btn_left_Button.gameObject.SetActive(PageIndex > 0);
            btn_right_Button.gameObject.SetActive(PageIndex < imageScrollPoint.Count - 1);

            var contentRect = Content_ContentSizeFitter.transform as RectTransform;
            if (pageAni != null)
            {
                pageAni.Kill();
                pageAni = null;
            }

            Button_ButtonEx.gameObject.SetActive(false);
            if (!immediate)
            {
                pageAni = ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    new Vector2(imageScrollPoint[PageIndex], contentRect.anchoredPosition.y),
                    0.2f
                    );
                pageAni.Set(() => { UpdateButtonState(); });
            }
            else
            {
                contentRect.anchoredPosition = new Vector2(imageScrollPoint[PageIndex], contentRect.anchoredPosition.y);
                UpdateButtonState();
            }
        }

        private void UpdateButtonState()
        {
            Button_ButtonEx.gameObject.SetActive(PageIndex == imageScrollPoint.Count - 1);
            for (int i = 0; i < PageFlags.Count; i++)
            {
                PageFlags[i].SetSprite(i == PageIndex ? UISpriteLoader.NewbeeIntroImage._xsyd_dian1 : UISpriteLoader.NewbeeIntroImage._xsyd_dian2);
            }
        }

        protected override void OnWillShow() { }

        public void SetImage(params string[] imageNames)
        {
            openOrgin = null;

            imageScrollPoint.Clear();
            foreach (var image in images)
                GameObject.Destroy(image.gameObject);
            images.Clear();
            foreach (var pageFlag in PageFlags)
                GameObject.Destroy(pageFlag.gameObject);
            PageFlags.Clear();

            float positionX = 0f;
            imageScrollPoint.Add(positionX);
            for (int i = 0; i < imageNames.Length; i++)
            {
                if (i > 0)
                {
                    positionX -= images[i - 1].rectTransform.rect.width;
                    imageScrollPoint.Add(positionX);
                }

                if (images.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(ImageTemplate.gameObject, ImageTemplate.transform.parent);
                    go.gameObject.SetActive(true);
                    var image = go.GetComponent<LocalizationImage>();
                    images.Add(image);

                    go = GameObject.Instantiate(flagItemTemplate.gameObject, flagItemTemplate.transform.parent);
                    go.gameObject.SetActive(true);
                    var flagIcon = go.GetComponent<Image>();
                    PageFlags.Add(flagIcon);
                }

                images[i].SetSprite(imageNames[i]);
                images[i].rectTransform.sizeDelta = new Vector2(Viewport_SimpleRaycast.rectTransform.rect.width, Viewport_SimpleRaycast.rectTransform.rect.height);
            }

            m_pageIndex = 0;
            UpdatePageScroll(true);
        }

        protected override void OnShow()
        {
            VisualRoot.localScale = Vector3.one;
            VisualRoot.position = gameObject.transform.position;
        }

        public void SetOpenResource(RectTransform rect)
        {
            openOrgin = rect;

            OpenAnimation();
        }


        protected override async ETTask OnWillHide()
        {
            if (openOrgin == null)
                await base.OnWillHide();
            else
            {
                await CloseAnimation();
            }
        }

        private async ETTask CloseAnimation()
        {
            VisualRoot.localScale = Vector3.one;
            ILDotween.To(() => VisualRoot.localScale, (value) => VisualRoot.localScale = value, Vector3.zero, .2f);
            VisualRoot.position = gameObject.transform.position;
            ILDotween.To(() => VisualRoot.position, (value) => VisualRoot.position = value, openOrgin.position, .2f);

            await .2f;
        }

        private void OpenAnimation()
        {
            VisualRoot.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            ILDotween.To(() => VisualRoot.localScale, (value) => VisualRoot.localScale = value, Vector3.one, .2f);
            VisualRoot.position = openOrgin.position;
            ILDotween.To(() => VisualRoot.position, (value) => VisualRoot.position = value, gameObject.transform.position, .2f);
        }
    }
}
