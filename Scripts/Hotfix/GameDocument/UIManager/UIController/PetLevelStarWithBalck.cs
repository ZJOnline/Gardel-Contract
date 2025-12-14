using ETHotfix;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix
{
    public class PetLevelStarWithBalck : UIControllerBase
    {
        [UIFieldInit("petStart")]
        private List<Image> starImage;
        [UIFieldInit("petMaxStar")]
        private List<Image> maxStarImage;
        [UIFieldInit("effect")]
        private GameObject effect;
        int currentStar;
        [UISerializable]
        public string grayStarSprte = "common_icon_xingxinghui";
        [UISerializable]
        public string brightStarSprte = "common_icon_xingxinghuang";
        [UISerializable]
        public string higtStarSprte = "common_icon_xingxinghong";
        public int MaxStarNumer = 5;
        protected override void OnAwake()
        {
            foreach (var item in starImage)
            {
                item.gameObject.SetActive(false);
            }
            foreach (var item in maxStarImage)
            {
                item.SetSprite(grayStarSprte);
            }
            MaxStarNumer = maxStarImage.Count;
        }

        protected override void OnHide()
        {
            StopAllCoroutines();
            effect.SetActive(false);
        }
        public void SetColor(Color color)
        {
            foreach (Image it in starImage)
            {
                it.color = color;
            }
        }
        public void SetStar(int star)
        {
            gameObject.SetActive(true);
            currentStar = star;
            int count = star > 0 ? star % MaxStarNumer == 0 ? MaxStarNumer : star % MaxStarNumer : 0;
            for (int i = 0; i < starImage.Count; i++)
            {
                starImage[i].gameObject.SetActive(i < count);
                if (i < count)
                {
                    var str = star <= MaxStarNumer ? brightStarSprte : higtStarSprte;
                    starImage[i].SetSprite(str);
                    starImage[i].transform.parent.gameObject.SetActive(true);
                }
            }
        }
        public void SetStar(int star, int maxStar)
        {
            if (maxStarImage != null)
            {
                foreach (var item in maxStarImage)
                {
                    item.gameObject.transform.parent.gameObject.SetActive(false);
                }
            }
            maxStar = maxStar > MaxStarNumer ? (star > MaxStarNumer ? maxStar - MaxStarNumer : MaxStarNumer) : maxStar;
            if (maxStarImage != null)
            {
                for (int i = 0; i < maxStar; i++)
                {
                    maxStarImage[i].gameObject.transform.parent.gameObject.SetActive(true);
                }
            }
            SetStar(star);
        }
        public void PlayUpEffect()
        {
            StartCoroutine(PlayEffect());
        }
        float starEffectTime = 1;
        IEnumerator PlayEffect()
        {
            int count = currentStar % MaxStarNumer == 0 ? MaxStarNumer : currentStar % MaxStarNumer;
            effect.transform.localPosition = starImage[count - 1].transform.parent.localPosition;
            effect.SetActive(true);
            yield return new WaitForSeconds(starEffectTime);
            effect.SetActive(false);
        }
    }
}
