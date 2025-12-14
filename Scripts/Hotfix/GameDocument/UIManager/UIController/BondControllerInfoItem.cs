using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class BondControllerInfoItem : UIControllerBase
    {
        [UIFieldInit("BondControllerInfo1")]
        public BondControllerInfo BondControllerInfo1;
        [UIFieldInit("BondControllerInfo2")]
        public BondControllerInfo BondControllerInfo2;
        [UIFieldInit("TypeImage")]
        public Image image;
        public void SetData(PetType petType, int Curnum)
        {
            image.SetSprite(CommonTools.GetNotCornerTypeRes((int)petType));
            BondControllerInfo1.SetData(petType, 1, Curnum);
            BondControllerInfo2.SetData(petType, 2, Curnum);
        }
    }


}
