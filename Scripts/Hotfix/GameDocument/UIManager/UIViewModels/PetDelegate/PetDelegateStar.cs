using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetDelegateStar : UIControllerBase
    {
        [UIFieldInit("star")]
        private List<Image> starIcon;

        public void StarShow(int star)
        {
            for (int i = 0; i < starIcon.Count; i++)
            {
                starIcon[i].transform.gameObject.SetActive(false);
            }
            for (int i = 0; i < star; i++)
            {
                starIcon[i].transform.gameObject.SetActive(true);
            }
            //gameObject.GetComponent<Image>().SetStarBg(star);
        }
    }
}