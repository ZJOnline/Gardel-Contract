using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix
{
    public class PetLevelStar : UIControllerBase
    {
        [UIFieldInit("petStart")]
        private List<Image> starImage;
        Color lastColor;
        int lastStar;
        protected override void OnAwake()
        {
            foreach (var item in starImage)
            {
                item.gameObject.transform.parent.gameObject.SetActive(false);
            }
        }
        public void SetUIGray()
        {
            foreach (Image it in starImage)
            {
                it.SetUIGray();
            }
        }
        public void Recovery()
        {
            foreach (Image it in starImage)
            {
                it.Recovery();
            }
        }
        public void SetColor(Color color)
        {
            if (lastColor == color)
                return;
            lastColor = color;
            foreach (Image it in starImage)
            {
                it.color = color;
            }
        }
        public void SetStar(int star)
        {
            if (lastStar == star)
                return;
            lastStar = star;
            gameObject.SetActive(true);
            int maxStar = starImage.Count;
            int Count = star % maxStar == 0 ? maxStar : star % maxStar;
            for (int i = 0; i < starImage.Count; i++)
            {
                starImage[i].gameObject.transform.parent.gameObject.SetActive(i < Count);
                if (i < Count)
                {
                    var str = star <= maxStar ? UISpriteLoader.UIBase2._common_icon_xingxinghuang : UISpriteLoader.UIBase2._common_icon_xingxinghong;
                    if (starImage[i].sprite.name != str)
                        starImage[i].SetSprite(str);
                    starImage[i].gameObject.transform.parent.gameObject.SetActive(true);
                }
            }
        }
    }
}
